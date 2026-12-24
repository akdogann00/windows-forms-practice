using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _29.arrayswapinforms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int[] numbers = { 10, 20, 30 };

            int temp = numbers[0];
            numbers[0] = numbers[2];
            numbers[2] = temp;

            label1.Text = $"{numbers[0]} {numbers[1]} {numbers[2]}";
        }
    }
}
