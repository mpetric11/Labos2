using System;
using System.Windows.Forms;
using Timer = System.Windows.Forms.Timer;

namespace labos2
{
    public partial class Form1 : Form
    {
        int timeLeft;
        bool running = false;
        bool isWork = true;
        Timer timer1 = new Timer();
        
        public Form1()
        {
            InitializeComponent();
            TextBoxTimer.Text = "25:00";
            TextBoxTimer.Interval = 1000;
        }
        private void StartButton_Click(object sender, EventArgs e)
        {
            if (!running)
            {
                if (timeLeft == 0)
                {
                    timeLeft = int.Parse(TextBoxRad.Text) * 60;
                }
                timer1.Start();
                running = true;
                TextBoxRad.Enabled = false;
                TextBoxOdmor.Enabled = false;
            }
            else
            {
                timer1.Stop();
                running = false;
                TextBoxRad.Enabled = true;
                TextBoxOdmor.Enabled = true;
            }
        }
        private void Resetbutton_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            running = false;
            isWork = true;
            timeLeft = int.Parse(TextBoxRad.Text) * 60;
            TextBoxTimer.Text = FormatTime(timeLeft);
            TextBoxRad.Enabled = true;
            TextBoxOdmor.Enabled = true;
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (timeLeft > 0)
            {
                timeLeft--;
                TextBoxTimer.Text = FormatTime(timeLeft);
                this.Text = "[" + TextBoxTimer.Text + "] PomodoroApp";
            }
            else
            {
                if (isWork)
                {
                    timeLeft = int.Parse(TextBoxOdmor.Text) * 60;
                    isWork = false;
                }
                else
                {
                    timeLeft = int.Parse(TextBoxRad.Text) * 60;
                    isWork = true;
                }
            }
        }
        private string FormatTime(int seconds)
        {
            int min = seconds / 60;
            int sec = seconds % 60;
            return min.ToString("00") + ":" + sec.ToString("00");
        }
    }
}