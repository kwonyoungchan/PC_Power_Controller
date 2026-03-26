using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Threading.Tasks;
using System.Windows.Forms;
using PcPowerController.Models;
using PcPowerController.Utils;

namespace PcPowerController.Views
{
    /// <summary>
    /// 시뮬레이터 노드의 상태를 모니터링하고 전원을 제어하는 메인 뷰 클래스입니다.
    /// </summary>
    public partial class MainForm : Form
    {
        private List<SimulatorNode> _simulatorNodes;
        private int _agentPort;
        private string _agentCommand;
        private readonly string _configFilePath = "NetworkConfig.xml";

        /// <summary>
        /// 동적 생성된 UI 컨트롤들을 매핑하기 위한 데이터 클래스입니다.
        /// </summary>
        private class NodeUiControls
        {
            public Label StatusLabel { get; set; }
            public Button TurnOnButton { get; set; }
            public Button TurnOffButton { get; set; }
        }

        // IP 주소를 키로 하여 각 노드의 UI 컨트롤 그룹을 관리합니다.
        private Dictionary<string, NodeUiControls> _nodeControlsMap;

        public MainForm()
        {
            InitializeComponent();
            _nodeControlsMap = new Dictionary<string, NodeUiControls>();
            LoadSystemConfiguration();
            InitializeDynamicUserInterface();
        }

        private void MainForm_Load(object sender, EventArgs eventArgs)
        {
            _ = StartStatusMonitoringAsync();
        }

        /// <summary>
        /// XML 설정 파일에서 네트워크 구성 및 에이전트 설정값을 로드합니다.
        /// </summary>
        private void LoadSystemConfiguration()
        {
            try
            {
                string absoluteFilePath = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _configFilePath);
                NetworkConfiguration configuration = NetworkConfiguration.LoadConfiguration(absoluteFilePath);

                _simulatorNodes = configuration.SimulatorNodes;
                _agentPort = configuration.AgentPort;
                _agentCommand = configuration.AgentCommand;
            }
            catch (Exception exception)
            {
                MessageBox.Show($"설정 로드 실패: {exception.Message}");
                _simulatorNodes = new List<SimulatorNode>();
            }
        }

        /// <summary>
        /// 시뮬레이터 노드 목록을 기반으로 UI 컨트롤을 동적으로 생성합니다.
        /// </summary>
        private void InitializeDynamicUserInterface()
        {
            if (_simulatorNodes == null || _simulatorNodes.Count == 0) return;

            foreach (SimulatorNode node in _simulatorNodes)
            {
                GroupBox groupboxNode = new GroupBox
                {
                    Text = node.NodeName,
                    Size = new Size(290, 80),
                    Margin = new Padding(5)
                };

                Label labelStatus = new Label
                {
                    Text = "Offline",
                    BackColor = Color.LightGray,
                    TextAlign = ContentAlignment.MiddleCenter,
                    Location = new Point(10, 30),
                    Size = new Size(65, 30),
                    BorderStyle = BorderStyle.FixedSingle
                };

                Button buttonTurnOn = new Button { Text = "ON", Location = new Point(85, 30), Size = new Size(80, 30), BackColor = Color.LightGreen };
                buttonTurnOn.Click += (sender, eventArgs) => ExecuteIndividualControl(node, true);

                Button buttonTurnOff = new Button { Text = "OFF", Location = new Point(175, 30), Size = new Size(80, 30), BackColor = Color.LightPink };
                buttonTurnOff.Click += (sender, eventArgs) => ExecuteIndividualControl(node, false);

                // UI 맵에 저장하여 Ping 모니터링 시 활성화/비활성화를 제어할 수 있도록 합니다.
                _nodeControlsMap[node.IpAddress] = new NodeUiControls
                {
                    StatusLabel = labelStatus,
                    TurnOnButton = buttonTurnOn,
                    TurnOffButton = buttonTurnOff
                };

                groupboxNode.Controls.Add(labelStatus);
                groupboxNode.Controls.Add(buttonTurnOn);
                groupboxNode.Controls.Add(buttonTurnOff);
                this._flowLayoutPanel.Controls.Add(groupboxNode);
            }
        }

