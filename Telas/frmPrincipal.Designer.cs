namespace Cadastro.Telas
{
    partial class frmPrincipal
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.cadastroToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCadPessoas = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCadUsuarios = new System.Windows.Forms.ToolStripMenuItem();
            this.relatórioToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRelPessoas = new System.Windows.Forms.ToolStripMenuItem();
            this.menuRelUsuarios = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSenha = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSair = new System.Windows.Forms.ToolStripMenuItem();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cadastroToolStripMenuItem,
            this.relatórioToolStripMenuItem,
            this.menuSenha,
            this.menuSair});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // cadastroToolStripMenuItem
            // 
            this.cadastroToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuCadPessoas,
            this.menuCadUsuarios});
            this.cadastroToolStripMenuItem.Name = "cadastroToolStripMenuItem";
            this.cadastroToolStripMenuItem.Size = new System.Drawing.Size(66, 20);
            this.cadastroToolStripMenuItem.Text = "Cadastro";
            // 
            // menuCadPessoas
            // 
            this.menuCadPessoas.Name = "menuCadPessoas";
            this.menuCadPessoas.Size = new System.Drawing.Size(119, 22);
            this.menuCadPessoas.Text = "Pessoas";
            this.menuCadPessoas.Click += new System.EventHandler(this.menuCadPessoas_Click);
            // 
            // menuCadUsuarios
            // 
            this.menuCadUsuarios.Name = "menuCadUsuarios";
            this.menuCadUsuarios.Size = new System.Drawing.Size(119, 22);
            this.menuCadUsuarios.Text = "Usuários";
            this.menuCadUsuarios.Click += new System.EventHandler(this.menuCadUsuarios_Click);
            // 
            // relatórioToolStripMenuItem
            // 
            this.relatórioToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuRelPessoas,
            this.menuRelUsuarios});
            this.relatórioToolStripMenuItem.Name = "relatórioToolStripMenuItem";
            this.relatórioToolStripMenuItem.Size = new System.Drawing.Size(66, 20);
            this.relatórioToolStripMenuItem.Text = "Relatório";
            // 
            // menuRelPessoas
            // 
            this.menuRelPessoas.Name = "menuRelPessoas";
            this.menuRelPessoas.Size = new System.Drawing.Size(180, 22);
            this.menuRelPessoas.Text = "Pessoas";
            this.menuRelPessoas.Click += new System.EventHandler(this.menuRelPessoas_Click);
            // 
            // menuRelUsuarios
            // 
            this.menuRelUsuarios.Name = "menuRelUsuarios";
            this.menuRelUsuarios.Size = new System.Drawing.Size(180, 22);
            this.menuRelUsuarios.Text = "Usuários";
            this.menuRelUsuarios.Click += new System.EventHandler(this.menuRelUsuarios_Click);
            // 
            // menuSenha
            // 
            this.menuSenha.Name = "menuSenha";
            this.menuSenha.Size = new System.Drawing.Size(86, 20);
            this.menuSenha.Text = "Trocar senha";
            this.menuSenha.Click += new System.EventHandler(this.menuSenha_Click);
            // 
            // menuSair
            // 
            this.menuSair.Name = "menuSair";
            this.menuSair.Size = new System.Drawing.Size(38, 20);
            this.menuSair.Text = "Sair";
            this.menuSair.Click += new System.EventHandler(this.menuSair_Click);
            // 
            // frmPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimizeBox = false;
            this.Name = "frmPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema CRUD";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cadastroToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuCadPessoas;
        private System.Windows.Forms.ToolStripMenuItem menuCadUsuarios;
        private System.Windows.Forms.ToolStripMenuItem relatórioToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem menuRelPessoas;
        private System.Windows.Forms.ToolStripMenuItem menuRelUsuarios;
        private System.Windows.Forms.ToolStripMenuItem menuSenha;
        private System.Windows.Forms.ToolStripMenuItem menuSair;
        private System.Drawing.Printing.PrintDocument printDocument1;
    }
}