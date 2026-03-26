using ShutdownAgent.Models;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace ShutdownAgent
{
    /// <summary>
    /// 클라이언트 PC에 백그라운드로 상주하며 UDP 명령을 수신하여 윈도우를 종료하는 에이전트 프로그램입니다.
    /// </summary>
    class Program
    {
        private static Mutex _processMutex = new Mutex(true, "{AH1S-SHUTDOWN-AGENT-MUTEX}");

        static void Main(string[] args)
        {
            if (!_processMutex.WaitOne(TimeSpan.Zero, true)) return;

            string absoluteConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AgentConfig.xml");
            AgentConfiguration currentConfiguration = AgentConfiguration.LoadConfiguration(absoluteConfigPath);

            Task.Run(() => ListenForShutdownCommand(currentConfiguration.AgentPort, currentConfiguration.CommandString));

            Thread.Sleep(Timeout.Infinite);
        }

        /// <summary>
        /// 지정된 포트에서 UDP 패킷을 지속적으로 수신 대기하고 검증합니다.
        /// </summary>
        /// <param name="listenPort">수신을 대기할 UDP 포트</param>
        /// <param name="expectedCommand">실행을 허용할 검증용 암호문</param>
        static void ListenForShutdownCommand(int listenPort, string expectedCommand)
        {
            try
            {
                using (UdpClient udpClient = new UdpClient(listenPort))
                {
                    IPEndPoint clientEndpoint = new IPEndPoint(IPAddress.Any, listenPort);

                    while (true)
                    {
                        byte[] receivedBytes = udpClient.Receive(ref clientEndpoint);
                        string receivedCommand = Encoding.UTF8.GetString(receivedBytes);

                        if (receivedCommand == expectedCommand)
                        {
                            ExecuteWindowsShutdown();
                        }
                    }
                }
            }
            catch
            {
                // 백그라운드 프로세스 예외 무시 로직
            }
        }

        /// <summary>
        /// 로컬 시스템의 전원을 강제로 종료합니다.
        /// </summary>
        static void ExecuteWindowsShutdown()
        {
            ProcessStartInfo processStartInfo = new ProcessStartInfo("shutdown", "-s -f -t 0")
            {
                CreateNoWindow = true,
                UseShellExecute = false
            };
            Process.Start(processStartInfo);
        }
    }
}