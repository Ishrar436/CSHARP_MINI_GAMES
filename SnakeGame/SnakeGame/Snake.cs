using System;
using System.Drawing;
using System.Windows.Forms;

namespace SnakeGame
{
    class Snake : Label
    {
        public Snake(int x, int y)
        {
            Location = new Point(x, y);
            Size = new Size(20, 20);
            BackColor = Color.Orange;
            Enabled = false;
        }
    }
}