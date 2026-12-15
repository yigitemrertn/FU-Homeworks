using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace flappy
{
    public class Pipe : DoubleBufferedPanel
    {
       

        PictureBox TopPipe = new PictureBox();
        PictureBox BottomPipe = new PictureBox();
        List<Pipe> pipes = new List<Pipe>();
        

        public Pipe()
        {
            this.Size = new Size(61, 1600); 
            this.BackColor = Color.Transparent;
            this.Location = new Point(580, -70); 
            this.Enabled = false; // Borulara tıklanmasını engelledim

            TopPipe = new PictureBox
            {
                Image = Properties.Resources.pipetop,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Location = new Point(0, 0),
                Size = new Size(61, 500)
            };

            BottomPipe = new PictureBox
            {
                Image = Properties.Resources.pipe_green,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Location = new Point(0, 630),
                Size = new Size(61, 500)
            };

            this.Controls.Add(TopPipe);
            this.Controls.Add(BottomPipe);
        }

        public void CreatePipes(Form form)
        {
            // -450 -70

            Random rnd = new Random();
            int h = rnd.Next(-450, -70);
            Pipe clone = new Pipe();
            clone.Location = new Point(480, h);
            form.Controls.Add(clone);
            //clone.BringToFront();
            pipes.Add(clone);
        }
        public void MovePipes()
        {
            foreach (var pipe in pipes.ToList())
            {
                pipe.Location = new Point(pipe.Location.X - 2, pipe.Location.Y);
            }
        }

        public void RemovePipe()
        {
            foreach (var pipe in pipes.ToList())
            {
                if (pipe.Right < 0)
                {
                    this.Controls.Remove(pipe);
                    pipes.Remove(pipe);
                }
            }

        }

        //Her tick'de player ile boruların çarpışıp çarpışmadığını kontrol et (Yapay zeka ile yapıldı)
        public bool CheckColision(Player player, Form form)
        {
            foreach (var pipe in pipes.ToList())
            {
                // Pipe içindeki boruların koordinatlarını forma göre çevir
                Rectangle topRect = form.RectangleToClient(pipe.TopPipe.RectangleToScreen(pipe.TopPipe.Bounds));
                Rectangle bottomRect = form.RectangleToClient(pipe.BottomPipe.Parent.RectangleToScreen(pipe.BottomPipe.Bounds));

                // Player zaten Form1'e direkt eklendiği için direkt player.Bounds yeterli
                if (player.Bounds.IntersectsWith(topRect) || player.Bounds.IntersectsWith(bottomRect))
                {
                    return true;
                }

            }
            return false;
        }

        public List<Pipe> GetPipes()
        {
            return pipes;
        }

        public void Reset(Form frm)
        {

            foreach (var pipe in pipes.ToList())
            {
                this.Controls.Remove(pipe);
                pipes.Remove(pipe);
                frm.Controls.Remove(pipe);
            }
        }

    }
}
