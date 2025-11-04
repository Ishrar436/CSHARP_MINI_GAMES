using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;
using System.IO;
namespace SpaceShoot
{
    public partial class Form1 : Form
    {
        WindowsMediaPlayer gameMedia;
        WindowsMediaPlayer shootMedia;
        WindowsMediaPlayer explosion;

        PictureBox[] stars;
        int bgspeed;
        Random rnd;
        int playerSpeed;

        PictureBox[] munition;
        int munSpeed;

        PictureBox[] enemies;
        int enemiesSpeed;

        PictureBox[] enemiesmutation;
        int enemiesmutationSpeed;

        int score;
        int level;
        int diff;
        bool pause;
        bool gameisover;
        
        
        public Form1()
        {
            InitializeComponent();
            label1.Hide();
            button1.Hide();
            button2.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            pause = false;
            gameisover = false;
            score = 0;
            level = 1;
            diff = 9;


            bgspeed = 4;
            stars = new PictureBox[15];
            rnd = new Random();
            playerSpeed = 4;

            player.Image = Properties.Resources.player;
            enemiesSpeed = 4;
            munSpeed = 20;
            enemiesmutationSpeed = 4;
            munition = new PictureBox[3];
            Image munitition = Properties.Resources.munition;


            Image enemi1 = Properties.Resources.E1;
            Image enemi2 = Properties.Resources.E2;
            Image enemi3 = Properties.Resources.E3;
            Image enemi4 = Properties.Resources.Boss1;
            Image enemi5 = Properties.Resources.Boss2;

            enemies = new PictureBox[10];

            for (int i = 0; i < enemies.Length; i++) 
            {
                
                enemies[i] = new PictureBox();
                enemies[i].Size = new Size(40, 40);
                enemies[i].SizeMode = PictureBoxSizeMode.StretchImage;
                enemies[i].BorderStyle = BorderStyle.None;
                enemies[i].Visible = false;
                this.Controls.Add(enemies[i]);
                enemies[i].Location = new Point((i + 1) * 50, -50);

            }
            enemies[0].Image = enemi4;
            enemies[1].Image = enemi1;
            enemies[2].Image = enemi2;
            enemies[3].Image = enemi3;
            enemies[4].Image = enemi4;
            enemies[5].Image = enemi1;
            enemies[6].Image = enemi2;
            enemies[7].Image = enemi3;
            enemies[8].Image = enemi2;
            enemies[9].Image = enemi5;


            

            gameMedia = new WindowsMediaPlayer();
            shootMedia = new WindowsMediaPlayer();
            explosion = new WindowsMediaPlayer();

            string gameSongPath = Path.Combine(Path.GetTempPath(), "GameSong.mp3");
            File.WriteAllBytes(gameSongPath, Properties.Resources.GameSong);

            string shootSoundPath = Path.Combine(Path.GetTempPath(), "shoot.mp3");
            File.WriteAllBytes(shootSoundPath, Properties.Resources.shoot);
            string explosionSoundPath = Path.Combine(Path.GetTempPath(), "boom.mp3");
            File.WriteAllBytes(explosionSoundPath, Properties.Resources.boom);

            shootMedia.URL = shootSoundPath;
            explosion.URL = explosionSoundPath;

            gameMedia.URL = gameSongPath; 

            gameMedia.settings.setMode("loop", true);
            gameMedia.settings.volume = 5; 

            shootMedia.settings.volume = 1;
            explosion.settings.volume = 6;

            
            gameMedia.controls.play();



            enemiesmutation = new PictureBox[10];

            for (int i = 0; i < enemiesmutation.Length; i++)
            {
                enemiesmutation[i] = new PictureBox();
                enemiesmutation[i].Size = new Size(2, 25);
                enemiesmutation[i].Visible = false;
                enemiesmutation[i].BackColor = Color.Yellow;
                int x = rnd.Next(0, 10);
                enemiesmutation[i].Location = new Point(enemies[x].Location.X, enemies[x].Location.Y - 20);
                this.Controls.Add(enemiesmutation[i]);
            }
            gameMedia.controls.play();

            for (int i = 0; i < munition.Length; i++)
            {
                munition[i] = new PictureBox();
                munition[i].Size = new Size(8, 8);
                munition[i].Image = munitition;
                munition[i].SizeMode = PictureBoxSizeMode.StretchImage;
                munition[i].BorderStyle = BorderStyle.None;
                this.Controls.Add(munition[i]);
            }
           

            for (int i = 0; i < stars.Length; i++)
            {
                stars[i] = new PictureBox();
                stars[i].BorderStyle = BorderStyle.None;
                stars[i].Location = new Point(rnd.Next(20, 580), rnd.Next(-10, 400));
                if (i % 2 == 1)
                {
                    stars[i].Size = new Size(2, 2);
                    stars[i].BackColor = Color.Wheat;
                }
                else
                {
                    stars[i].Size = new Size(3, 3);
                    stars[i].BackColor = Color.DarkGray;

                }
                this.Controls.Add(stars[i]);

                gameMedia.controls.play();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < stars.Length/2; i++)
            {
                stars[i].Top += bgspeed;
                if (stars[i].Top >= this.Height)
                {
                    stars[i].Top = -stars[i].Height;
                }
            }
            for (int i = stars.Length / 2; i < stars.Length; i++)
            {
                stars[i].Top += bgspeed - 2;
                if (stars[i].Top >= this.Height)
                {
                    stars[i].Top = -stars[i].Height;
                }
            }
        }

