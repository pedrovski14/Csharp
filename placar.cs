using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp6
{
    public partial class Form1 : Form
    {
        int x = 0;
        int y = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void exibir1()
        {
            lblContador1.Text =y.ToString();
        }
        private void exibir()
        {
            lblContador.Text = x.ToString();
        }

        private void aumentar()
        {
            x++;
            exibir();
          
        }

        private void diminuir()
        {
         
         if (x > 0)
         {
             x--;
             exibir();
         }
          
        
            
        }
        private void aumentar1()
        {
            y++;
            exibir1();

        }

        private void diminuir1()
        {
            if (y > 0)
            {
                y--;
                exibir1();
            }
           
        }
        private void button2_Click(object sender, EventArgs e)
        {
           
            aumentar();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            diminuir();
        }

        private void label1_Click(object sender, EventArgs e)
        {
          
            lblContador.Text = ToString();

        }

        private void button3_Click(object sender, EventArgs e)
        {
            diminuir1();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            lblContador1.Text = ToString();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            aumentar1();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            if (x > y)
            {
                MessageBox.Show("Time A venceu");
            }
            else if (y > x)
            {
                MessageBox.Show("Time B venceu");
            }
            else
            {
                MessageBox.Show("EMPATE");
            }
        }
    }
}
