using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Cadastro.Classes
{
    public class Pessoa
    {
        #region "Variáveis"

        private int _id_pessoa;
        private string _nome;
        private string _email;
        private string _dtnasc;
        private string _sexo;
        private string _foto;
        private int _ativo;

        #endregion

        #region "Propriedades"

        public int Id_pessoa
        {
            get { return _id_pessoa; }
            set { _id_pessoa = value; }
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

        public string Dtnasc
        {
            get { return _dtnasc; }
            set { _dtnasc = value; }
        }

        public string Sexo
        {
            get { return _sexo; }
            set { _sexo = value; }
        }

        public string Foto
        {
            get { return _foto; }
            set { _foto = value; }
        }

        public int Ativo
        {
            get { return _ativo; }
            set { _ativo = value; }
        }

        public List<Fone> Fone { get; set; }

        #endregion

        #region "Construtores"

        // Construtor padrão
        public Pessoa()
        {

        }

        // Construtor para inserir uma pessoa
        public Pessoa(string nome, string email, string dtnasc,
            string sexo, string foto, int ativo)
        {
            Nome = nome;
            Email = email;
            Dtnasc = dtnasc;
            Sexo = sexo;
            Foto = foto;
            Ativo = ativo;
        }

        // Construtor para alterar uma pessoa
        public Pessoa(int id_pessoa, string nome, string email, 
            string dtnasc, string sexo)
        {
            Id_pessoa = id_pessoa;
            Nome = nome;
            Email = email;
            Dtnasc = dtnasc;
            Sexo = sexo;
        }

        // Construtor para ativar/desativar/excluir/buscar uma pessoa
        public Pessoa(int id_pessoa)
        {
            Id_pessoa = id_pessoa;
        }

        // Construtor para alterar a foto de uma pessoa
        public Pessoa(int id_pessoa, string foto)
        {
            Id_pessoa = id_pessoa;
            Foto = foto;
        }

        #endregion

        #region "Métodos"

        // Método para inserir uma pessoa
        public void insere(int cont)
        {
            long id;
            Conexao cn = new Conexao();
            try
            {
                cn.query = @"INSERT INTO tab_pessoas (nome, email, dtnasc,
                sexo, foto, ativo) VALUES (@Nome, @Email, @Dtnasc, @Sexo,
                @Foto, @Ativo); SELECT LAST_INSERT_ID()";
                cn.comando = new MySqlCommand(cn.query, cn.conexao);
                cn.comando.Parameters.AddWithValue("@Nome", Nome);
                cn.comando.Parameters.AddWithValue("@Email", Email);
                cn.comando.Parameters.AddWithValue("@Dtnasc", Dtnasc);
                cn.comando.Parameters.AddWithValue("@Sexo", Sexo);
                cn.comando.Parameters.AddWithValue("@Foto", Foto);
                cn.comando.Parameters.AddWithValue("@Ativo", Ativo);

                cn.abreConexao();

                id = Convert.ToInt32(cn.comando.ExecuteScalar());

                foreach(var fone in Fone)
                {
                    fone.insereFone(id);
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


        // Método para mostrar todas as pessoas no dataGrid
        public static dynamic buscarPessoas()
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = "SELECT * FROM tab_pessoas WHERE ativo = 1";
                cn.da = new MySqlDataAdapter(cn.query, cn.conexao);
                cn.ds = new DataSet();
                cn.da.Fill(cn.ds, "Pessoas");
                return cn.ds.Tables["Pessoas"];
            }
            catch (Exception)
            {

                throw;
            }
        }



        // Método para mostrar todas as pessoas no relatório
        public static dynamic buscarPessoasRelatorio()
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = "SELECT * FROM tab_pessoas INNER JOIN tab_fones " +
                           "ON tab_pessoas.id_pessoa = tab_fones.id_pessoa " +
                           "WHERE tab_pessoas.ativo = 1 ORDER BY tab_pessoas.nome";
                cn.da = new MySqlDataAdapter(cn.query, cn.conexao);
                cn.ds = new DataSet();
                cn.da.Fill(cn.ds, "Pessoas");
                return cn.ds.Tables["Pessoas"];
            }
            catch (Exception)
            {

                throw;
            }
        }



        // Método para mostrar todas as pessoas desativadas
        public static dynamic buscarPessoasDesativadas()
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = "SELECT * FROM tab_pessoas WHERE ativo = 0";
                cn.da = new MySqlDataAdapter(cn.query, cn.conexao);
                cn.ds = new DataSet();
                cn.da.Fill(cn.ds, "Pessoas");
                return cn.ds.Tables["Pessoas"];
            }
            catch (Exception)
            {

                throw;
            }
        }





        // Método para mostrar pessoa por ID
        public static dynamic buscarPessoasPorId(int id)
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = "SELECT * FROM tab_pessoas WHERE ativo = 1 AND id_pessoa = " + id;
                cn.da = new MySqlDataAdapter(cn.query, cn.conexao);
                cn.ds = new DataSet();
                cn.da.Fill(cn.ds, "Pessoas");
                return cn.ds.Tables["Pessoas"];
            }
            catch (Exception)
            {

                throw;
            }
        }


        // Método para mostrar pessoa por Nome
        public static dynamic buscarPessoasPorNome(string nome)
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = "SELECT * FROM tab_pessoas WHERE ativo = 1 AND nome LIKE '%" + nome + "%'";
                cn.da = new MySqlDataAdapter(cn.query, cn.conexao);
                cn.ds = new DataSet();
                cn.da.Fill(cn.ds, "Pessoas");
                return cn.ds.Tables["Pessoas"];
            }
            catch (Exception)
            {

                throw;
            }
        }




        // Método para mostrar pessoa por Email
        public static dynamic buscarPessoasPorEmail(string email)
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = "SELECT * FROM tab_pessoas WHERE ativo = 1 AND email LIKE '%" + email + "%'";
                cn.da = new MySqlDataAdapter(cn.query, cn.conexao);
                cn.ds = new DataSet();
                cn.da.Fill(cn.ds, "Pessoas");
                return cn.ds.Tables["Pessoas"];
            }
            catch (Exception)
            {

                throw;
            }
        }


        // Método para alterar uma pessoa
        public void alteraPessoa()
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = String.Format("UPDATE tab_pessoas SET nome = '{0}', email = '{1}', dtnasc = '{2}', sexo = '{3}' WHERE id_pessoa = {4}", Nome, Email, Dtnasc, Sexo, Id_pessoa);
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


        // Método para alterar a foto de uma pessoa
        public void alteraFoto()
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = String.Format("UPDATE tab_pessoas SET foto = '{0}' WHERE id_pessoa = {1}", Foto, Id_pessoa);
                cn.comando = new MySqlCommand( cn.query, cn.conexao);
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



        // Método para desativar uma pessoa
        public void desativaPessoa()
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = String.Format("UPDATE tab_pessoas SET ativo = 0 WHERE id_pessoa = {0}", Id_pessoa);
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




        // Método para ativar uma pessoa
        public void ativaPessoa()
        {
            Conexao cn = new Conexao();
            try
            {
                cn.query = String.Format("UPDATE tab_pessoas SET ativo = 1 WHERE id_pessoa = {0}", Id_pessoa);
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

        #endregion
    }
}