        /// <summary>
        /// 개별 노드의 전원 버튼 클릭 시 확인 메시지를 띄우고 명령을 실행합니다.
        /// </summary>
        /// <param name="targetNode">제어 대상 노드</param>
        /// <param name="isTurnOn">True면 전원 켜기, False면 전원 끄기</param>
        private void ExecuteIndividualControl(SimulatorNode targetNode, bool isTurnOn)
        {
            string actionText = isTurnOn ? "켜" : "끄";
            DialogResult dialogResult = MessageBox.Show($"[{targetNode.NodeName}]을(를) {actionText}시겠습니까?", "전원 제어 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dialogResult == DialogResult.Yes)
            {
                if (isTurnOn)
                {
                    PowerControlHelper.ExecuteWakeOnLan(targetNode.MacAddress);
                }
                else
                {
                    PowerControlHelper.ExecuteRemoteShutdown(targetNode.IpAddress, _agentPort, _agentCommand);
                }
            }
        }

        /// <summary>
        /// 트랙바 값이 변경될 때 라벨의 텍스트를 즉각적으로 갱신합니다.
        /// </summary>
        private void TrackBarDelay_Scroll(object sender, EventArgs eventArgs)
        {
            double delaySeconds = _trackBarDelay.Value / 10.0;
            _labelDelayValue.Text = $"순차 제어 지연 시간: {delaySeconds:F1} 초";
        }

        /// <summary>
        /// 설정된 지연 시간을 두고 전체 노드의 전원을 순차적으로 켭니다.
        /// </summary>
        private async void ButtonTurnAllOn_Click(object sender, EventArgs eventArgs)
        {
            DialogResult dialogResult = MessageBox.Show("전체 PC를 순차적으로 켜시겠습니까?", "일괄 제어 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dialogResult != DialogResult.Yes) return;

            int delayMilliseconds = _trackBarDelay.Value * 100;

            foreach (SimulatorNode node in _simulatorNodes)
            {
                PowerControlHelper.ExecuteWakeOnLan(node.MacAddress);
                await Task.Delay(delayMilliseconds); // 지정된 주기만큼 대기
            }
        }

        /// <summary>
        /// 설정된 지연 시간을 두고 전체 노드의 전원을 순차적으로 끕니다.
        /// </summary>
        private async void ButtonTurnAllOff_Click(object sender, EventArgs eventArgs)
        {
            DialogResult dialogResult = MessageBox.Show("전체 PC를 순차적으로 끄시겠습니까?", "일괄 제어 확인", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (dialogResult != DialogResult.Yes) return;

            int delayMilliseconds = _trackBarDelay.Value * 100;

            foreach (SimulatorNode node in _simulatorNodes)
            {
                PowerControlHelper.ExecuteRemoteShutdown(node.IpAddress, _agentPort, _agentCommand);
                await Task.Delay(delayMilliseconds); // 지정된 주기만큼 대기
            }
        }

        /// <summary>
        /// 지정된 주기(5초)마다 등록된 모든 노드의 네트워크 상태를 비동기로 확인합니다.
        /// </summary>
        private async Task StartStatusMonitoringAsync()
        {
            int checkIntervalMs = 5000;
            while (true)
            {
                List<Task> pingTasks = new List<Task>();
                foreach (SimulatorNode node in _simulatorNodes)
                {
                    pingTasks.Add(CheckNodeStatusAsync(node.IpAddress));
                }

                await Task.WhenAll(pingTasks);
                await Task.Delay(checkIntervalMs);
            }
        }

        /// <summary>
        /// 단일 IP 주소에 대해 ICMP Ping을 수행하고 UI 상태 및 버튼 활성화를 갱신합니다.
        /// </summary>
        /// <param name="ipAddress">대상 IP 주소</param>
        private async Task CheckNodeStatusAsync(string ipAddress)
        {
            bool isNodeOnline = false;
            int timeoutMs = 1000;
            try
            {
                using (Ping icmpPing = new Ping())
                {
                    PingReply reply = await icmpPing.SendPingAsync(ipAddress, timeoutMs);
                    isNodeOnline = (reply.Status == IPStatus.Success);
                }
            }
            catch
            {
                isNodeOnline = false;
            }

            if (_nodeControlsMap.TryGetValue(ipAddress, out NodeUiControls controls))
            {
                // 라벨 갱신
                controls.StatusLabel.Text = isNodeOnline ? "Online" : "Offline";
                controls.StatusLabel.BackColor = isNodeOnline ? Color.LimeGreen : Color.LightGray;

                // 상태에 따른 개별 버튼 활성화 로직 (켜져있으면 ON 비활성/OFF 활성, 꺼져있으면 ON 활성/OFF 비활성)
                controls.TurnOnButton.Enabled = !isNodeOnline;
                controls.TurnOffButton.Enabled = isNodeOnline;
            }
        }
    }
}