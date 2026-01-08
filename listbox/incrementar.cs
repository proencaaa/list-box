using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace listbox
{
    public partial class incrementar : Form
    {
        public incrementar()
        {
            InitializeComponent();
        }

        private void btnExe_Click(object sender, EventArgs e)
        {
            lbResult.Items.Clear();

            int inicio = int.Parse(txtInicial.Text);
            int fim = int.Parse(txtFinal.Text);
            int incremento = int.Parse(txtIncre.Text);

            if (incremento == 0)
            {
                MessageBox.Show("O incremento não pode ser zero.");
                return;
            }

            if (inicio < fim)
            {
                for (int i = inicio; i <= fim; i += incremento)
                {
                    lbResult.Items.Add(i);
                }
            }
            else
            {
                for (int i = inicio; i >= fim; i -= incremento)
                {
                    lbResult.Items.Add(i);
                }
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtInicial.Clear();
            txtFinal.Clear();
            txtIncre.Clear();
            lbResult.Items.Clear();
        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sobre form2 = new sobre();
            form2.Show();
            this.Hide();
        }

        private void tabuadaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void limiteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            limite form3 = new limite();
            form3.Show();
            this.Hide();
        }

        private void incrementarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            incrementar form4 = new incrementar();
            form4.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
