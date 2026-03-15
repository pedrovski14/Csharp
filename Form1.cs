using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {

        Dictionary<string, (string Nome, decimal Preco) > produtos = new Dictionary <string, (string, decimal)>();
        decimal totalGeral = 0;
        

        public Form1()
        {
            InitializeComponent();
            CarregarProdutos();
        }

        private void CarregarProdutos()
        {
        //A letra m no valor serve para dizer ao C# que aquele número é do tipo decimal
        produtos.Add("10001", ("Arroz 5kg", 25.50m));
        produtos.Add("10002", ("Feijão 1kg", 8.90m));
        produtos.Add("10003", ("Leite Integral", 4.20m));
        produtos.Add("10004", ("Café 5kg", 12.00m));

        }

       private void ProcessarVenda(String codigo)
        {
            if (produtos.ContainsKey(codigo))
            {
                var produto = produtos[codigo];
                string linha = codigo + " " + produto.Nome + "R$ " + produto.Preco;

                //2. Adicionamos diretamente no Listbox (lstVenda)
                lstVenda.Items.Add(linha);
                //3. Atualizamos o total
                totalGeral += produto.Preco;
                lblTotal.Text = $" {totalGeral:C2}";
                //4. Limpamos o campo para o próximo código 
                txtCodigo.Clear();
            }
            else
            {
                MessageBox.Show("Produto não encontrado!");
                txtCodigo.Clear();
            }
        }
            
      
        

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtCodigo_TextChanged(object sender, EventArgs e)
        {
            //Quando o texto chegar a 5 digitos, processamos automaticamente 
            if (txtCodigo.Text.Length == 5)
            {
                ProcessarVenda(txtCodigo.Text);
            }
        }
    }
}
