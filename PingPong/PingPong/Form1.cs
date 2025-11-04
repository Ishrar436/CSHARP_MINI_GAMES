using System.Diagnostics;
using WMPLib;

namespace PingPong
{
    public partial class Form1 : Form
    {
        int ballxspeed = 4;
        int ballyspeed = 4;
        int speed = 2;
        Random random = new Random();
        bool godown, goup;
        int computer_speed_change = 50;
        int playerscore = 0;
        int computorscore = 0;
        int playerspeed = 8;
        int[] i = { 5, 6, 8, 9 };
        int[] j = { 10, 9, 8, 11, 12 };
        public Form1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            Ball.Top -= ballyspeed;
            Ball.Left -= ballxspeed;
            this.Text = "Player Score : " + playerscore + "--- Computer Score : " + computorscore;

            if (Ball.Top < 0 || Ball.Bottom > this.ClientSize.Height) 
            {
                ballyspeed = -ballyspeed;
            }
            if (Ball.Left < -2)
            {
                Ball.Left = 300;
                ballxspeed = -ballxspeed;
                computorscore++;
            }
            if (Ball.Right > this.ClientSize.Width + 2)
            {
                Ball.Left = 300;
                ballxspeed = -ballxspeed;
                playerscore++;
            }
            if (Computor.Top <= 1) 
            {
                Computor.Top = 0;
            }
            else if(Computor.Bottom >= this.ClientSize.Height)
            {
                Computor.Top = this.ClientSize.Height - Computor.Height;

            }
            if (Ball.Top < Computor.Top + (Computor.Height / 2) && Ball.Left > 300)
            {
                Computor.Top -= speed;
            }
            if (Ball.Top > Computor.Top + (Computor.Height / 2) && Ball.Left > 300)
            {
                Computor.Top += speed;
            }
            computer_speed_change -= 1;
            if(computer_speed_change < 0)
            {
                speed = i[random.Next(i.Length)];
                computer_speed_change = 50;
            }
            if (godown && Player.Top + Player.Height < this.ClientSize.Height)
            {
                Player.Top += playerspeed;
            }
            if(goup && Player.Top >0)
            {
                Player.Top -= playerspeed;
            }
            checkcollusion(Ball, Player, Player.Right + 5);
            checkcollusion(Ball, Computor, Computor.Left - 35);
            if (computorscore > 5)
            {
                GameOver("Sorry You Lost The Game");
            }
            else if (playerscore > 5)
            {
                GameOver("You Won The Game");
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if(e.KeyCode==Keys.Down)
             {
                godown = true;
            }
            if (e.KeyCode == Keys.Up)
            {
                goup = true;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down)
            {
                godown = false;
            }
            if (e.KeyCode == Keys.Up)
            {
                goup = false;
            }
        }

        private void checkcollusion(PictureBox pictureBox1,PictureBox pictureBox2,int offset)
        {
            if (pictureBox1.Bounds.IntersectsWith(pictureBox2.Bounds))
            {
                pictureBox1.Left = offset;
                int x = j[random.Next(j.Length)];
                int y = j[random.Next(j.Length)];
                if (ballxspeed < 0)
                {
                    ballxspeed = x;
                }
                else
                {
                    ballxspeed = -x;
                }
                if (ballyspeed < 0)
                {
                    ballyspeed = -y;
                }
                else
                {
                    ballyspeed = y;
                }
            }

        }
        private void GameOver(string message)
        {
            timer1.Stop();
            MessageBox.Show(message, "Moo Says : ");
            computorscore = 0;
            playerscore = 0;
            ballxspeed = 4;
            ballyspeed= 4;
            ballyspeed = 4;
            computer_speed_change = 50;
            timer1.Start();
        }
    }
}
