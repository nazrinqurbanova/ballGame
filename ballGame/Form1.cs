using System;
using System.Windows.Forms;

namespace ballGame
{
    public partial class Form1 : Form
    {
        int ballX = 4;      
        int ballY = 4;   
        int score = 0;

        public Form1()
        {
            InitializeComponent();
            
            this.KeyPreview = true;
            timer1.Interval = 10;
            timer1.Enabled = true;
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            pictureBox1.Left += ballX;
            pictureBox1.Top += ballY;

            if (pictureBox1.Right >= ClientSize.Width)
                ballX = -ballX;

            if (pictureBox1.Left <= 0)
                ballX = -ballX;

            if (pictureBox1.Top <= 0)
                ballY = -ballY;

            if (pictureBox1.Bounds.IntersectsWith(pictureBox2.Bounds))
            {
                ballY = -ballY;
                score += 10;
                label1.Text = "Xal : " + score;
            }

            if (pictureBox1.Bottom >= ClientSize.Height)
            {
                timer1.Stop();
                MessageBox.Show("Oyun bitdi! Xal: " + score);
                this.Close(); 
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            int speed = 15; 
            if (e.KeyCode == Keys.Left)
            {
                pictureBox2.Left -= speed;
                if (pictureBox2.Left < 0)
                    pictureBox2.Left = 0;
            }
            if (e.KeyCode == Keys.Right)
            {
                pictureBox2.Left += speed;
                if (pictureBox2.Right > ClientSize.Width)
                    pictureBox2.Left = ClientSize.Width - pictureBox2.Width;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            label1.Text = "Xal : " + score;
        }
    }
}
