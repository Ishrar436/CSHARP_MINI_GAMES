using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;

namespace ZombieShoot
{
    public partial class Form1 : Form
    {

        bool goLeft, goRight, goUp, goDown, gameOver;
        string facing = "up";
        int playerHealth = 100;
        int ammo = 10;
        int playerSpeed = 10;
        int ZombieSpeed = 2;
        Random rand = new Random();
        List<PictureBox> zombies = new List<PictureBox>();
        int score = 0;

        WindowsMediaPlayer gamemedia;

        public Form1()
        {
            InitializeComponent();
            restratGame();  
            

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void MainTimerEvent(object sender, EventArgs e)
        {
            if (playerHealth > 1)
            {
                progressBar1.Value = playerHealth;
            }
            else
            {
                gameOver = true;
                player.Image = Image.FromFile("assets//dead.png");
                GameTimer.Stop();
                label4.Visible = true;
                button1.Visible = true;
                button2.Visible = true;
            }
            label2.Text = $"Kill : {score}";
            label3.Text = $"Ammo : {ammo}";

            if(goLeft == true && player.Left > 0)
            {
                player.Left -= playerSpeed;

            }
            if (goRight == true && player.Left +player.Width<this.ClientSize.Width)
            {
                player.Left += playerSpeed;

            }
            if (goUp == true && player.Top > 45)
            {
                player.Top -= playerSpeed;

            }
            if (goDown == true && player.Top + player.Height < this.ClientSize.Height) 
            {
                player.Top += playerSpeed;

            }

            foreach(Control x in this.Controls)
            {
                if(x is PictureBox && (string)x.Tag =="ammo")
                {
                    if(player.Bounds.IntersectsWith(x.Bounds))
                    {
                        this.Controls.Remove(x);
                        ((PictureBox)(x)).Dispose();
                        ammo += 5;
                    }
                }

                if (x is PictureBox && (string)x.Tag == "zombie")
                {
                    if(player.Bounds.IntersectsWith(x.Bounds))
                    {
                        playerHealth--;
                    }


                    if (x.Left > player.Left)
                    {
                        x.Left -= ZombieSpeed;
                        ((PictureBox)(x)).Image = Image.FromFile("assets//zleft.png");

                    }
                    if (x.Left < player.Left)
                    {
                        x.Left += ZombieSpeed;
                        ((PictureBox)(x)).Image = Image.FromFile("assets//zright.png");

                    }
                    if (x.Top > player.Top)
                    {
                        x.Top -= ZombieSpeed;
                        ((PictureBox)(x)).Image = Image.FromFile("assets//zdown.png");

                    }
                    if (x.Top < player.Top)
                    {
                        x.Top += ZombieSpeed;
                        ((PictureBox)(x)).Image = Image.FromFile("assets//zup.png");

                    }
                }
                foreach (Control j in this.Controls)
                {
                    if (j is PictureBox && (string)j.Tag== "bullet" && x is PictureBox && (string)x.Tag == "zombie")
                    {
                        if (x.Bounds.IntersectsWith(j.Bounds))
                        {
                            score++;
                            this.Controls.Remove(j);
                            ((PictureBox)j).Dispose();
                            this.Controls.Remove(x);
                            ((PictureBox)x).Dispose();
                            zombies.Remove(((PictureBox)x));
                            MakeZombie();

                        }
                    }
                }
                
            }
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {

            if(gameOver== true)
            {
                return;
                

            }

            if (e.KeyCode == Keys.Left)
            {
                goLeft = true;
                facing = "left";
                player.Image = Image.FromFile("assets//left.png");
            }
            if (e.KeyCode == Keys.Right)
            {
                goRight = true;
                facing = "right";
                player.Image = Image.FromFile("assets//right.png");
            }
            if (e.KeyCode == Keys.Up)
            {
                goUp = true;
                facing = "up";
                player.Image = Image.FromFile("assets//up.png");

            }
            if (e.KeyCode == Keys.Down)
            {
                goDown = true;
                facing = "down";
                player.Image = Image.FromFile("assets//down.png");
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Left)
            {
                goLeft = false;
             }
            if (e.KeyCode == Keys.Right)
            {
                goRight = false;
                
            }
            if (e.KeyCode == Keys.Up)
            {
                goUp = false;

            }
            if (e.KeyCode == Keys.Down)
            {
                goDown = false;
            }
            if (e.KeyCode == Keys.Space && ammo > 0 && gameOver == false) 
            { 
                ShootBullet(facing);
                ammo--;
                if(ammo < 1)
                {
                    DropAmmo();
                }
            }
            if(e.KeyCode == Keys.Enter)
            {
                restratGame();
            }


        }

        private void button2_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            restratGame();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            gamemedia = new WindowsMediaPlayer();
            gamemedia.URL = "assets\\Bleach.mp3";  // Set the audio file URL
            gamemedia.settings.setMode("loop", true);  // Enable endless looping
            gamemedia.settings.volume = 5;  // Set the volume
            gamemedia.controls.play();


        }

        private void ShootBullet(string str)
        {
            Bullet bullet = new Bullet();
            bullet.direction = str;
            bullet.bulletLeft = player.Left + (player.Width / 2);
            bullet.bulletTop = player.Top + (player.Height / 2);
            bullet.MakeBullet(this);
        }
        private void MakeZombie()
        {
            PictureBox Zombie = new PictureBox();
            Zombie.Tag = "zombie";
            Zombie.Image = Image.FromFile("assets//zdown.png");
            Zombie.Left = rand.Next(0, 900);
            Zombie.Top = rand.Next(0, 800);
            Zombie.SizeMode = PictureBoxSizeMode.AutoSize;
            zombies.Add(Zombie);
            this.Controls.Add(Zombie);
            player.BringToFront();

        }
        private void DropAmmo()
        {
            PictureBox ammo = new PictureBox();
            ammo.Image = Image.FromFile("assets\\ammo.png");
            ammo.SizeMode = PictureBoxSizeMode.AutoSize;
            ammo.Left = rand.Next(10, this.ClientSize.Width - ammo.Width);
            ammo.Top = rand.Next(60,this.ClientSize.Height - ammo.Height);
            ammo.Tag = "ammo";
            this.Controls.Add(ammo);

            ammo.BringToFront();
            player.BringToFront();
        }
        private void restratGame()
        {
            player.Image = Image.FromFile("assets\\up.png");
            
            foreach(PictureBox i in zombies)
            {
                this.Controls.Remove(i);
            }
            zombies.Clear();
            for (int i = 0; i < 3; i++) 
            {
                MakeZombie();
            }
            goUp = false;
            goDown = false;
            goLeft = false;
            goRight = false;
            label4.Visible = false;
            button1.Visible = false;
            button2.Visible = false;
            gameOver = false;

            playerHealth = 100;
            score = 0;
            ammo = 10;
            GameTimer.Start();


            

        }
    }
}
