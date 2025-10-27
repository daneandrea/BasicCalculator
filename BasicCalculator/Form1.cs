using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using CalculatorPrivateAssembly;

namespace BasicCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == " " && textBox2.Text == " ")
            {
                MessageBox.Show("Error: Please Input a number to compute");
            }
            else if (comboBox1.Text == " ")
            {
                MessageBox.Show("Error: Please Choose Operator");
            }
            else 
            {
                float number1 = (float)Convert.ToDouble(textBox1.Text);
                float number2 = (float)Convert.ToDouble(textBox2.Text);

                if (comboBox1.Text == "+")
                {
                    float total = BasicComputation.Addition(number1, number2);
                    string totals = total.ToString();
                    richTextBox1.Text = totals;
                }
                else if (comboBox1.Text == "-")
                {
                    float total = BasicComputation.Subraction(number1, number2);
                    string totals = total.ToString();
                    richTextBox1.Text = totals;
                }
                else if (comboBox1.Text == "/")
                {
                    float total = BasicComputation.Division(number1, number2);
                    string totals = total.ToString();
                    richTextBox1.Text = totals;
                }
                else if (comboBox1.Text == "*")
                {
                   float total = BasicComputation.Multiplication(number1, number2);
                    string totals = total.ToString();
                    richTextBox1.Text = totals;
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }
    }
}
