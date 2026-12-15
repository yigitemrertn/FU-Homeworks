using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace flappy
{
    public class Score : DoubleBufferedPanel
    {
        List<Image> nums = new List<Image>();
        PictureBox ten = new PictureBox();
        PictureBox one = new PictureBox();
        int score = 0;
        public Score()
        {
            this.Size = new Size(60, 40);
            this.Location = new Point(12, 12);
            this.BackColor = Color.Transparent;
            this.Visible = true;
            ten = new PictureBox
            {
                Image = Properties.Resources._0,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Location = new Point(0, 0),
                Size = new Size(30,40)
            };

            one = new PictureBox
            {
                Image = Properties.Resources._0,
                SizeMode = PictureBoxSizeMode.StretchImage,
                BackColor = Color.Transparent,
                Location = new Point(30,0),
                Size = new Size(30,40)
            };

            this.Controls.Add(ten);
            this.Controls.Add(one);


            nums.Add(Properties.Resources._0);
            nums.Add(Properties.Resources._1);
            nums.Add(Properties.Resources._2);
            nums.Add(Properties.Resources._3);
            nums.Add(Properties.Resources._4);
            nums.Add(Properties.Resources._5);
            nums.Add(Properties.Resources._6);
            nums.Add(Properties.Resources._7);
            nums.Add(Properties.Resources._8);
            nums.Add(Properties.Resources._9);

        }




        public void Write(List<Pipe> list)
        {
            foreach (var pipe in list.ToList())
            {
                if (pipe.Location.X == 52)
                {
                    score++;
                    this.one.Image = nums[score % 10];
                    this.ten.Image = nums[Convert.ToInt32(score / 10)];
                }
            }
           
        }

        public void Reset()
        {
            score = 0;
            this.one.Image = nums[0];
            this.ten.Image = nums[0];
        }
    }
}
