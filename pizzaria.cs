using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp5
{
   
    public partial class Form1 : Form
    {
        double total = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void boasVindas ()
        {
            MessageBox.Show("Seja bem vindo ao sexto projeto!");
        }
        private void exibirPizza(string pizza, double preco, string descricao)
        {
            MessageBox.Show("Pizza de " + pizza + " R$ " + preco.ToString("F2"));
            total += preco;
            lblTotal.Text = total.ToString("F2");
            lstView.Items.Add(pizza + " - R$ " + preco.ToString("F2"));
        }

        private void calcularSoma(double a, double b)
        {
            double soma = a + b;
            MessageBox.Show("A soma é: " + soma);
        }

        private void validarNome(string nome)
        {
            MessageBox.Show("O nome digitado foi: " + nome);
        }
        private void button2_Click(object sender, EventArgs e)
        {
            validarNome(txtName.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            boasVindas();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            exibirPizza("Calabresa", 20.50, "Calabresa, Mussarela");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            exibirPizza("Mussarela", 30.90, "Mussarela, Tomate");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            exibirPizza("Bacon", 30.00, "Mussarela, Bacon");
        }

        private void button5_Click(object sender, EventArgs e)
        {
            exibirPizza("Frango", 40.00, "Mussarela, Frango");
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void XX_Click(object sender, EventArgs e)
        {

        }
    }
}
