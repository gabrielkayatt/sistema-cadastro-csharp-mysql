using Cadastro.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cadastro
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            if (verifica())
            {
                try
                {
                    Usuario.login(txbLogin.Text, txbSenha.Text);
                    txbLogin.Clear();
                    txbSenha.Clear();
                    txbLogin.Focus();
                }
                catch (Exception erro)
                {

                    MessageBox.Show(erro.Message, "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }


        private Boolean verifica()
        {
            if(txbLogin.Text == string.Empty)
            {
                MessageBox.Show("Campo obrigatório", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txbLogin.Focus();
                return false;
            }

            if (txbSenha.Text == string.Empty)
            {
                MessageBox.Show("Campo obrigatório", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txbSenha.Focus();
                return false;
            }

            return true;
        }

        private void frmLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult sair = MessageBox.Show("Deseja fechar o sistema?",
                "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if(sair == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        private void btnSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txbLogin_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == 13)
            {
                if (verifica())
                {
                    btnEntrar.PerformClick();
                }
            }
        }

        private void txbSenha_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == 13)
            {
                if (verifica())
                {
                    btnEntrar.PerformClick();
                }
            }
        }
    }
}
