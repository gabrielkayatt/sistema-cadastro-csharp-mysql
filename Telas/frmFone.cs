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

namespace Cadastro.Telas
{
    public partial class frmFone : Form
    {
        string fone;
        int idFone;
        int idPessoa;
        int qtd;

        public frmFone(string recebeFone, int recebeidFone, 
                       int recebeidPessoa, int recebeQtd)
        {
            InitializeComponent();
            fone = recebeFone;
            idFone = recebeidFone;
            idPessoa = recebeidPessoa;
            qtd = recebeQtd;
        }

        private void frmFone_Load(object sender, EventArgs e)
        {
            mskFone.Text = fone;
            if(qtd == 1)
            {
                btnExcluir.Enabled = false;
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            btnLimpar.Enabled = false;
            btnSalvar.Enabled = true;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            mskFone.Clear();
            mskFone.Focus();
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            string fone = new string(mskFone.Text.Where(char.IsDigit).ToArray());
            if(fone.Length != 11)
            {
                MessageBox.Show("Preencha o fone corretamente", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Fone novo = new Fone(idPessoa, mskFone.Text);
                novo.insereFone(idPessoa);
                MessageBox.Show("Fone adicionado", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            string fone = new string(mskFone.Text.Where(char.IsDigit).ToArray());
            if (fone.Length != 11)
            {
                MessageBox.Show("Preencha o fone corretamente", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                Fone altera = new Fone(idFone, mskFone.Text);
                altera.alteraFone();
                MessageBox.Show("Fone alterado", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            DialogResult pergunta = MessageBox.Show("Deseja apagar este fone?","Aviso",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(pergunta == DialogResult.Yes)
            {
                Fone exclui = new Fone(idFone);
                exclui.excluiFone();
                MessageBox.Show("Fone removido", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
            }
        }
    }
}
