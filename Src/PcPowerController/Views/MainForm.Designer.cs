namespace PcPowerController.Views
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel _topPanel;
        private System.Windows.Forms.Button _buttonTurnAllOn;
        private System.Windows.Forms.Button _buttonTurnAllOff;
        private System.Windows.Forms.TrackBar _trackBarDelay;
        private System.Windows.Forms.Label _labelDelayValue;
        private System.Windows.Forms.FlowLayoutPanel _flowLayoutPanel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this._topPanel = new System.Windows.Forms.Panel();
            this._buttonTurnAllOn = new System.Windows.Forms.Button();
            this._buttonTurnAllOff = new System.Windows.Forms.Button();
            this._trackBarDelay = new System.Windows.Forms.TrackBar();
            this._labelDelayValue = new System.Windows.Forms.Label();
            this._flowLayoutPanel = new System.Windows.Forms.FlowLayoutPanel();
            this._topPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this._trackBarDelay)).BeginInit();
            this.SuspendLayout();

            // _topPanel
            this._topPanel.Controls.Add(this._labelDelayValue);
            this._topPanel.Controls.Add(this._trackBarDelay);
            this._topPanel.Controls.Add(this._buttonTurnAllOff);
            this._topPanel.Controls.Add(this._buttonTurnAllOn);
            this._topPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this._topPanel.Height = 100;
            this._topPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;

            // _buttonTurnAllOn (크기 확장)
            this._buttonTurnAllOn.Location = new System.Drawing.Point(20, 20);
            this._buttonTurnAllOn.Size = new System.Drawing.Size(160, 60);
            this._buttonTurnAllOn.Text = "전체 PC 순차 켜기";
            this._buttonTurnAllOn.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this._buttonTurnAllOn.BackColor = System.Drawing.Color.LightGreen;
            this._buttonTurnAllOn.Click += new System.EventHandler(this.ButtonTurnAllOn_Click);

            // _buttonTurnAllOff (크기 확장)
            this._buttonTurnAllOff.Location = new System.Drawing.Point(190, 20);
            this._buttonTurnAllOff.Size = new System.Drawing.Size(160, 60);
            this._buttonTurnAllOff.Text = "전체 PC 순차 끄기";
            this._buttonTurnAllOff.Font = new System.Drawing.Font("맑은 고딕", 11F, System.Drawing.FontStyle.Bold);
            this._buttonTurnAllOff.BackColor = System.Drawing.Color.LightPink;
            this._buttonTurnAllOff.Click += new System.EventHandler(this.ButtonTurnAllOff_Click);

            // _trackBarDelay (0.1초 ~ 1초 주기를 위해 1~10 값 사용)
            this._trackBarDelay.Location = new System.Drawing.Point(380, 20);
            this._trackBarDelay.Minimum = 1;
            this._trackBarDelay.Maximum = 10;
            this._trackBarDelay.Value = 5; // 기본값 0.5초
            this._trackBarDelay.Size = new System.Drawing.Size(200, 45);
            this._trackBarDelay.Scroll += new System.EventHandler(this.TrackBarDelay_Scroll);

            // _labelDelayValue
            this._labelDelayValue.Location = new System.Drawing.Point(385, 65);
            this._labelDelayValue.Size = new System.Drawing.Size(190, 20);
            this._labelDelayValue.Text = "순차 제어 지연 시간: 0.5 초";
            this._labelDelayValue.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);

            // _flowLayoutPanel
            this._flowLayoutPanel.AutoScroll = true;
            this._flowLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this._flowLayoutPanel.Padding = new System.Windows.Forms.Padding(10);

            // MainForm
            this.ClientSize = new System.Drawing.Size(650, 750);
            this.Controls.Add(this._flowLayoutPanel);
            this.Controls.Add(this._topPanel);
            this.Text = "시뮬레이터 전원 제어 및 모니터링";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this._topPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this._trackBarDelay)).EndInit();
            this.ResumeLayout(false);
        }
    }
}