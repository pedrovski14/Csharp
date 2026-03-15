using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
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

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

            //string x = txtNumero1.Text;
            //string y = txtNumero2.Text;

                if (txtNumero1.Text == "" || txtNumero2.Text == "")
            {
                MessageBox.Show("Entre valor válido"); 
            }
            double numero1 = Convert.ToDouble(txtNumero1.Text);
            double numero2 = Convert.ToDouble(txtNumero2.Text);

            double sum = numero1 + numero2;
            MessageBox.Show("Soma: " + sum);
   
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string name = txtName.Text;
            string mail = textBox1.Text;
            if (name == "" || mail == "")
            {
                MessageBox.Show("Por favor, insira seu nome.");
                return;
            }
            if (name.Any(char.IsDigit))
            {
                MessageBox.Show("O campo nome não pode conter números.");
                return;
            }


            if (name.Any(ch => !char.IsLetter(ch) && !char.IsWhiteSpace(ch)))

            {
                MessageBox.Show("O campo Nome não pode conter caracteres especiais");
                return;
            }
            if (!mail.Contains("@") || !mail.Contains("."))
            {
                MessageBox.Show("Por favor, insira um email válido.");
                return;
            }

        }


        
        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }
    }
}
