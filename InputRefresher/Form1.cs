using System.Runtime.InteropServices;

namespace InputRefresher
{
    public partial class Form1 : Form
    {

        [StructLayout(LayoutKind.Sequential)]
        struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }



        [DllImport("user32.dll")]
        static extern bool GetLastInputInfo(ref LASTINPUTINFO plii);

        [DllImport("user32.dll")]
        static extern void mouse_event(uint dwFlags, int dx, int dy, uint dwData, int dwExtraInfo);

        private const uint MOUSEEVENTF_MOVE = 0x0001;


        [DllImport("user32.dll")]
        static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, int dwExtraInfo);

        private const byte VK_SCROLL = 0x91; // Kód pre Scroll Lock
        private const uint KEYEVENTF_KEYUP = 0x0002; // Príznak pre uvo?nenie klávesy

        public Form1()
        {
            InitializeComponent();

            this.radioButton1.Checked = true;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Resize += new System.EventHandler(this.Form1_Resize);
            this.notifyIcon1.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.notifyIcon1_MouseDoubleClick);

        }


        private void Form1_Resize(object sender, EventArgs e)
        {
            // Ak je okno minimalizované A CheckBox je zaškrtnutý
            if (this.WindowState == FormWindowState.Minimized && checkBox1.Checked)
            {
                this.Hide(); // Skryje okno z hlavnej lišty
                notifyIcon1.Visible = true; // Zobrazí ikonu pri hodinách
                notifyIcon1.ShowBalloonTip(3000, "Idle Guard", "Still working in the background!", ToolTipIcon.Info);
            }
        }

        private void notifyIcon1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            this.Show(); // Zobrazí okno spä?
            this.WindowState = FormWindowState.Normal; // Obnoví normálnu ve?kos?
            notifyIcon1.Visible = false; // Schová ikonu z lišty pri hodinách
        }

        private uint GetIdleTime()
        {
            LASTINPUTINFO lastInput = new LASTINPUTINFO();
            lastInput.cbSize = (uint)Marshal.SizeOf(lastInput);

            if (GetLastInputInfo(ref lastInput))
            {
                return (uint)Environment.TickCount - lastInput.dwTime;
            }
            return 0;
        }

        private void timer1_Tick_1(object sender, EventArgs e)
        {
            uint idleMs = GetIdleTime();
            int idleSec = (int)(idleMs / 1000);
            int limit = (int)numericUpDown1.Value;

            if (limit > 0)
            {
                progressBar1.Maximum = limit;
                progressBar1.Value = Math.Min(idleSec, limit);
            }

            if (idleSec >= limit && limit > 0)
            {
                if (radioButton1.Checked) // Mouse movement
                {
                    mouse_event(MOUSEEVENTF_MOVE, 1, 1, 0, 0);//1 pixel
                    mouse_event(MOUSEEVENTF_MOVE, -1, -1, 0, 0);
                }
                else // Key press (Scroll Lock)
                {
                    keybd_event(VK_SCROLL, 0, 0, 0);
                    keybd_event(VK_SCROLL, 0, KEYEVENTF_KEYUP, 0);
                }
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (timer1.Enabled)
            {
                timer1.Stop();
                button1.Text = "Start guarding";
                progressBar1.Value = 0;
            }
            else
            {
                timer1.Start();
                button1.Text = "Stop";
            }
        }
    }
}
