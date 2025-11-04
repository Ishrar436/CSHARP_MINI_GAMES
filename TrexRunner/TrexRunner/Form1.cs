using System.Drawing.Text;
using System.Drawing.Drawing2D;
using System.Media;
using System.Net.Http.Headers;

namespace TrexRunner
{
    public partial class Form1 : Form
    {
        Image backgroundImage;
        Image backgroundImage2;

        int backgroundHeight;
        int backgroundWidth;
        int bgpositionX = 0;
        int bgpositionY = 0;
        int bg2positionX = 0;
        int cactusspeed = 5;
        int formwidth;
        int attckTimer = 0;
        int attackR = 0;
        int score = 0;
        int speed = 5;
        int[] flyingPosition = { 290, 363, 290, 363 };

        Random rnd = new Random();
        List<PictureBox> obstacle = new List<PictureBox>();
        PictureBox hitBox = new PictureBox();
        PrivateFontCollection newfont = new PrivateFontCollection();

        SoundPlayer hitSound;
        SoundPlayer plusOneSound;

        bool jumping = false;
        bool changeAnim = false;
        bool flyingAttack = false;
        bool gameover = false;

        public Form1()
        {
            InitializeComponent();
            GameSetup();
            Reset();
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
             if (!gameover)
             {
                 if (e.KeyCode == Keys.Up && !jumping)
                 {
                     jumping = true;
                 }
                 if (e.KeyCode == Keys.Down && !jumping)
                 {
                     if(changeAnim ==false)
                     {
                         trex.Image = Properties.Resources.dino_crouch;
                         changeAnim = true;
                     }
                     trex.Top = 352;//can change
                 }

             }
            
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Down && !gameover)
            {
                trex.Image = Properties.Resources.dino_run;
                trex.Top = 310;
                changeAnim = false;
            }
            if(e.KeyCode == Keys.Enter && gameover)
            {
                Reset();
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Graphics Canvas = e.Graphics;
            Canvas.DrawImage(backgroundImage, bgpositionX, bgpositionY, backgroundWidth, backgroundHeight);
            Canvas.DrawImage(backgroundImage2, bg2positionX, bgpositionY, backgroundWidth, backgroundHeight);
            Canvas.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            Canvas.InterpolationMode = InterpolationMode.HighQualityBicubic;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            MoveBackground();
            this.Invalidate();

            MoveObstacle();
            label1.Text = "Score : " + score;

            hitBox.Left = trex.Right - (hitBox.Width + 20);
            hitBox.Top = trex.Top + 5;

            if(jumping)
            {
                trex.Top -= speed;
                if (trex.Top < 150) 
                {
                    speed -= 10;

                }
                if (trex.Top > 312) 
                {
                    jumping = false;
                    trex.Top = 310;
                    speed = 35;
                }
            }
            foreach(PictureBox x in obstacle)
            {
               
                if(x.Bounds.IntersectsWith(hitBox.Bounds))
                {
                    GameTimer.Stop();
                    trex.Image = Properties.Resources.dead;
                    gameover = true;
                    trex.Top = 310;
                }
            }

        }

        private void GameSetup()
        {
            backgroundWidth = 900;
            backgroundHeight = 450;
            bg2positionX = 900;
            backgroundImage = Properties.Resources.bgPixels;
            backgroundImage2 = Properties.Resources.bgPixels;
            this.DoubleBuffered = true;
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            formwidth = this.ClientSize.Width;
            this.BackColor = Color.Black;
            obstacle.Add(obstacle1);
            obstacle.Add(obstacle2);
            obstacle.Add(obstacle3);

            /*newfont.AddFontFile("font/pixel.ttf)");
            label1.Font = new Font(newfont.Families[0], 30, FontStyle.Bold);*/
            label1.ForeColor = Color.White;
            label1.BackColor = Color.Transparent;
            label1.Text = "Score : 0";

            hitBox.BackColor = Color.Transparent;
            hitBox.Width = trex.Width / 2;
            hitBox.Height = trex.Height - 10;

            this.Controls.Add(hitBox);
           // hitBox.BringToFront();
            gameover = false;

            attackR = rnd.Next(12, 20);



        }
        private void Reset()
        {
            trex.Image = Properties.Resources.dino_run;
            trex.Top = 310;

            obstacle1.Left = formwidth + rnd.Next(100, 200);
            obstacle2.Left = obstacle1.Left + rnd.Next(600, 800);
            obstacle3.Left = obstacle1.Left + rnd.Next(200, 400);

            GameTimer.Start();
            score = 0;
            attckTimer = 0;
            speed = 35;
            gameover = false;
            changeAnim = false;
            jumping = false;
            cactusspeed = 40;
        }
        private void MoveBackground()
        {
            bgpositionX -= 1;
            bg2positionX -= 1;
            if (bgpositionX < -backgroundWidth)
            {
                bgpositionX = bg2positionX + backgroundWidth;
            }
            if (bg2positionX < -backgroundWidth)
            {
                bg2positionX = bgpositionX + backgroundWidth;
            }

        }
        private void MoveObstacle()
        {
            //plusOneSound = new SoundPlayer(Properties.Resources.plusone);
            if(!flyingAttack)
            {
                obstacle1.Left -= cactusspeed;
                obstacle2.Left -= cactusspeed;
            }
            else
            {
                obstacle3.Left -= cactusspeed;
            }
            if (attckTimer ==0)
            {
                flyingAttack = false;
            }
            if(attckTimer== attackR)
            {
                flyingAttack= true;
                attackR = rnd.Next(12, 20);

            }
            if (obstacle1.Left < -100)
            {
                obstacle1.Left = obstacle2.Left + obstacle2.Width + formwidth + rnd.Next(100, 300);
                attckTimer += 1;
                score += 1;
            }
            if(obstacle2.Left < -100)
            {
                obstacle2.Left = obstacle1.Left + obstacle1.Width + formwidth + rnd.Next(100, 300);
                attckTimer += 1;
                score += 1;
            }
            if (obstacle3.Left < -100)
            {
                obstacle3.Left =  formwidth + rnd.Next(300, 400);
                obstacle3.Top = flyingPosition[rnd.Next(flyingPosition.Length)];
                attckTimer -= 1;
                score += 1;
            }
        }

        private void obstacle3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
