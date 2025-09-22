using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ЛБ1._2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        { 
        
        }   
        public int Square
        {
            get
            {
                return Width * Height;
            }
            set
            {
                float k = Width / (Height * 1.0f);//1/2.0=0.5
                Height = (int)Math.Sqrt(value / k);
                Width = (int)(Height * k);
            }
        }
        private void button1_Click_1(object sender, EventArgs e)
        {
            foreach (Control control in Controls)
            {
                if (control.Tag != null && control.Tag.ToString() == "1")
                {
                    if (control.Top > 0)
                    {
                        control.Top--;
                    }
                }
            }
        }
        private void button2_Click(object sender, EventArgs e)
        {
            foreach (Control control in Controls)
            {
                if (control.Tag != null && control.Tag.ToString() == "1")
                {
                    if (control.Left > 0)
                    {
                        control.Left--;
                    }
                }
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            foreach (Control control in Controls)
            {
                if (control.Tag != null && control.Tag.ToString() == "1")
                {
                    if (control.Right < ClientSize.Width)
                    {
                        control.Left++;
                    }
                }
            }
        }
        private void button4_Click_1(object sender, EventArgs e)
        {
            foreach (Control control in Controls)
            {
                if (control.Tag != null && control.Tag.ToString() == "1")
                {
                    if (control.Bottom < ClientSize.Height)
                    {
                        control.Top++;
                    }
                }
            }
        }
        private void button5_Click(object sender, EventArgs e)
        {
            ((Button)sender).Tag = Convert.ToInt32(((Button)sender).Tag) * (-1);

        }
        private void button6_Click(object sender, EventArgs e)
        {
            ((Button)sender).Tag = Convert.ToInt32(((Button)sender).Tag) * (-1);

        }
        private void button7_Click_1(object sender, EventArgs e)
        {
            ((Button)sender).Tag = Convert.ToInt32(((Button)sender).Tag) * (-1);
        }
        private void button8_Click_1(object sender, EventArgs e)
        {
            textBox1.Text = Square.ToString();
        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            Square = Convert.ToInt32(textBox1.Text);

        }
        private void button10_Click(object sender, EventArgs e)
        {
            UpdateMovableButtonCount();
        }
        
        private int CountMovableButtons()
        {
            int count = 0;
            foreach (Control control in Controls)
            {
                if (control is Button && control.Tag != null && control.Tag.ToString() == "1")
                {
                    count++;
                }
            }
            return count;
        }
        private void UpdateMovableButtonCount()
        {
            textBox1.Text = CountMovableButtons().ToString();
        }
    }
}