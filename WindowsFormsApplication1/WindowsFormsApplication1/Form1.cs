using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            double l_TB = Convert.ToDouble(textBox1.Text);
            double p_TB = Convert.ToDouble(textBox3.Text);
            double r_TB = Convert.ToDouble(textBox2.Text);
            double R_TB = Convert.ToDouble(textBox4.Text);

            double vol1_TB = CalculateVolume(l_TB, r_TB, R_TB);
            double mas2_TB = CalculateMass(vol1_TB, p_TB);

            textBox5.Text = vol1_TB.ToString();
            textBox6.Text = mas2_TB.ToString();
        }

        private double CalculateVolume(double l_TB, double r_TB, double R_TB)
        {
            return l_TB * 3.14159 * (R_TB * R_TB - r_TB * r_TB);
        }

        private double CalculateMass(double vol1_TB, double p_TB)
        {
            return vol1_TB * p_TB;
        }



        public void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        public void textBox5_TextChanged(object sender, EventArgs e)
        {
          //  textBox5.Text = vol1.ToString();
        }

        public void textBox6_TextChanged(object sender, EventArgs e)
        {
          //  textBox6.Text = mas2.ToString();
        }




        public double l_TB { get; set; }
        public double p_TB { get; set; }
        public double r_TB { get; set; }
        public double R_TB { get; set; }
        public double vol1_TB { get; set; }
        public double mas2_TB { get; set; } 
    }
}
