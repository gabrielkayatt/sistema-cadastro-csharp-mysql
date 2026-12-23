using Cadastro.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cadastro.Telas
{
    public partial class frmPessoas : Form
    {
        Usuario usuarioLogado = new Usuario();
        public frmPessoas(Usuario usu)
        {
            InitializeComponent();
            usuarioLogado = usu;
        }

        private void btnFoto_Click(object sender, EventArgs e)
        {
            OpenFileDialog foto = new OpenFileDialog();
            foto.Title = "Selecione a foto";
            foto.Filter = "All files (*.*)|*.*";
            DialogResult dr = foto.ShowDialog();
            if(dr == DialogResult.OK)
            {
                try
                {
                    txbFoto.Text = foto.FileName;
                    picFoto.ImageLocation = txbFoto.Text;
                }
                catch (Exception)
                {

                    MessageBox.Show("Erro ao carregar a foto", "Aviso",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            if (verifica())
            {
                // Envio do arquivo da foto
                string destino = Directory.GetCurrentDirectory();
                CopiarArquivo(txbFoto.Text, @destino + "\\" + Path.GetFileName(txbFoto.Text));

                // Inserção na tabela pessoas
                string dataBanco = dtpNascimento.Value.ToString("yyyy-MM-dd");
                Pessoa nova = new Pessoa(txbNome.Text, txbEmail.Text, dataBanco, 
                    cbbSexo.SelectedItem.ToString(), Path.GetFileName(txbFoto.Text), 1);

                // Inserção na tabela fones
                List<Fone> fones = new List<Fone>();
                for(int i = 0; i < dgvFones.Rows.Count; i++)
                {
                    Fone fone = new Fone(0, dgvFones.Rows[i].Cells[0].Value.ToString());
                    fones.Add(fone);
                }

                nova.Fone = fones;
                nova.insere(dgvFones.RowCount);

                dgvPessoas.DataSource = Pessoa.buscarPessoas();
                limpaTela();
            }
        }


        private bool verifica()
        {
            if(txbNome.Text == string.Empty)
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

            if (dtpNascimento.Value >= DateTime.Now)
            {
                MessageBox.Show("Selecione a data de nascimento", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                dtpNascimento.Focus();
                return false;
            }

            if (cbbSexo.SelectedIndex == -1)
            {
                MessageBox.Show("Selecione o sexo", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                cbbSexo.Focus();
                return false;
            }

            if (txbFoto.Text == string.Empty)
            {
                MessageBox.Show("Selecione a foto", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnFoto.Focus();
                return false;
            }

            if (dgvFones.Rows.Count < 1)
            {
                MessageBox.Show("Digite o fone", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskFone.Focus();
                return false;
            }
            return true;
        }



        static bool CopiarArquivo(string nomeArquivoOrigem, string nomeArquivoDestino)
        {
            if (File.Exists(nomeArquivoOrigem) == false)
            {
                MessageBox.Show("Atenção! \nNão foi possível encontrar a foto", "Cadastro de Pessoas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            if (File.Exists(nomeArquivoDestino) == true)
            {
                if (MessageBox.Show("Atenção! \nJá existe foto com esse nome, deseja substituir a foto?", "Cadastro de Pessoas", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return false;
            }
            try
            {
                Stream s1 = File.Open(@nomeArquivoOrigem, FileMode.Open, FileAccess.ReadWrite);
                Stream s2 = File.Open(@nomeArquivoDestino, FileMode.Create);

                BinaryReader f1 = new BinaryReader(s1);
                BinaryWriter f2 = new BinaryWriter(s2);

                while (true)
                {
                    byte[] buf = new byte[10240];
                    int sz = f1.Read(buf, 0, 10240);
                    if (sz <= 0)
                        break;
                    f2.Write(buf, 0, sz);
                    if (sz < 10240)
                        break;
                }
                f1.Close();
                f2.Close();
                MessageBox.Show("Foto salva!", "Cadastro de Pessoas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return true;
            }
            catch (Exception)
            {
                MessageBox.Show("Erro ao salvar a foto", "Cadastro de Pessoas", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
        }

        private void btnFone_Click(object sender, EventArgs e)
        {
            // Remove os caracteres não numéricos da máscara
            // (parênteses, espaço e traço)
            string fone = new string(mskFone.Text.Where(char.IsDigit).ToArray());

            // Verifica se o campo foi preenchido corretamente
            if(fone.Length != 11)
            {
                MessageBox.Show("Preencha o fone corretamente", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                mskFone.Focus();
            }
            else
            {
                dgvFones.DataSource = null;
                dgvFones.ColumnCount = 1;
                dgvFones.Columns[0].Name = "Fone";
                dgvFones.Rows.Add(mskFone.Text);
                mskFone.Text = string.Empty;
            }
        }

        private void frmPessoas_Load(object sender, EventArgs e)
        {
            dgvPessoas.DataSource = Pessoa.buscarPessoas();
            dgvPessoas.Columns[0].HeaderText = "Código";
            dgvPessoas.Columns[1].HeaderText = "Nome";
            dgvPessoas.Columns[2].HeaderText = "E-mail";
            dgvPessoas.Columns[3].HeaderText = "Nascimento";
            dgvPessoas.Columns[4].HeaderText = "Sexo";
            dgvPessoas.Columns[5].Visible = false;
            dgvPessoas.Columns[6].Visible = false;
            txbBusca.Enabled = false;
        }



        private void limpaTela()
        {
            txbId.Clear();
            txbNome.Clear();
            txbEmail.Clear();
            dtpNascimento.Value = DateTime.Now;
            cbbSexo.SelectedIndex = -1;
            txbFoto.Clear();
            picFoto.Image = null;
            mskFone.Clear();
            dgvFones.DataSource = null;
            dgvFones.Rows.Clear();
            txbNome.Focus();
        }

        private void dgvPessoas_Click(object sender, EventArgs e)
        {
            int ativo = int.Parse(dgvPessoas.SelectedRows[0].Cells[6].Value.ToString());
            if(ativo != 0)
            {
                btnSalvar.Enabled = false;
                btnAlterar.Enabled = true;
                btnExcluir.Enabled = true;
                btnCancelar.Enabled = true;
                btnAlterarFoto.Enabled = true;
                grpFone.Enabled = false;
                grpFoto.Enabled = true;

                dgvPessoas.DefaultCellStyle.SelectionBackColor = Color.Tomato;

                // Limpar o datagrid dos fones
                dgvFones.DataSource = null;
                dgvFones.Columns.Clear();
                dgvFones.Rows.Clear();
                dgvFones.Refresh();

                mostraPessoa();
                mostraFones();
            }
            
        }


        private void mostraPessoa()
        {
            if(dgvPessoas.SelectedRows.Count > 0)
            {
                txbId.Text = dgvPessoas.SelectedRows[0].Cells[0].Value.ToString();
                txbNome.Text = dgvPessoas.SelectedRows[0].Cells[1].Value.ToString();
                txbEmail.Text = dgvPessoas.SelectedRows[0].Cells[2].Value.ToString();
                dtpNascimento.Text = dgvPessoas.SelectedRows[0].Cells[3].Value.ToString();
                cbbSexo.Text = dgvPessoas.SelectedRows[0].Cells[4].Value.ToString();
                txbFoto.Text = dgvPessoas.SelectedRows[0].Cells[5].Value.ToString();
                picFoto.Image = null;
                picFoto.Load(dgvPessoas.SelectedRows[0].Cells[5].Value.ToString());
            }
        }




        private void mostraFones()
        {
            int id = int.Parse(txbId.Text);
            dgvFones.DataSource = Fone.buscaFones(id);
            dgvFones.Columns[0].Visible = false;
            dgvFones.Columns[1].Visible = false;
            dgvFones.Columns[2].HeaderText = "Fone";
        }

        private void dgvFones_DoubleClick(object sender, EventArgs e)
        {
            string fone = dgvFones.SelectedRows[0].Cells[2].Value.ToString();
            int idFone = Convert.ToInt32(dgvFones.SelectedRows[0].Cells[0].Value.ToString());
            int idPessoa = Convert.ToInt32(dgvFones.SelectedRows[0].Cells[1].Value.ToString());
            int qtd = dgvFones.Rows.Count;
            frmFone tela = new frmFone(fone, idFone, idPessoa, qtd);
            tela.ShowDialog();
        }

        private void btnAlterar_Click(object sender, EventArgs e)
        {
            if (verifica())
            {
                string dataBanco = dtpNascimento.Value.ToString("yyyy-MM-dd");
                Pessoa altera = new Pessoa(int.Parse(txbId.Text), txbNome.Text,
                                           txbEmail.Text, dataBanco, 
                                           cbbSexo.SelectedItem.ToString());
                altera.alteraPessoa();
                MessageBox.Show("Pessoa alterada", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnCancelar.PerformClick();
                dgvPessoas.DataSource = Pessoa.buscarPessoas();
                txbNome.Focus();
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            limpaTela();
            btnSalvar.Enabled = true;
            btnAlterar.Enabled = false;
            btnAlterarFoto.Enabled = false;
            btnCancelar.Enabled = false;
            btnExcluir.Enabled = false;
            grpFoto.Enabled = false;
            dgvPessoas.DefaultCellStyle.SelectionBackColor = Color.RoyalBlue;
        }

        private void btnAlterarFoto_Click(object sender, EventArgs e)
        {
            string destino = Directory.GetCurrentDirectory();
            CopiarArquivo(txbFoto.Text, @destino + "\\" + Path.GetFileName(txbFoto.Text));

            Pessoa mudaFoto = new Pessoa(int.Parse(txbId.Text), Path.GetFileName(txbFoto.Text));
            mudaFoto.alteraFoto();
            MessageBox.Show("Foto alterada", "Aviso", MessageBoxButtons.OK,
                MessageBoxIcon.Exclamation);
            btnCancelar.PerformClick();
            dgvPessoas.DataSource = Pessoa.buscarPessoas();
        }

        private void picFoto_DoubleClick(object sender, EventArgs e)
        {
            btnSalvar.Enabled = false;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            btnFoto.PerformClick();
            grpCadastro.Enabled = false;
        }

        private void btnExcluir_Click(object sender, EventArgs e)
        {
            DialogResult pergunta = MessageBox.Show("Deseja excluir esta pessoa?", "Aviso",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if(pergunta == DialogResult.Yes)
            {
                Pessoa excluir = new Pessoa(int.Parse(txbId.Text));
                excluir.desativaPessoa();
                MessageBox.Show("Pessoa excluída", "Aviso", 
                    MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                btnCancelar.PerformClick();
                dgvPessoas.DataSource = Pessoa.buscarPessoas();
                txbNome.Focus();
            }
        }

        private void cbbBusca_DropDownClosed(object sender, EventArgs e)
        {
            if(cbbBusca.SelectedIndex == 0 || cbbBusca.SelectedIndex == 4)
            {
                txbBusca.Clear();
                txbBusca.Enabled = false;
            }
            else
            {
                txbBusca.Enabled = true;
                txbBusca.Clear();
                txbBusca.Focus();
            }
            btnCancelar.PerformClick();
        }

        private void btnBusca_Click(object sender, EventArgs e)
        {
            if(cbbBusca.SelectedIndex == 0)
            {
                dgvPessoas.DataSource = Pessoa.buscarPessoas();
            }

            try
            {
                if (cbbBusca.SelectedIndex == 1)
                {
                    dgvPessoas.DataSource = Pessoa.buscarPessoasPorId(int.Parse(txbBusca.Text));
                }
            }
            catch (Exception)
            {

                MessageBox.Show("Digite um ID", "Aviso", 
                    MessageBoxButtons.OK, 
                    MessageBoxIcon.Exclamation);
            }

            if (cbbBusca.SelectedIndex == 2)
            {
                dgvPessoas.DataSource = Pessoa.buscarPessoasPorNome(txbBusca.Text);
            }

            if (cbbBusca.SelectedIndex == 3)
            {
                dgvPessoas.DataSource = Pessoa.buscarPessoasPorEmail(txbBusca.Text);
            }

            if (cbbBusca.SelectedIndex == 4)
            {
                dgvPessoas.DataSource = Pessoa.buscarPessoasDesativadas();
            }
        }

        private void dgvPessoas_DoubleClick(object sender, EventArgs e)
        {
            if(usuarioLogado.Nivel == 0)
            {
                DialogResult pergunta = MessageBox.Show("Deseja reativar esta pessoa?",
                "Aviso",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);
                if (pergunta == DialogResult.Yes)
                {
                    int id = int.Parse(dgvPessoas.SelectedRows[0].Cells[0].Value.ToString());
                    Pessoa ativa = new Pessoa(id);
                    ativa.ativaPessoa();
                    MessageBox.Show("Pessoa ativada", "Aviso", MessageBoxButtons.OK,
                        MessageBoxIcon.Exclamation);
                    btnCancelar.PerformClick();
                    dgvPessoas.DataSource = Pessoa.buscarPessoas();
                }
            }
        }
    }
}
