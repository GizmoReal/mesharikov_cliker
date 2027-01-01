using System;
using System.Drawing;
using System.Media;
using System.Reflection;
using System.Windows.Forms;

namespace mesharikov_cliker
{
    public partial class Form1 : Form
    {
        private int score = 0;
        private SoundPlayer? clickSound;

        public Form1()
        {
            InitializeComponent();
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            var assembly = Assembly.GetExecutingAssembly();
            Stream? soundStream = assembly.GetManifestResourceStream("mesharikov_cliker.Resources.fret.wav");
            if (soundStream != null)
            {
                clickSound = new SoundPlayer(soundStream);
                clickSound.Load();
            }
            Stream? imgStream = assembly.GetManifestResourceStream("mesharikov_cliker.Resources.photo_5402505198750219562_x_1.png");
            if (imgStream != null)
            {
                pictureBox1.Image = Image.FromStream(imgStream);
            }
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Cursor = Cursors.Hand;
            shetchik.Text = "0";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            score++;
            shetchik.Text = score.ToString();
            clickSound.Play();
        }

        private void shetchik_Click(object sender, EventArgs e)
        {

        }
    }
}
