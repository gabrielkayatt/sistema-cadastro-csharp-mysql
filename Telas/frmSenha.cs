using Cadastro.Classes;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cadastro.Telas
{
    public partial class frmSenha : Form
    {
        Usuario usuarioLogado = new Usuario();
        public frmSenha(Usuario usu)
        {
            InitializeComponent();
            usuarioLogado = usu;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            Conexao cn = new Conexao();
            string hash = BCrypt.Net.BCrypt.HashPassword(txbSenha.Text);

            cn.query = @"UPDATE tab_usuarios SET senha = @senha WHERE id_usuario = @id";
            cn.comando = new MySqlCommand(cn.query, cn.conexao);
            cn.comando.Parameters.AddWithValue("@senha", hash);
            cn.comando.Parameters.AddWithValue("@id", usuarioLogado.Id_usuario);
            cn.abreConexao();
            cn.comando.ExecuteNonQuery();
            cn.fechaConexao();
            MessageBox.Show("Senha cadastrada", "Aviso", MessageBoxButtons.OK, 
                MessageBoxIcon.Information);
            this.Close();
        }
    }
}
