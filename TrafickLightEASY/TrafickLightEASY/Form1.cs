using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrafickLightEASY
{
    public partial class Form1: Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void SetLight(Color color, string message) {
            panel1.BackColor = color;
            label1.Text = message;
        }
        private void button1_Click(object sender, EventArgs e) {
           SetLight(Color.Red, "Cтоп!");
        }

        private void button3_Click(object sender, EventArgs e) {
            SetLight(Color.Yellow, "Жди!");

        }

        private void button2_Click(object sender, EventArgs e) {
            SetLight(Color.Green, "Беги!");

        }

        private void label1_Click(object sender, EventArgs e) {

        }
    }
}
