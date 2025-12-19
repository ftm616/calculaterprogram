using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace calculaterprogram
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
        class calculater
        {
            public int A;
            public int B;

            public calculater(int a, int b)
            {
                A = a;
                B = b;
            }
            public int add()
            {
                return A + B;
            }
            public int sub()
            {
                return A - B;
            }
            public int mul()
            {
                return A * B;
            }
            public int div()
            {
                return A / B;
            }
        }

            private void button1_Click(object sender, EventArgs e)
            {
                int a = int.Parse(textBox1.Text);
                int b = int.Parse(textBox2.Text);
                calculater s = new calculater(a, b);
                label1.Text = s.add().ToString();
            }

        private void button2_Click(object sender, EventArgs e)
        {
            int a = int.Parse(textBox1.Text);
            int b = int.Parse(textBox2.Text);
            calculater s = new calculater(a, b);
            label1.Text = s.sub().ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int a = int.Parse(textBox1.Text);
            int b = int.Parse(textBox2.Text);
            calculater s = new calculater(a, b);
            label1.Text = s.mul().ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int a = int.Parse(textBox1.Text);
            int b = int.Parse(textBox2.Text);
            calculater s = new calculater(a, b);
            label1.Text = s.div().ToString();
        }
    }
    }


