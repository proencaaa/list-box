namespace listbox
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtNum = new TextBox();
            label1 = new Label();
            cbOperacao = new ComboBox();
            lbTabu = new ListBox();
            btnExe = new Button();
            btnReset = new Button();
            btnSair = new Button();
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            tabuadaToolStripMenuItem = new ToolStripMenuItem();
            sobreToolStripMenuItem = new ToolStripMenuItem();
            limiteToolStripMenuItem = new ToolStripMenuItem();
            incrementarToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // txtNum
            // 
            txtNum.Location = new Point(260, 95);
            txtNum.Name = "txtNum";
            txtNum.Size = new Size(130, 23);
            txtNum.TabIndex = 0;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(72, 84);
            label1.Name = "label1";
            label1.Size = new Size(171, 43);
            label1.TabIndex = 1;
            label1.Text = "Qual tabuada deseja saber?";
            // 
            // cbOperacao
            // 
            cbOperacao.FormattingEnabled = true;
            cbOperacao.Location = new Point(260, 134);
            cbOperacao.Name = "cbOperacao";
            cbOperacao.Size = new Size(121, 23);
            cbOperacao.TabIndex = 2;
            // 
            // lbTabu
            // 
            lbTabu.FormattingEnabled = true;
            lbTabu.ItemHeight = 15;
            lbTabu.Location = new Point(72, 220);
            lbTabu.Name = "lbTabu";
            lbTabu.Size = new Size(187, 334);
            lbTabu.TabIndex = 3;
            // 
            // btnExe
            // 
            btnExe.Location = new Point(425, 220);
            btnExe.Name = "btnExe";
            btnExe.Size = new Size(86, 74);
            btnExe.TabIndex = 4;
            btnExe.Text = "Executar";
            btnExe.UseVisualStyleBackColor = true;
            btnExe.Click += btnExe_Click;
            // 
            // btnReset
            // 
            btnReset.Location = new Point(425, 517);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(45, 37);
            btnReset.TabIndex = 5;
            btnReset.Text = "reset";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // btnSair
            // 
            btnSair.Location = new Point(492, 517);
            btnSair.Name = "btnSair";
            btnSair.Size = new Size(45, 37);
            btnSair.TabIndex = 6;
            btnSair.Text = "Exit";
            btnSair.UseVisualStyleBackColor = true;
            btnSair.Click += btnSair_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(660, 24);
            menuStrip1.TabIndex = 7;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            menuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { tabuadaToolStripMenuItem, sobreToolStripMenuItem, limiteToolStripMenuItem, incrementarToolStripMenuItem });
            menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            menuToolStripMenuItem.Size = new Size(50, 20);
            menuToolStripMenuItem.Text = "Menu";
            // 
            // tabuadaToolStripMenuItem
            // 
            tabuadaToolStripMenuItem.Name = "tabuadaToolStripMenuItem";
            tabuadaToolStripMenuItem.Size = new Size(180, 22);
            tabuadaToolStripMenuItem.Text = "Tabuada";
            tabuadaToolStripMenuItem.Click += tabuadaToolStripMenuItem_Click;
            // 
            // sobreToolStripMenuItem
            // 
            sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
            sobreToolStripMenuItem.Size = new Size(180, 22);
            sobreToolStripMenuItem.Text = "Sobre";
            sobreToolStripMenuItem.Click += sobreToolStripMenuItem_Click;
            // 
            // limiteToolStripMenuItem
            // 
            limiteToolStripMenuItem.Name = "limiteToolStripMenuItem";
            limiteToolStripMenuItem.Size = new Size(180, 22);
            limiteToolStripMenuItem.Text = "Limite";
            limiteToolStripMenuItem.Click += limiteToolStripMenuItem_Click;
            // 
            // incrementarToolStripMenuItem
            // 
            incrementarToolStripMenuItem.Name = "incrementarToolStripMenuItem";
            incrementarToolStripMenuItem.Size = new Size(180, 22);
            incrementarToolStripMenuItem.Text = "Incrementar";
            incrementarToolStripMenuItem.Click += incrementarToolStripMenuItem_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            ClientSize = new Size(660, 642);
            Controls.Add(btnSair);
            Controls.Add(btnReset);
            Controls.Add(btnExe);
            Controls.Add(lbTabu);
            Controls.Add(cbOperacao);
            Controls.Add(label1);
            Controls.Add(txtNum);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtNum;
        private Label label1;
        private ComboBox cbOperacao;
        private ListBox lbTabu;
        private Button btnExe;
        private Button btnReset;
        private Button btnSair;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem tabuadaToolStripMenuItem;
        private ToolStripMenuItem sobreToolStripMenuItem;
        private ToolStripMenuItem limiteToolStripMenuItem;
        private ToolStripMenuItem incrementarToolStripMenuItem;
    }
}
