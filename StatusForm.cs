using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Runtime.InteropServices;

namespace WindowPlaylist
{

    public partial class StatusForm : Form
    {
        private readonly CancellationTokenSource _cts;

        private const int HOTKEY_ID = 9001;
        private const int MOD_SHIFT = 0x0004 ;
        private const int VK_ESCAPE = 0x1B;

        public StatusForm(CancellationTokenSource cts)
        {
            _cts = cts;

            Text = "WindowShow";
            Width = 320;
            Height = 90;
            TopMost = true;
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            StartPosition = FormStartPosition.Manual;
            Location = new Point(20, 20);

            _status.Dock = DockStyle.Top;
            _status.Height = 35;

            _countdown.Dock = DockStyle.Top;
            _countdown.Height = 30;

            Controls.Add(_countdown);
            Controls.Add(_status);

            Shown += (_, _) =>
            {
                RegisterHotKey(Handle, HOTKEY_ID, MOD_SHIFT, VK_ESCAPE);
            };

            FormClosed += (_, _) =>
            {
                UnregisterHotKey(Handle, HOTKEY_ID);
            };
        }

        public void SetStatus(string text)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => SetStatus(text));
                return;
            }

            _status.Text = text;
        }

        public void SetCountdown(string text)
        {
            if (InvokeRequired)
            {
                BeginInvoke(() => SetCountdown(text));
                return;
            }

            _countdown.Text = text;
        }

        protected override void WndProc(ref Message m)
        {
            const int WM_HOTKEY = 0x0312;

            if (m.Msg == WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                _cts.Cancel();
                SetStatus("Stopping...");
                return;
            }

            base.WndProc(ref m);
        }

        

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, int fsModifiers, int vk);

        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);
    }
}