        private void left_Tick(object sender, EventArgs e)
        {
            if(player.Left > 10)
            {
                player.Left -= playerSpeed;
            }
        }

        private void right_Tick(object sender, EventArgs e)
        {
            if (player.Right < this.Width -10)
            {
                player.Left += playerSpeed;
            }
        }
        private void down_Tick(object sender, EventArgs e)
        {
            if (player.Top + player.Height < this.ClientSize.Height - 10)
            {
                player.Top += playerSpeed;
            }
        }

        private void up_Tick(object sender, EventArgs e)
        {
            if (player.Top > 10)
            {
                player.Top -= playerSpeed;
            }
        }


        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if(!pause && !gameisover)
            {
                if (e.KeyCode == Keys.Right)
                {
                    right.Start();
                }
                if (e.KeyCode == Keys.Left)
                {
                    left.Start();
                }
                if (e.KeyCode == Keys.Down)
                {
                    down.Start();
                }
                if (e.KeyCode == Keys.Up)
                {
                    up.Start();
                }
            }
           
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            right.Stop();
            left.Stop();
            down.Stop();
            up.Stop();

            if(e.KeyCode == Keys.Space)
            {
                if (!gameisover)
                {
                    if (!pause)
                    {
                        label1.Location = new Point(120, 120);
                        label1.Text = "PAUSED";
                        label1.Visible = true;
                        gameMedia.controls.pause();
                        stopTimers();
                        pause = true;
                        button1.Visible = true;
                        button2.Visible = true;


                    }
                    else
                    {
                        startTimers();
                        label1.Visible = false;
                        gameMedia.controls.play();
                        pause = false;
                        button1.Visible = false;
                        button2.Visible = false;
                    }
                }
              
            }
        }

        private void Movemuni_Tick(object sender, EventArgs e)
        {
            shootMedia.controls.play();
            for (int i = 0; i < munition.Length; i++)
            {
                if (munition[i].Top > 0) 
                {
                    munition[i].Visible = true;
                    munition[i].Top -= munSpeed;
                    collision();
                }
                else
                {
                    munition[i].Visible = false;
                    munition[i].Location = new Point(player.Location.X + 20, player.Location.Y - i * 30);
                }
            }
        }

        private void moveenemi_Tick(object sender, EventArgs e)
        {
            MoveEne(enemies, enemiesSpeed);
        }
        private void MoveEne(PictureBox[] arr, int speed)
        {
            for (int i = 0; i < arr.Length; i++)
            {
                arr[i].Visible = true;
                arr[i].Top += speed;

                if (arr[i].Top > this.Height)
                {
                    arr[i].Location = new Point((i + 1) * 50, -200);
                }
            }
        }

