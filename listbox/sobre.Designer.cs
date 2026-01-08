namespace listbox
{
    partial class sobre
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
            label1 = new Label();
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            sobreToolStripMenuItem = new ToolStripMenuItem();
            tabuadaToolStripMenuItem = new ToolStripMenuItem();
            limiteToolStripMenuItem = new ToolStripMenuItem();
            incrementarToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BorderStyle = BorderStyle.Fixed3D;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold | FontStyle.Underline, GraphicsUnit.Point, 0);
            label1.Location = new Point(233, 161);
            label1.Name = "label1";
            label1.Size = new Size(330, 78);
            label1.TabIndex = 0;
            label1.Text = "Feito por Lucas Proença :)";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 1;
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
            // incrementarToolStripMenuItem
            // 
            incrementarToolStripMenuItem.Name = "incrementarToolStripMenuItem";
            incrementarToolStripMenuItem.Size = new Size(180, 22);
            incrementarToolStripMenuItem.Text = "Incrementar";
            incrementarToolStripMenuItem.Click += incrementarToolStripMenuItem_Click;
            // 
            // sobre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.MenuHighlight;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(800, 450);
            Controls.Add(label1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "sobre";
            Text = "sobre";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem sobreToolStripMenuItem;
        private ToolStripMenuItem tabuadaToolStripMenuItem;
        private ToolStripMenuItem limiteToolStripMenuItem;
        private ToolStripMenuItem incrementarToolStripMenuItem;
    }
}