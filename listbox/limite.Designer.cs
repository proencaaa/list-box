namespace listbox
{
    partial class limite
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
            lblLimit = new Label();
            txtLimit = new TextBox();
            lblBuscar = new Label();
            lbResult = new ListBox();
            comboBox1 = new ComboBox();
            btnWhile = new Button();
            btnDo = new Button();
            btnFor = new Button();
            btnBuscar = new Button();
            txtPosicao = new TextBox();
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            sobreToolStripMenuItem = new ToolStripMenuItem();
            tabuadaToolStripMenuItem = new ToolStripMenuItem();
            limiteToolStripMenuItem = new ToolStripMenuItem();
            btnReset = new Button();
            btnExit = new Button();
            lblResultado = new Label();
            incrementarToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // lblLimit
            // 
            lblLimit.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLimit.Location = new Point(48, 76);
            lblLimit.Name = "lblLimit";
            lblLimit.Size = new Size(148, 36);
            lblLimit.TabIndex = 0;
            lblLimit.Text = "Defina um Limite";
            // 
            // txtLimit
            // 
            txtLimit.Location = new Point(222, 78);
            txtLimit.Name = "txtLimit";
            txtLimit.Size = new Size(100, 23);
            txtLimit.TabIndex = 1;
            // 
            // lblBuscar
            // 
            lblBuscar.BorderStyle = BorderStyle.Fixed3D;
            lblBuscar.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblBuscar.Location = new Point(48, 127);
            lblBuscar.Name = "lblBuscar";
            lblBuscar.Size = new Size(128, 23);
            lblBuscar.TabIndex = 2;
            lblBuscar.Text = "Buscar Posição";
            // 
            // lbResult
            // 
            lbResult.FormattingEnabled = true;
            lbResult.ItemHeight = 15;
            lbResult.Location = new Point(48, 262);
            lbResult.Name = "lbResult";
            lbResult.Size = new Size(120, 169);
            lbResult.TabIndex = 3;
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(222, 243);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(121, 23);
            comboBox1.TabIndex = 4;
            // 
            // btnWhile
            // 
            btnWhile.Location = new Point(623, 91);
            btnWhile.Name = "btnWhile";
            btnWhile.Size = new Size(67, 59);
            btnWhile.TabIndex = 5;
            btnWhile.Text = "While";
            btnWhile.UseVisualStyleBackColor = true;
            btnWhile.Click += btnWhile_Click;
            // 
            // btnDo
            // 
            btnDo.Location = new Point(623, 164);
            btnDo.Name = "btnDo";
            btnDo.Size = new Size(67, 59);
            btnDo.TabIndex = 6;
            btnDo.Text = "DoWhile";
            btnDo.UseVisualStyleBackColor = true;
            btnDo.Click += btnDo_Click;
            // 
            // btnFor
            // 
            btnFor.Location = new Point(623, 243);
            btnFor.Name = "btnFor";
            btnFor.Size = new Size(67, 59);
            btnFor.TabIndex = 7;
            btnFor.Text = "For";
            btnFor.UseVisualStyleBackColor = true;
            btnFor.Click += btnFor_Click;
            // 
            // btnBuscar
            // 
            btnBuscar.Location = new Point(623, 321);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(67, 59);
            btnBuscar.TabIndex = 9;
            btnBuscar.Text = "Buscar posição";
            btnBuscar.UseVisualStyleBackColor = true;
            btnBuscar.Click += btnBuscar_Click;
            // 
            // txtPosicao
            // 
            txtPosicao.Location = new Point(222, 127);
            txtPosicao.Name = "txtPosicao";
            txtPosicao.Size = new Size(100, 23);
            txtPosicao.TabIndex = 10;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(870, 24);
            menuStrip1.TabIndex = 11;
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
            sobreToolStripMenuItem.Size = new Size(180, 22);
            sobreToolStripMenuItem.Text = "Sobre";
            sobreToolStripMenuItem.Click += sobreToolStripMenuItem_Click;
            // 
            // tabuadaToolStripMenuItem
            // 
            tabuadaToolStripMenuItem.Name = "tabuadaToolStripMenuItem";
            tabuadaToolStripMenuItem.Size = new Size(180, 22);
            tabuadaToolStripMenuItem.Text = "Tabuada";
            tabuadaToolStripMenuItem.Click += tabuadaToolStripMenuItem_Click;
            // 
            // limiteToolStripMenuItem
            // 
            limiteToolStripMenuItem.Name = "limiteToolStripMenuItem";
            limiteToolStripMenuItem.Size = new Size(180, 22);
            limiteToolStripMenuItem.Text = "Limite";
            limiteToolStripMenuItem.Click += limiteToolStripMenuItem_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(377, 496);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(52, 44);
            btnReset.TabIndex = 12;
            btnReset.Text = "Reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(462, 496);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(52, 44);
            btnExit.TabIndex = 13;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblResultado
            // 
            lblResultado.Location = new Point(222, 287);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(100, 144);
            lblResultado.TabIndex = 14;
            // 
            // incrementarToolStripMenuItem
            // 
            incrementarToolStripMenuItem.Name = "incrementarToolStripMenuItem";
            incrementarToolStripMenuItem.Size = new Size(180, 22);
            incrementarToolStripMenuItem.Text = "incrementar";
            incrementarToolStripMenuItem.Click += incrementarToolStripMenuItem_Click;
            // 
            // limite
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Highlight;
            ClientSize = new Size(870, 573);
            Controls.Add(lblResultado);
            Controls.Add(btnExit);
            Controls.Add(btnReset);
            Controls.Add(txtPosicao);
            Controls.Add(btnBuscar);
            Controls.Add(btnFor);
            Controls.Add(btnDo);
            Controls.Add(btnWhile);
            Controls.Add(comboBox1);
            Controls.Add(lbResult);
            Controls.Add(lblBuscar);
            Controls.Add(txtLimit);
            Controls.Add(lblLimit);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "limite";
            Text = "limite";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblLimit;
        private TextBox txtLimit;
        private Label lblBuscar;
        private ListBox lbResult;
        private ComboBox comboBox1;
        private Button btnWhile;
        private Button btnDo;
        private Button btnFor;
        private Button btnBuscar;
        private TextBox txtPosicao;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem sobreToolStripMenuItem;
        private ToolStripMenuItem tabuadaToolStripMenuItem;
        private ToolStripMenuItem limiteToolStripMenuItem;
        private Button btnReset;
        private Button btnExit;
        private Label lblResultado;
        private ToolStripMenuItem incrementarToolStripMenuItem;
    }
}