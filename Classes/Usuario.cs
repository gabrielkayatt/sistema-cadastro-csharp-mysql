using Cadastro.Telas;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cadastro.Classes
{
    public class Usuario
    {
        #region "Variáveis"

        private int _id_usuario;
        private string _nome;
        private string _email;
        private string _login;
        private string _senha;
        private int _nivel;
        private int _ativo;

        #endregion

        #region "Propriedades"

        public int Id_usuario
        {
            get { return _id_usuario; }
            set { _id_usuario = value; }
        }

        public string Nome
        {
            get { return _nome; }
            set { _nome = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public string Login
        {
            get { return _login; }
            set { _login = value; }
        }

        public string Senha
        {
            get { return _senha; }
            set { _senha = value; }
        }

        public int Nivel
        {
            get { return _nivel; }
            set { _nivel = value; }
        }

        public int Ativo
        {
            get { return _ativo; }
            set { _ativo = value; }
        }

        #endregion

        #region "Construtores"

        // Construtor padrão
        public Usuario()
        {
            
        }

        // Construtor para efetuar o login
        public Usuario(int id_usuario, string nome, string email,
            string login, string senha, int nivel, int ativo)
        {
            Id_usuario = id_usuario;
            Nome = nome;
            Email = email;
            Login = login;
            Senha = senha;
            Nivel = nivel;
            Ativo = ativo;
        }

        // Construtor para inserir um usuario
        public Usuario(string nome, string email,
            string login, int nivel, int ativo)
        {
            Nome = nome;
            Email = email;
            Login = login;
            Nivel = nivel;
            Ativo = ativo;
        }

        // Construtor para alterar um usuario
        public Usuario(int id_usuario, string nome, string email,
            string login, int nivel)
        {
            Id_usuario = id_usuario;
            Nome = nome;
            Email = email;
            Login = login;
            Nivel = nivel;
        }

        // Construtor para excluir/ativar/desativar um usuario
        public Usuario(int id_usuario)
        {
            Id_usuario = id_usuario;
        }

        // Construtor para alterar a senha um usuario
        public Usuario(int id_usuario, string senha)
        {
            Id_usuario = id_usuario;
            Senha = senha;
        }

        #endregion

        #region "Métodos"

        // Método para efetuar o login
        public static void login(string login, string senha)
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = "SELECT * FROM tab_usuarios WHERE login = @login";
                cn.comando = new MySqlCommand(cn.query, cn.conexao);
                cn.comando.Parameters.AddWithValue("@login", login);
                cn.abreConexao();
                cn.dr = cn.comando.ExecuteReader();

                if (!cn.dr.Read())
                    throw new Exception("Usuário não cadastrado");

                Usuario usuarioLogado = new Usuario(
                    Convert.ToInt32(cn.dr["id_usuario"]),
                    cn.dr["nome"].ToString(),
                    cn.dr["email"].ToString(),
                    cn.dr["login"].ToString(),
                    cn.dr["senha"].ToString(),
                    Convert.ToInt32(cn.dr["nivel"]),
                    Convert.ToInt32(cn.dr["ativo"])
                    );

                if (usuarioLogado.Ativo != 1)
                    throw new Exception("Usuário bloqueado");

                // Primeiro login
                if (string.IsNullOrWhiteSpace(usuarioLogado.Senha))
                {
                    MessageBox.Show("Este é o seu primeiro acesso. " +
                        "\nCadastre uma senha para continuar", "Primeiro acesso",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);

                    frmSenha tela = new frmSenha(usuarioLogado);
                    tela.ShowDialog();

                    // Após cadastrar a senha, o usuário deverá fazer novo login
                    return;
                }

                // Login efetuado
                // Validando a senha utilizando BCrypt
                if(!BCrypt.Net.BCrypt.Verify(senha, usuarioLogado.Senha))
                {
                    throw new Exception("Senha inválida");
                }
                else
                {
                    frmPrincipal sistema = new frmPrincipal(usuarioLogado);
                    sistema.ShowDialog();
                }
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                cn.fechaConexao();
            }

        }





        // Método para mostrar todos os usuários no dataGrid
        public static dynamic buscarUsuarios()
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = "SELECT * FROM tab_usuarios";
                cn.da = new MySqlDataAdapter(cn.query, cn.conexao);
                cn.ds = new DataSet();
                cn.da.Fill(cn.ds, "Usuario");
                return cn.ds.Tables["Usuario"];
            }
            catch (Exception)
            {

                throw;
            }
        }



        // Método para inserir um usuário
        public void insere()
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = @"INSERT INTO tab_usuarios (nome, email, login,
                nivel, ativo) VALUES (@Nome, @Email, @Login, @Nivel, 1)";
                cn.comando = new MySqlCommand(cn.query, cn.conexao);
                cn.comando.Parameters.AddWithValue("@Nome", Nome);
                cn.comando.Parameters.AddWithValue("@Email", Email);
                cn.comando.Parameters.AddWithValue("@Login", Login);
                cn.comando.Parameters.AddWithValue("@Nivel", Nivel);

                cn.abreConexao();

                cn.comando.ExecuteNonQuery();

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                cn.fechaConexao();
            }
        }

        // Método para alterar um usuário
        public void altera()
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = String.Format("UPDATE tab_usuarios SET nome = '{0}', " +
                    "email = '{1}', login = '{2}', nivel = '{3}' WHERE id_usuario = {4}", 
                    Nome, Email, Login, Nivel, Id_usuario);
                cn.comando = new MySqlCommand(cn.query, cn.conexao);
                cn.abreConexao();
                cn.comando.ExecuteNonQuery();

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                cn.fechaConexao();
            }
        }



        // Método para desativar um usuário
        public void desativa()
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = String.Format("UPDATE tab_usuarios SET ativo = 0 " +
                                         " WHERE id_usuario = {0}", Id_usuario);
                cn.comando = new MySqlCommand(cn.query, cn.conexao);
                cn.abreConexao();
                cn.comando.ExecuteNonQuery();

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                cn.fechaConexao();
            }
        }


        // Método para ativar um usuário
        public void ativa()
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = String.Format("UPDATE tab_usuarios SET ativo = 1 " +
                                         " WHERE id_usuario = {0}", Id_usuario);
                cn.comando = new MySqlCommand(cn.query, cn.conexao);
                cn.abreConexao();
                cn.comando.ExecuteNonQuery();

            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                cn.fechaConexao();
            }
        }



        // Método para mostrar todos os usuários no relatório
        public static dynamic buscarUsuariosRelatorio()
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = "SELECT * FROM tab_usuarios ORDER BY nome";
                cn.da = new MySqlDataAdapter(cn.query, cn.conexao);
                cn.ds = new DataSet();
                cn.da.Fill(cn.ds, "Usuarios");
                return cn.ds.Tables["Usuarios"];
            }
            catch (Exception)
            {

                throw;
            }
        }

        #endregion
    }
}
