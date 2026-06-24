namespace WindowPlaylist
{
    partial class StatusForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            _status = new Label();
            _countdown = new Label();
            SuspendLayout();
            // 
            // _status
            // 
            _status.AutoSize = true;
            _status.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _status.ForeColor = Color.FromArgb(221, 221, 221);
            _status.Location = new Point(71, 46);
            _status.Name = "_status";
            _status.Size = new Size(61, 19);
            _status.TabIndex = 0;
            _status.Text = "Status...";
            _status.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // _countdown
            // 
            _countdown.AutoSize = true;
            _countdown.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            _countdown.ForeColor = Color.FromArgb(221, 221, 221);
            _countdown.Location = new Point(53, 9);
            _countdown.Name = "_countdown";
            _countdown.Size = new Size(97, 19);
            _countdown.TabIndex = 1;
            _countdown.Text = "Countdown...";
            _countdown.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // StatusForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(34, 34, 34);
            ClientSize = new Size(210, 74);
            Controls.Add(_countdown);
            Controls.Add(_status);
            Name = "StatusForm";
            Text = "StatusWindow";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label _status;
        private Label _countdown;
    }
}