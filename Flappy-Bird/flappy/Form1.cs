using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace flappy
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
        }
        Player player = new Player();
        Pipe pipe = new Pipe();
        Floor floor = new Floor();
        Score score = new Score();
        int tick = 0;
        private void pictureGetReady_Click(object sender, EventArgs e)
        {
            gameTimer.Start();
            pictureGetReady.Visible = false;
            pictureGetReady.Enabled = false;
            pictureBox1.Visible = false;
            this.Controls.Add(player);
            this.Controls.Add(pipe);
            this.Controls.Add(floor);
            this.Controls.Add(score);


        }

        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (pipe.CheckColision(player,this) || floor.CheckColision(this,player))
            {
                pictureBox1.Visible = true;
                gameTimer.Stop();

                System.Threading.Thread.Sleep(500);
                pictureBox1.Show();
                pictureBox1.Enabled = false;
                pictureGetReady.Visible = true;
                pictureGetReady.Enabled = true;
                player.Reset();
                pipe.Reset(this);
                score.Reset();
                this.Controls.Remove(player);
                this.Controls.Remove(pipe);
                this.Controls.Remove(floor);
                this.Controls.Remove(score);
            }
            tick++;
            if (tick % 10 == 0) player.Animate();
            if (mouse) player.Fly();
            else { player.Drop(); }
            if (tick % 150 == 0)
            {
                pipe.CreatePipes(this);
            }
            pipe.MovePipes();
            pipe.RemovePipe();


            score.Write(pipe.GetPipes());


        }

        //Mouse basılı tutulma/bırakılma durumu
        bool mouse = false;
        private void Form1_MouseDown(object sender, MouseEventArgs e){mouse = true;}
        private void Form1_MouseUp(object sender, MouseEventArgs e) {mouse = false;}

        private void Form1_Load(object sender, EventArgs e)
        {

        }


    }
}
