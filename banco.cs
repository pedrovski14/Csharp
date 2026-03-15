using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp9
{
    public partial class Form1 : Form
    {
        double saldo = 0;
        double Limite = 0;
        double valor = 0;
        double valor1 = 0;
        
        public Form1()
        {
            InitializeComponent();
        }

        private void exibir1()
        {
            lblLimite.Text = Limite.ToString();
        }
        private void exibir()
        {
            lblSaldo.Text = saldo.ToString();
        }
        private void valorlimite()
        {
            Limite = valor1;
            exibir1();
            
        }
        private void calculardeposito()
        {
            saldo = saldo + valor;
            exibir();
            lstExtrato.Items.Add("Deposito: " + valor.ToString("F2"));
        }

        private void calcularsaque()
        {
            saldo = saldo - valor; 
            exibir();
            lstExtrato.Items.Add("Saque: " + valor.ToString("F2"));
        }

     

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

            valor1 = Convert.ToDouble(TxtLimite.Text);
            valorlimite();
            exibir1();
            TxtLimite.Clear();
            
        }

        private void label3_Click(object sender, EventArgs e)
        {
           
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {   
            
            valor = Convert.ToDouble(TxtValor.Text);
            calculardeposito();
            exibir();
            TxtValor.Clear();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            valor = Convert.ToDouble(TxtValor.Text);
            
            if (saldo + Limite >= valor)
            

            {
                calcularsaque();
                exibir();
                TxtValor.Clear();
            }
            else
            {

                MessageBox.Show("Saldo insuficiente");
            }
           
        }

        private void label4_Click(object sender, EventArgs e)
        {
           
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
