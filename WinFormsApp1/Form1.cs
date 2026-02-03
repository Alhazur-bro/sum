using System;
using System.Windows.Forms;

namespace WinFormsApp1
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
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }
        private void button1_Click(object sender, EventArgs e)
        {
         string input = textBox1.Text;
           if (!int.TryParse(input,out int N))
            {
                MessageBox.Show("¬ведите число!");
                    return;
            }
           int sum = 0;
            for (int i = 1; i <= N; i++)
            {
             sum += i;
            }

            MessageBox.Show($"—умма чисел от 1 до {N} равна {sum}");
        }
    }
}