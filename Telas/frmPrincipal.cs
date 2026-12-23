using Cadastro.Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Printing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cadastro.Telas
{
    public partial class frmPrincipal : Form
    {
        Usuario usuarioLogado = new Usuario();

        // Variável para a impressão
        private DataTable pessoas;
        private DataTable usuarios;

        public frmPrincipal(Usuario usu)
        {
            InitializeComponent();
            usuarioLogado = usu;
        }

        private void menuSair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuCadPessoas_Click(object sender, EventArgs e)
        {
            frmPessoas pessoas = new frmPessoas(usuarioLogado);
            pessoas.ShowDialog();
        }

        private void menuSenha_Click(object sender, EventArgs e)
        {
            frmSenha tela = new frmSenha(usuarioLogado);
            tela.ShowDialog();
        }

        private void menuRelPessoas_Click(object sender, EventArgs e)
        {
            try
            {
                pessoas = Pessoa.buscarPessoasRelatorio();
                if(pessoas == null || pessoas.Rows.Count == 0)
                {
                    MessageBox.Show("Nenhuma pessoa cadastrada", "Avso", 
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                using (PrintDocument print = new PrintDocument())
                using (PrintPreviewDialog dialog = new PrintPreviewDialog())
                {
                    print.PrintPage += Print_Pessoas;
                    dialog.Document = print;
                    dialog.WindowState = FormWindowState.Maximized;
                    dialog.ShowDialog();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao gerar o relatório: " + erro.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
        }



        private void Print_Pessoas(object sender, PrintPageEventArgs e)
        {
            // Instanciar o objeto gráfico
            Graphics g = e.Graphics;

            // Local da imagem
            Image image = Image.FromFile(string.Format("{0}{1}", Application.StartupPath, "\\pessoas.png"));

            // Posicionando o logo
            g.DrawImage(image, 50, 20);

            // Fontes
            Font fontTitulo = new Font("Arial", 16, FontStyle.Bold);
            Font fontCabecalho = new Font("Arial", 10, FontStyle.Bold);
            Font fontPadrao = new Font("Arial", 10);

            // Posição inicial
            float x = 50;
            float y = 100;

            // Título
            e.Graphics.DrawString(
                "RELATÓRIO DE PESSOAS",
                fontTitulo,
                Brushes.Black,
                x, y
            );

            y += 40;

            // Linha divisória
            e.Graphics.DrawLine(
                Pens.Black,
                x, y,
                e.PageBounds.Width - 50,
                y
            );

            y += 20;

            // Cabeçalho das colunas
            e.Graphics.DrawString(
                "Nome", 
                fontCabecalho, 
                Brushes.Black, 
                x, y
            );

            e.Graphics.DrawString(
                "E-mail",
                fontCabecalho,
                Brushes.Black,
                300, y
            );

            e.Graphics.DrawString(
                "Fone",
                fontCabecalho,
                Brushes.Black,
                600, y
            );

            y += 25;

            // Linha divisória
            e.Graphics.DrawLine(
                Pens.Black,
                x, y,
                e.PageBounds.Width - 50,
                y
            );

            y += 10;

            // Mostrar o conteúdo do DataTable
            foreach (DataRow pessoa in pessoas.Rows)
            {
                e.Graphics.DrawString(
                    pessoa["nome"].ToString(),
                    fontPadrao,
                    Brushes.Black,
                    x, y
                );

                e.Graphics.DrawString(
                    pessoa["email"].ToString(),
                    new Font(fontPadrao, FontStyle.Underline),
                    Brushes.Blue,
                    300, y
                );

                e.Graphics.DrawString(
                    pessoa["fone"].ToString(),
                    fontPadrao,
                    Brushes.Black,
                    600, y
                );

                y += 25;
            }

            // Rodapé
            y += 20;

            e.Graphics.DrawLine(
                Pens.Black,
                x, y,
                e.PageBounds.Width - 50,
                y
            );

            y += 10;

            e.Graphics.DrawString(
                "Total de registros: " + pessoas.Rows.Count,
                fontCabecalho,
                Brushes.Black,
                x, y
            );
        }

        private void menuCadUsuarios_Click(object sender, EventArgs e)
        {
            frmUsuario usuario = new frmUsuario(usuarioLogado);
            usuario.ShowDialog();
        }

        private void menuRelUsuarios_Click(object sender, EventArgs e)
        {
            try
            {
                usuarios = Usuario.buscarUsuariosRelatorio();
                if (usuarios == null || usuarios.Rows.Count == 0)
                {
                    MessageBox.Show("Nenhum usuario cadastrado", "Avso",
                        MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    return;
                }

                using (PrintDocument print = new PrintDocument())
                using (PrintPreviewDialog dialog = new PrintPreviewDialog())
                {
                    print.PrintPage += Print_Usuarios;
                    dialog.Document = print;
                    dialog.WindowState = FormWindowState.Maximized;
                    dialog.ShowDialog();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao gerar o relatório: " + erro.Message,
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }





        private void Print_Usuarios(object sender, PrintPageEventArgs e)
        {
            // Instanciar o objeto gráfico
            Graphics g = e.Graphics;

            // Local da imagem
            Image image = Image.FromFile(string.Format("{0}{1}", Application.StartupPath, "\\usuarios.png"));

            // Posicionando o logo
            g.DrawImage(image, 50, 20);

            // Fontes
            Font fontTitulo = new Font("Arial", 16, FontStyle.Bold);
            Font fontCabecalho = new Font("Arial", 10, FontStyle.Bold);
            Font fontPadrao = new Font("Arial", 10);

            // Posição inicial
            float x = 50;
            float y = 100;

            // Título
            e.Graphics.DrawString(
                "RELATÓRIO DE USUÁRIOS",
                fontTitulo,
                Brushes.Black,
                x, y
            );

            y += 40;

            // Linha divisória
            e.Graphics.DrawLine(
                Pens.Black,
                x, y,
                e.PageBounds.Width - 50,
                y
            );

            y += 20;

            // Cabeçalho das colunas
            e.Graphics.DrawString(
                "Nome",
                fontCabecalho,
                Brushes.Black,
                x, y
            );

            e.Graphics.DrawString(
                "E-mail",
                fontCabecalho,
                Brushes.Black,
                300, y
            );

            e.Graphics.DrawString(
                "Login",
                fontCabecalho,
                Brushes.Black,
                600, y
            );

            y += 25;

            // Linha divisória
            e.Graphics.DrawLine(
                Pens.Black,
                x, y,
                e.PageBounds.Width - 50,
                y
            );

            y += 10;

            // Mostrar o conteúdo do DataTable
            foreach (DataRow usuario in usuarios.Rows)
            {
                e.Graphics.DrawString(
                    usuario["nome"].ToString(),
                    fontPadrao,
                    Brushes.Black,
                    x, y
                );

                e.Graphics.DrawString(
                    usuario["email"].ToString(),
                    new Font(fontPadrao, FontStyle.Underline),
                    Brushes.Blue,
                    300, y
                );

                e.Graphics.DrawString(
                    usuario["login"].ToString(),
                    fontPadrao,
                    Brushes.Black,
                    600, y
                );

                y += 25;
            }

            // Rodapé
            y += 20;

            e.Graphics.DrawLine(
                Pens.Black,
                x, y,
                e.PageBounds.Width - 50,
                y
            );

            y += 10;

            e.Graphics.DrawString(
                "Total de usuários: " + usuarios.Rows.Count,
                fontCabecalho,
                Brushes.Black,
                x, y
            );
        }

        
    }
}
