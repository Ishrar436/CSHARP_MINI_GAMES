using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Windows.Forms;
using System.Net.Http.Headers;
using System.Security.Cryptography;

namespace ZombieShoot
{
    internal class Bullet
    {
        public string direction;
        public int bulletLeft;
        public int bulletTop;

        private int speed = 20;
        private PictureBox bullet = new PictureBox();
        private Timer bullettimer = new Timer();

        private void BulletTimerEvent(object sender, EventArgs e)
        {
            if (direction == "left")
            {
                bullet.Left -= speed;

            }
            if (direction == "right")
            {
                bullet.Left += speed;

            }
            if (direction == "up")
            {
                bullet.Top -= speed;

            }
            if (direction == "down")
            {
                bullet.Top += speed;

            }
            if (bullet.Left < 10 || bullet.Left > 860 || bullet.Top < 10 || bullet.Top > 600)
            {
                bullettimer.Stop();
                bullettimer.Dispose();
                bullet.Dispose();
                bullettimer = null;
                bullet = null;
            }
        }



        public void MakeBullet(Form form)
        {
            bullet.BackColor = Color.White;
            bullet.Size = new Size(5, 5);
            bullet.Tag = "bullet";
            bullet.Left = bulletLeft; 
            bullet.Top = bulletTop;
            bullet.BringToFront();

            form.Controls.Add(bullet); 

            bullettimer.Interval = speed;
            bullettimer.Tick += new EventHandler(BulletTimerEvent);
            bullettimer.Start();

           
        }
        


        
    }
}
