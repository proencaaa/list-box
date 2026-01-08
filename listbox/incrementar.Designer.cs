namespace listbox
{
    partial class incrementar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblInicial = new Label();
            lblFinal = new Label();
            lblIncre = new Label();
            txtIncre = new TextBox();
            txtFinal = new TextBox();
            txtInicial = new TextBox();
            btnExe = new Button();
            btnReset = new Button();
            btnExit = new Button();
            lbResult = new ListBox();
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            sobreToolStripMenuItem = new ToolStripMenuItem();
            tabuadaToolStripMenuItem = new ToolStripMenuItem();
            limiteToolStripMenuItem = new ToolStripMenuItem();
            incrementarToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblInicial
            // 
            lblInicial.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblInicial.Location = new Point(59, 46);
            lblInicial.Name = "lblInicial";
            lblInicial.Size = new Size(127, 23);
            lblInicial.TabIndex = 0;
            lblInicial.Text = "Valor Inicial";
            // 
            // lblFinal
            // 
            lblFinal.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFinal.Location = new Point(59, 88);
            lblFinal.Name = "lblFinal";
            lblFinal.Size = new Size(127, 23);
            lblFinal.TabIndex = 1;
            lblFinal.Text = "Valor Final";
            // 
            // lblIncre
            // 
            lblIncre.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIncre.Location = new Point(59, 134);
            lblIncre.Name = "lblIncre";
            lblIncre.Size = new Size(176, 23);
            lblIncre.TabIndex = 2;
            lblIncre.Text = "Valor do Incremento";
            // 
            // txtIncre
            // 
            txtIncre.Location = new Point(250, 134);
            txtIncre.Name = "txtIncre";
            txtIncre.Size = new Size(100, 23);
            txtIncre.TabIndex = 3;
            // 
            // txtFinal
            // 
            txtFinal.Location = new Point(250, 90);
            txtFinal.Name = "txtFinal";
            txtFinal.Size = new Size(100, 23);
            txtFinal.TabIndex = 4;
            // 
            // txtInicial
            // 
            txtInicial.Location = new Point(250, 46);
            txtInicial.Name = "txtInicial";
            txtInicial.Size = new Size(100, 23);
            txtInicial.TabIndex = 5;
            // 
            // btnExe
            // 
            btnExe.Location = new Point(480, 134);
            btnExe.Name = "btnExe";
            btnExe.Size = new Size(67, 53);
            btnExe.TabIndex = 6;
            btnExe.Text = "Executar";
            btnExe.UseVisualStyleBackColor = true;
            btnExe.Click += btnExe_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(562, 354);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(67, 53);
            btnReset.TabIndex = 7;
            btnReset.Text = "reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(653, 354);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(67, 53);
            btnExit.TabIndex = 8;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lbResult
            // 
            lbResult.FormattingEnabled = true;
            lbResult.ItemHeight = 15;
            lbResult.Location = new Point(66, 197);
            lbResult.Name = "lbResult";
            lbResult.Size = new Size(120, 154);
            lbResult.TabIndex = 9;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 10;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            menuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { sobreToolStripMenuItem, tabuadaToolStripMenuItem, limiteToolStripMenuItem, incrementarToolStripMenuItem });
            menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            menuToolStripMenuItem.Size = new Size(50, 20);
            menuToolStripMenuItem.Text = "Menu";
            // 
            // sobreToolStripMenuItem
            // 
            sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
            sobreToolStripMenuItem.Size = new Size(138, 22);
            sobreToolStripMenuItem.Text = "Sobre";
            sobreToolStripMenuItem.Click += sobreToolStripMenuItem_Click;
            // 
            // tabuadaToolStripMenuItem
            // 
            tabuadaToolStripMenuItem.Name = "tabuadaToolStripMenuItem";
            tabuadaToolStripMenuItem.Size = new Size(138, 22);
            tabuadaToolStripMenuItem.Text = "Tabuada";
            tabuadaToolStripMenuItem.Click += tabuadaToolStripMenuItem_Click;
            // 
            // limiteToolStripMenuItem
            // 
            limiteToolStripMenuItem.Name = "limiteToolStripMenuItem";
            limiteToolStripMenuItem.Size = new Size(138, 22);
            limiteToolStripMenuItem.Text = "Limite";
            limiteToolStripMenuItem.Click += limiteToolStripMenuItem_Click;
            // 
            // incrementarToolStripMenuItem
            // 
            incrementarToolStripMenuItem.Name = "incrementarToolStripMenuItem";
            incrementarToolStripMenuItem.Size = new Size(138, 22);
            incrementarToolStripMenuItem.Text = "Incrementar";
            incrementarToolStripMenuItem.Click += incrementarToolStripMenuItem_Click;
            // 
            // incrementar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(800, 450);
            Controls.Add(lbResult);
            Controls.Add(btnExit);
            Controls.Add(btnReset);
            Controls.Add(btnExe);
            Controls.Add(txtInicial);
            Controls.Add(txtFinal);
            Controls.Add(txtIncre);
            Controls.Add(lblIncre);
            Controls.Add(lblFinal);
            Controls.Add(lblInicial);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "incrementar";
            Text = "incrementar";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblInicial;
        private Label lblFinal;
        private Label lblIncre;
        private TextBox txtIncre;
        private TextBox txtFinal;
        private TextBox txtInicial;
        private Button btnExe;
        private Button btnReset;
        private Button btnExit;
        private ListBox lbResult;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem sobreToolStripMenuItem;
        private ToolStripMenuItem tabuadaToolStripMenuItem;
        private ToolStripMenuItem limiteToolStripMenuItem;
        private ToolStripMenuItem incrementarToolStripMenuItem;
    }
}