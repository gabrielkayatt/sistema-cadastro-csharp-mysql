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
    class Conexao
    {
        #region "Variáveis"

        private static string _servidor = @"localhost";
        private static string _baseDeDados = "cadastro";
        private static string _usuario = "seu_usuario";
        private static string _senha = "sua_senha";

        // Linha de conexão para o MySQL
        private static string _strConexao = "Server = " + _servidor + "; Database = " + _baseDeDados + "; UID = " + _usuario + "; Pwd = " + _senha;

        // Variáveis para o sistema
        public string query;
        public MySqlConnection conexao = new MySqlConnection(_strConexao);
        public MySqlCommand comando;
        public MySqlDataReader dr;
        public MySqlDataAdapter da;
        public DataSet ds;

        #endregion

        #region "Métodos"

        public void abreConexao()
        {
            if (conexao.State == ConnectionState.Open)
            {
                conexao.Close();
            }
            conexao.Open();
        }


        public void fechaConexao()
        {
            if (conexao.State == ConnectionState.Open)
            {
                conexao.Close();
            }
        }

        #endregion
    }
}
