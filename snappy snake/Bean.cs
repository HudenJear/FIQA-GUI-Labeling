using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using Renci.SshNet;

namespace snappy_snake
{
    // Food class
    public class Bean
    {
        // Top-left coordinate for drawing the food
        private Point _origin;

        public Point Origin
        {
            get { return _origin; }
            set { _origin = value; }
        }

        // Display the food
        public void ShowBean(Graphics g)
        {
            // Define a red brush
            SolidBrush brush = new SolidBrush(Color.Red);
            // Draw a filled rectangle to represent the food
            g.FillRectangle(brush, Origin.X, Origin.Y, 15, 15);
        }

        public void UnShowBean(Graphics g)
        {
            // Define a brush with the system background color
            SolidBrush brush = new SolidBrush(Color.Silver);
            // Draw a filled rectangle in the background color, i.e. the food has been eaten
            g.FillRectangle(brush, Origin.X, Origin.Y, 15, 15);
        }
    }
}
