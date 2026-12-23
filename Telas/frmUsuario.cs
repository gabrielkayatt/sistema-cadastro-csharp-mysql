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
    public partial class frmUsuario : Form
    {
        Usuario usuarioLogado = new Usuario();
        public frmUsuario(Usuario usu)
        {
            InitializeComponent();
            usuarioLogado = usu;
        }

        private void frmUsuario_Load(object sender, EventArgs e)
        {
            dgvUsuarios.DataSource = Usuario.buscarUsuarios();
            dgvUsuarios.Columns[0].Visible = false;
            dgvUsuarios.Columns[1].HeaderText = "Nome";
            dgvUsuarios.Columns[2].HeaderText = "E-mail";
            dgvUsuarios.Columns[3].HeaderText = "Login";
            dgvUsuarios.Columns[4].Visible = false;
            dgvUsuarios.Columns[5].Visible = false;
            dgvUsuarios.Columns[6].Visible = false;
            btnSalvar.Enabled = true;
            btnAlterar.Enabled = false;
            btnCancelar.Enabled = false;
            btnExcluir.Enabled = false;

            // Destacar os usuários desativados
            foreach (DataGridViewRow linha in dgvUsuarios.Rows)
            {
                if (linha.Cells[6].Value.ToString() == "0")
                {
                    linha.DefaultCellStyle.ForeColor = Color.Red;
                }
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (verifica())
            {
                Usuario novo = new Usuario(txbNome.Text,
                    txbEmail.Text, txbLogin.Text,
                    cbbNivel.SelectedIndex, 1);
                novo.insere();
                MessageBox.Show("Usuário inserido", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnCancelar.PerformClick();
                dgvUsuarios.DataSource = Usuario.buscarUsuarios();
            }
        }



        private bool verifica()
        {
            if (txbNome.Text == string.Empty)
            {
                MessageBox.Show("Campo obrigatório", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txbNome.Focus();
                return false;
            }

            if (txbEmail.Text == string.Empty)
            {
                MessageBox.Show("Campo obrigatório", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txbEmail.Focus();
                return false;
            }

            if (txbLogin.Text == string.Empty)
            {
                MessageBox.Show("Campo obrigatório", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                txbLogin.Focus();
                return false;
            }

            if (cbbNivel.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione o nível do usuário", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbbNivel.Focus();
                return false;
            }

            return true;
        }





        private void limpaTela()
        {
            txbNome.Clear();
            txbEmail.Clear();
            txbLogin.Clear();
            cbbNivel.SelectedIndex = -1;
            txbNome.Focus();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            limpaTela();
            btnSalvar.Enabled = true;
            btnAlterar.Enabled = false;
            btnCancelar.Enabled = false;
            btnExcluir.Enabled = false;
            dgvUsuarios.DefaultCellStyle.SelectionBackColor = Color.RoyalBlue;
        }

        private void dgvUsuarios_Click(object sender, EventArgs e)
        {
            btnSalvar.Enabled = false;
            btnAlterar.Enabled = true;
            btnCancelar.Enabled = true;
            btnExcluir.Enabled = true;
            dgvUsuarios.DefaultCellStyle.SelectionBackColor = Color.Tomato;
            txbNome.Text = dgvUsuarios.SelectedRows[0].Cells[1].Value.ToString();
            txbEmail.Text = dgvUsuarios.SelectedRows[0].Cells[2].Value.ToString();
            txbLogin.Text = dgvUsuarios.SelectedRows[0].Cells[3].Value.ToString();
            cbbNivel.SelectedIndex = int.Parse(dgvUsuarios.SelectedRows[0].Cells[5].Value.ToString());
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (verifica())
            {
                int id = int.Parse(dgvUsuarios.SelectedRows[0].Cells[0].Value.ToString());
                Usuario altera = new Usuario(id, txbNome.Text, txbEmail.Text,
                                             txbLogin.Text, cbbNivel.SelectedIndex);
                altera.altera();
                MessageBox.Show("Usuário alterado com sucesso", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnCancelar.PerformClick();
                dgvUsuarios.DataSource = Usuario.buscarUsuarios();
            }
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            if(txbLogin.Text == "admin")
            {
                MessageBox.Show("Impossível remover usuário administrador", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                DialogResult pergunta = MessageBox.Show("Deseja desativar este usuário?",
                    "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(pergunta == DialogResult.Yes)
                {
                    int id = int.Parse(dgvUsuarios.SelectedRows[0].Cells[0].Value.ToString());
                    Usuario desativa = new Usuario(id);
                    desativa.desativa();
                    MessageBox.Show("Usuário desativado", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    btnCancelar.PerformClick();
                    dgvUsuarios.DataSource = Usuario.buscarUsuarios();
                    // Destacar os usuários desativados
                    foreach (DataGridViewRow linha in dgvUsuarios.Rows)
                    {
                        if (linha.Cells[6].Value.ToString() == "0")
                        {
                            linha.DefaultCellStyle.ForeColor = Color.Red;
                        }
                    }
                }
            }
        }

        private void dgvUsuarios_DoubleClick(object sender, EventArgs e)
        {
            int ativo = int.Parse(dgvUsuarios.SelectedRows[0].Cells[6].Value.ToString());
            int id = int.Parse(dgvUsuarios.SelectedRows[0].Cells[0].Value.ToString());
            if (ativo == 0)
            {
                DialogResult pergunta = MessageBox.Show("Deseja reativar este usuário",
                    "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if(pergunta == DialogResult.Yes)
                {
                    Usuario ativa = new Usuario(id);
                    ativa.ativa();
                    MessageBox.Show("Usuário ativado", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    btnCancelar.PerformClick();
                    dgvUsuarios.DataSource = Usuario.buscarUsuarios();
                    // Destacar os usuários desativados
                    foreach (DataGridViewRow linha in dgvUsuarios.Rows)
                    {
                        if (linha.Cells[6].Value.ToString() == "0")
                        {
                            linha.DefaultCellStyle.ForeColor = Color.Red;
                        }
                    }
                }
            }
        }
    }
}
