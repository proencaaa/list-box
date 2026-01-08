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
    public partial class limite : Form
    {
        public limite()
        {
            InitializeComponent();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnWhile_Click(object sender, EventArgs e)
        {
            lbResult.Items.Clear();
            int limite = int.Parse(txtLimit.Text);
            int i = 1;
            while (i <= limite)
            {
                lbResult.Items.Add(i);
                i++;
            }
        }

        private void btnDo_Click(object sender, EventArgs e)
        {
            lbResult.Items.Clear();
            int limite = int.Parse(txtLimit.Text);
            int i = 1;
            do
            {
                lbResult.Items.Add(i);
                i++;
            } while (i <= limite);
        }

        private void btnFor_Click(object sender, EventArgs e)
        {
            lbResult.Items.Clear();
            int limite = int.Parse(txtLimit.Text);
            for (int i = 1; i <= limite; i++)
            {
                lbResult.Items.Add(i);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            lbResult.Items.Clear();
            txtLimit.Clear();
            txtPosicao.Clear();
            lblResultado = null;

        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            int posicao = int.Parse(txtPosicao.Text);
            if (posicao >= 0 && posicao < lbResult.Items.Count)
            {
                lblResultado.Text = lbResult.Items[posicao].ToString();
            }
            else
            {
                MessageBox.Show("Posição inválida!");
            }
        }

        private void tabuadaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            sobre form2 = new sobre();
            form2.Show();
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
    }
}

