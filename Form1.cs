using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taxameter___C_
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
            try
            {
                double km = Convert.ToDouble(textBox1.Text);

                double acilis = 15;
                double kmBasi = 3.20;
                double minUcret = 50;

                double toplam = km * kmBasi + acilis;

                if (toplam < minUcret)
                {
                    label1.Text = "Preis: 50 € (Mindestbetrag)";
                }
                else
                {
                    label1.Text = "Preis: " + toplam.ToString("0.00") + " €";
                }
            }
            catch
            {
                label1.Text = "Bitte gültige km eingeben";
            }

        }

        private void textBox1_Enter(object sender, EventArgs e)
        {
            if (textBox1.Text == "z.B. 5")
            {
                textBox1.Text = "";
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
