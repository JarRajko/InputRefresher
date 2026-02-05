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

        public Form1()
        {
            InitializeComponent();

            this.radioButton1.Checked = true;
            this.MaximizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;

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
                //progressBar1.Refresh(); 
            }

            if (idleSec >= limit && limit > 0)
            {
                mouse_event(MOUSEEVENTF_MOVE, 1, 1, 0, 0); //mouse movement by 1 pixel down and right
                mouse_event(MOUSEEVENTF_MOVE, -1, -1, 0, 0); //move it back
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
