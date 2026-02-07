using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            double value1, value2, value3, value4, value5;
            double.TryParse(textBox1.Text, out value1); 
            double.TryParse(textBox2.Text, out value2); 
            double.TryParse(textBox3.Text, out value3);
            double.TryParse(textBox4.Text, out value4);
            double.TryParse(textBox5.Text, out value5);
            
            double max = Math.Max(Math.Max(Math.Max(Math.Max(value1, value2), value3), value4), value5);
            double min = Math.Min(Math.Min(Math.Min(Math.Min(value1, value2), value3), value4), value5);
            double abs1 = Math.Abs(value1);
            double abs2 = Math.Abs(value2);
            double abs3 = Math.Abs(value3);
            double abs4 = Math.Abs(value4);
            double abs5 = Math.Abs(value5);
            double sqr1 = Math.Sqrt(value1);
            double sqr2 = Math.Sqrt(value2);
            double sqr3 = Math.Sqrt(value3);
            double sqr4 = Math.Sqrt(value4);
            double sqr5 = Math.Sqrt(value5);
            double flr1 = Math.Floor(value1);
            double flr2 = Math.Floor(value2);
            double flr3 = Math.Floor(value3);
            double flr4 = Math.Floor(value4);
            double flr5 = Math.Floor(value5);



            MessageBox.Show($"Results:" + 
                $"\nAbsolute Values: {abs1},{abs2},{abs3},{abs4},{abs5}" +
                $"\nSquare Roots: {sqr1:F2},{sqr2:F2},{sqr3:F2},{sqr4:F2},{sqr5:F2}" +
                $"\nFloor Values: {flr1},{flr2},{flr3},{flr4},{flr5}" +
                $"\nMaximum Value: {max}" +
                $"\nMinimum Value: {min}"
                ).ToString();
             

                

        }
        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            textBox4.Clear();
            textBox5.Clear();
            textBox1.Focus();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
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
        private void textBox5_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
