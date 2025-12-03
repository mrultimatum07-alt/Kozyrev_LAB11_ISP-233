using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        int currentIndex = 1;
        private readonly object[] images =
        {
            Properties.Resources._1,
            Properties.Resources._2,
            Properties.Resources._3,
            Properties.Resources._4
        };
        public Form1()
        {
            InitializeComponent();
            ShowImage();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            currentIndex--;
            if (currentIndex < 0) currentIndex = images.Length - 1;
            ShowImage();
        }

        private void next_BTW_Click(object sender, EventArgs e)
        {
            currentIndex++;
            if (currentIndex >= images.Length) currentIndex = 0;
            ShowImage();

        }

        private void ShowImage()
        {
            pictureBox1.Image = (System.Drawing.Image)images[currentIndex];
        }

      
    }
}
