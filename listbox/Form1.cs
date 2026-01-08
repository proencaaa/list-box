namespace listbox
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnExe_Click(object sender, EventArgs e)
        {
            lbTabu.Items.Clear();

            if (double.TryParse(txtNum.Text, out double numero))
            {
                if (cbOperacao.SelectedItem == null)
                {
                    MessageBox.Show("Por favor, selecione uma operação.");
                    return;
                }

                string operacao = cbOperacao.SelectedItem.ToString();

                for (int i = 0; i <= 10; i++)
                {
                    double resultado = 0;
                    string linha = "";


                    if (operacao == "Multiplicação")
                    {
                        resultado = numero * i;
                        linha = $"{numero} x {i} = {resultado}";
                    }

                    lbTabu.Items.Add(linha);
                }
            }
            else
            {
                MessageBox.Show("Digite um número válido.");
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cbOperacao.Items.Clear();
            cbOperacao.Items.Add("Multiplicação");
            cbOperacao.SelectedIndex = 0;
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            lbTabu.Items.Clear();
            txtNum.Clear();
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
