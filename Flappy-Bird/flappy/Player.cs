using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace flappy
{
    public class Player : PictureBox
    {

        Image first = Properties.Resources.yellowbird_downflap;
        Image second = Properties.Resources.yellowbird_midflap;
        Image third = Properties.Resources.yellowbird_upflap;
        public Player()
        {    
            this.Image = first;
            this.SizeMode = PictureBoxSizeMode.StretchImage;
            this.BackColor = Color.Transparent;
            this.Location = new Point(52, 245);
            this.Visible = true;
            this.Size = new Size(53, 43);
        }
        public void Fly()
        {
            if (this.Location.Y > 0)
            {
                this.Location = new Point(this.Location.X, this.Location.Y - 5);
            }
        }

        public void Drop()
        {
            this.Location = new Point(this.Location.X, this.Location.Y + 3);
        }

        public void Animate()
        {
            List<Image> frames = new List<Image>
            {
                first, second, third
            };

            if (this.Image == frames[0])
            {
                this.Image = frames[1];
            }
            else if (this.Image == frames[1])
            {
                this.Image = frames[2];
            }
            else if (this.Image == frames[2])
            {
                this.Image = frames[0];
            }
        }

        public void Reset()
        {
            this.Location = new Point(52, 245);
            this.Image = first;

        }
    }
}