        private void collision()
        {
            for (int i = 0; i < enemies.Length; i++)
            {
                if (munition[0].Bounds.IntersectsWith(enemies[i].Bounds)
                    || munition[1].Bounds.IntersectsWith(enemies[i].Bounds)
                    || munition[2].Bounds.IntersectsWith(enemies[i].Bounds))
                {
                    explosion.controls.play();
                    score += 1;
                   // label2.Text = (score < 10) ? "Score : 0" + score.ToString() : score.ToString();
                    label2.Text = "SCORE : " + score.ToString();

                    if (score % 30 == 0)
                    {
                        level += 1;
                        label3.Text = (level < 10) ? "Level : 0" + level.ToString() : level.ToString();

                        if (enemiesSpeed <= 10 && enemiesmutationSpeed <= 10 && diff >= 0) 
                        {
                            diff--;
                            enemiesSpeed++;
                            enemiesmutationSpeed++;

                        }
                        if(level==10)
                        {
                            GameOver("Well Done ");
                        }
                    }
                    enemies[i].Location = new Point((i + 1) * 50, -100);
                }
                if (player.Bounds.IntersectsWith(enemies[i].Bounds))
                {
                    explosion.settings.volume = 30;
                    explosion.controls.play();
                    player.Visible = false;
                    GameOver("Game Over");
                }
            }
        }
               


                
                /*if (player.Bounds.IntersectsWith(enemies[i].Bounds))
                {
                    explosion.settings.volume = 30;
                    explosion.controls.play();
                    player.Visible = false;
                    GameOver("Game Over");*/

            
        
        
        private void stopTimers()
        {
            timer1.Stop();
            Movemuni.Stop();
            moveenemi.Stop();
            timer2.Stop();
            left.Stop();
            right.Stop();
            up.Stop();
            down.Stop();
            



        }
        private void startTimers()
        {
            timer1.Start();
            Movemuni.Start();
            moveenemi.Start();
            timer2.Start();

        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            for (int i = 0; i < (enemiesmutation.Length - diff); i++) 
            {
                /*enemiesmutation[i].Visible = true;
                enemiesmutation[i].Top += enemiesmutationSpeed;
            if (enemiesmutation[i].Bounds.IntersectsWith(player.Bounds) || enemiesmutation[i].Bounds.IntersectsWith(player.Bounds))
            {
                explosion.settings.volume = 30;
                explosion.controls.play();
                player.Visible = false; 
                GameOver("GAME OVER."); 
            }*/


                if (enemiesmutation[i].Top < this.Height)
                {
                    enemiesmutation[i].Visible = true;
                    enemiesmutation[i].Top += enemiesmutationSpeed;
                    collisonwithenemy();
                }
                else
                {
                    enemiesmutation[i].Visible=false;
                    int x = rnd.Next(0, 10);
                    enemiesmutation[i].Location = new Point(enemies[x].Location.X+20, enemies[x].Location.Y+30);
                }
                


            }
        }

        private void GameOver(string str)
        {
            label1.Text = "Game Over ";
            label1.Location = new Point(100, 120);
            label1.Visible = true;
            button1.Visible = true;
            button2.Visible = true;

            gameMedia.controls.stop();
            stopTimers();
            gameMedia.close();  // Close the media player
            shootMedia.close();
            explosion.close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            gameMedia.controls.stop();
            gameMedia.close();
            shootMedia.close();
            explosion.close();
            this.Controls.Clear();

            InitializeComponent();
            Form1_Load(e, e);

        }

        private void TogglePause()
        {
            if (pause)
            {
                // Unpause the game
                startTimers();  // Resume the game
                label1.Visible = false; // Hide the pause label
                pause = false; // Update pause state
            }
            else
            {
                // Pause the game
                stopTimers();  // Pause the game
                label1.Text = "Paused"; // Set the label to show "Paused"
                label1.Location = new Point(90,110); // Center the label
                label1.Visible = true; // Show the pause label
                pause = true; // Update pause state
            }
        }




        private void collisonwithenemy()
        {
            for (int i = 0; i < enemiesmutation.Length; i++)
            {
                if (enemiesmutation[i].Bounds.IntersectsWith(player.Bounds))
                {
                    enemiesmutation[i].Visible = false;
                    explosion.settings.volume = 30;
                    explosion.controls.play();
                    player.Visible = false;
                    GameOver("GAME OVER");
                }
            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Environment.Exit(1);
        }

        private void player_Click(object sender, EventArgs e)
        {

        }
    }
}
