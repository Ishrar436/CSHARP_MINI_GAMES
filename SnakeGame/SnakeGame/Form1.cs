using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Schema;

namespace SnakeGame
{
    public partial class Form1 : Form
    {
        int col = 50, row = 25;
        int score = 0;
        int dx = 0;
        int dy = 0;
        int front = 0;
        int back = 0;
        Snake[] snakes = new Snake[1250];
        List<int> available = new List<int>();
        bool[,] visit;
        Random rnd = new Random();
        Timer timer = new Timer();
        public Form1()
        {
            InitializeComponent();
            initial();
            launchTimer();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void launchTimer()
        {
            timer.Interval = 50;
            timer.Tick += move;
            timer.Start();
        }
        /* private void move()
         {
             int x = snakes[front].Location.X, y = snakes[front].Location.Y;
             if (dx == 0 && dy == 0) return;
             if (gameOver(x + dx, y + dy))
             {
                 timer.Stop();
                 MessageBox.Show("Game Over");
                 return;
             }
             if (collotionfood(x + dx, y + dy))
             {
                 score += 1;
                 label1.Text = $"Score : {score}";

                 if (hits((y + dy) / 20, (x + dx) / 20)) return;
                 Snake head = new Snake(x + dx, y + dy);
                 front = (front - 1 + 1250) % 1250;
                 snakes[front] = head;
                 visit[head.Location.Y / 20, head.Location.X / 20] = true;
                 Controls.Add(head);
                 RandomFruit();

             }
             if (hits((y + dy) / 20, (x + dx) / 20))
             {
                 return;
             }
             visit[snakes[back].Location.Y / 20, snakes[back].Location.X / 20] = false;
             front = (front = 1 + 1250);
             snakes[front] = snakes[back];
             snakes[front].Location = new Point(x + dx + dy);
             back = (back - 1 + 1250) % 1250;
             visit[(y = dy) / 20, (x + dx) / 20] = true;

         }*/
        private void move(object sender, EventArgs e)
        {
            if (snakes[front] == null)
            {
                timer.Stop();
                MessageBox.Show("Error: snakes[front] is null.");
                return;
            }

            int x = snakes[front].Location.X, y = snakes[front].Location.Y;
            if (dx == 0 && dy == 0) return;

            // Check for game over
            if (gameOver(x + dx, y + dy))
            {
                timer.Stop();
                MessageBox.Show("Game Over");
                return;
            }

            // Check for food collision
            if (collotionfood(x + dx, y + dy))
            {
                score += 1;
                label1.Text = $"Score : {score}";

                if (hits((y + dy) / 20, (x + dx) / 20)) return;

                Snake head = new Snake(x + dx, y + dy);
                front = (front - 1 + 1250) % 1250;
                snakes[front] = head;

                if (snakes[front] == null)
                {
                    timer.Stop();
                    MessageBox.Show("Error: Failed to create new head.");
                    return;
                }

                visit[head.Location.Y / 20, head.Location.X / 20] = true;
                Controls.Add(head);
                RandomFruit();
            }

            if (hits((y + dy) / 20, (x + dx) / 20))
            {
                return;
            }

            // Defensive programming: Check if `snakes[back]` is null, and handle it
            if (snakes[back] == null)
            {
                timer.Stop();
                MessageBox.Show("Error: snakes[back] is null.");
                return;
            }

            visit[snakes[back].Location.Y / 20, snakes[back].Location.X / 20] = false;
            front = (front + 1) % 1250;
            snakes[front] = snakes[back];

            if (snakes[front] != null)
            {
                snakes[front].Location = new Point(x + dx, y + dy);
            }

            back = (back - 1 + 1250) % 1250;
            visit[(y + dy) / 20, (x + dx) / 20] = true;
        }
        private void RandomFruit()
        {
            available.Clear();
            for(int i=0;i<row;i++)
            {
                for(int j=0;j<col;j++)
                {
                    if (!visit[i, j])
                    {
                        available.Add(i * col + j);
                    }

                }
            }
            int idx = rnd.Next(available.Count) % available.Count;
            label1.Left = (available[idx] * 20) % Width;
            label1.Top= (available[idx] * 20) % Height;

        }
        public bool hits(int x, int y)
        {
            if (visit[x, y])
            {
                timer.Stop();
                MessageBox.Show("Snake Hits Body");
                return true;
            }
            return false; // Added this line to ensure the method always returns a value
        }
        private bool collotionfood(int x,int y)
        {
            return x == label1.Location.X && y== label1.Location.Y;
        }
        

        
        private bool gameOver(int x, int y)
        {
            return x<0 || y < 0 || x > 980 || y > 480 ;
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            dx = dy = 0;
            switch(e.KeyCode)
            {
                case Keys.Right:
                    dx = 20;
                    break;
                case Keys.Left:
                    dx = -20;
                    break;
                case Keys.Up:
                    dy = -20;
                    break;
                case Keys.Down:
                    dy = 20;
                    break;
            }
        }

        private void Form1_KeyUp(object sender, KeyEventArgs e)
        {

        }

        /*private void initial()
        {
            visit = new bool[row, col];
            Snake head = new Snake((rnd.Next() % col) * 20, (rnd.Next() % row) * 20);
           // label1.Location = new Point((rnd.Next() % col) * 20, (rnd.Next() % row) * 20);
            for (int i = 0; i < row; i++)
            {
                for(int j=0;j<col;j++)
                {
                    visit[i, j] = false;
                    available.Add(i * col + j);
                }
            }
            visit[head.Location.Y / 20, head.Location.X / 20] = true;
            available.Remove (head.Location.Y / 20 * col + head.Location.X / 20);
            Controls.Add(head);
            snakes[front] = head;



        }*/
        private void initial()
        {
            visit = new bool[row, col];
            Snake head = new Snake((rnd.Next() % col) * 20, (rnd.Next() % row) * 20);

            for (int i = 0; i < row; i++)
            {
                for (int j = 0; j < col; j++)
                {
                    visit[i, j] = false;
                    available.Add(i * col + j);
                }
            }

            visit[head.Location.Y / 20, head.Location.X / 20] = true;
            available.Remove(head.Location.Y / 20 * col + head.Location.X / 20);
            Controls.Add(head);

            // Initialize the array to ensure all elements are not null
            for (int i = 0; i < snakes.Length; i++)
            {
                snakes[i] = new Snake(-1, -1); // Use off-screen location initially
            }
            snakes[front] = head;
        }
    }
}
