using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace flappy
{
    public class Floor : PictureBox
    {
        public Floor()
        {
            this.Image = Properties.Resources._base;
            this.SizeMode = PictureBoxSizeMode.StretchImage;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Location = new System.Drawing.Point(-12, 634);
            this.Size = new System.Drawing.Size(506, 180);
            this.Visible = true;
            this.Enabled = false;
        }

        public bool CheckColision(Form form, Player player) // Yapay zekadan ufak kopya
        {
            return player.Bounds.IntersectsWith(this.Bounds);
        }
    }
}              
