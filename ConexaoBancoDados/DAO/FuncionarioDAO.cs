using ConexaoBancoDados.Interfaces;
using ConexaoBancoDados.Models;
using ConexaoBancoDados.Utilitarios;
using MySql.Data.MySqlClient;


namespace ConexaoBancoDados.DAO
{
    internal class FuncionarioDAO:IDao<Funcionario>
    {

        public void Create (Funcionario funcionario)
        {
            try
            {
                string sql = @"INSERT INTO funcionario (Nome, Telefone, dataNasc, DataAdmissao, Email) Values (@Nome, @Telefone, @dataNasc, @DataAdmissao, @Email) ";
                using (var conectar = Conexao.Conectar())
                using (var cmd = new MySqlCommand(sql, conectar)) 
                {
                    cmd.Parameters.AddWithValue("@Nome", funcionario.Nome);
                    cmd.Parameters.AddWithValue("@Telefone", funcionario.Telefone);
                    cmd.Parameters.Add("@dataNasc",MySqlDbType.Date).Value = funcionario.DataNasc.ToDateTime(TimeOnly.MinValue);
                    cmd.Parameters.Add("@DataAdmissao", MySqlDbType.Date).Value = funcionario.DataAdmissao.ToDateTime(TimeOnly.MinValue);
                    cmd.Parameters.AddWithValue("@Email", funcionario.Email);
                    cmd.ExecuteNonQuery();
                }
                
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void Update(Funcionario funcionario)
        {
            try
            {
                string sql = @"UPDATE funcionario SET Nome = @Nome, Telefone = @Telefone , dataNasc = @dataNasc , DataAdmissao = @DataAdmissao, Email = @Email WHERE id_funcionario = @id_funcionario;";
                using (var conectar = Conexao.Conectar())
                using (var cmd = new MySqlCommand(sql, conectar))
                {
                    cmd.Parameters.AddWithValue("@Nome", funcionario.Nome);
                    cmd.Parameters.AddWithValue("@Telefone", funcionario.Telefone);
                    cmd.Parameters.Add("@dataNasc", MySqlDbType.Date).Value = funcionario.DataNasc.ToDateTime(TimeOnly.MinValue);
                    cmd.Parameters.Add("@DataAdmissao", MySqlDbType.Date).Value = funcionario.DataAdmissao.ToDateTime(TimeOnly.MinValue);
                    cmd.Parameters.AddWithValue("@Email", funcionario.Email);
                    cmd.Parameters.AddWithValue("@id_funcionario", funcionario.Id_funcionario);
                    var linhas = cmd.ExecuteNonQuery();

                    if (linhas == 0)
                        throw new Exception("Nenhum registro foi atualziado (verifique o id_funcionario). ");
                }

            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }
        public void Delete(int id_funcionario)
        {
            try
            {
                string sql = "DELETE FROM funcionario WHERE id_funcionario = @id_funcionario";
                using (var conectar = Conexao.Conectar())
                using (var cmd = new MySqlCommand(sql, conectar))
                {
                    cmd.Parameters.AddWithValue("@id_funcionario", id_funcionario);
                    var linhasAfetadas = cmd.ExecuteNonQuery();
                    if (linhasAfetadas == 0)
                        throw new Exception("Nenhum registro foi encontrado com esse ID");
                }
            }
            catch (Exception ex)
            { 
                throw new Exception (ex.Message);
            }
        }
        public List<Funcionario> GetAll()
        {
            List<Funcionario> listaFuncionario = new List<Funcionario>();
            try
            {
                var sql = "SELECT * FROM funcionario ORDER BY nome";
                using (var conectar = Conexao.Conectar())
                using (var cmd = new MySqlCommand(sql, conectar))
                {
                    var dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        Funcionario f = new Funcionario();
                        f.Id_funcionario = dr.GetInt32("id_funcionario");
                        f.Nome = dr.GetString("nome");
                        f.Email = dr.GetString("email");
                        f.Telefone = dr.GetString("telefone");
                        f.DataNasc = DateOnly.FromDateTime(dr.GetDateTime("DataNasc"));
                        f.DataAdmissao = DateOnly.FromDateTime(dr.GetDateTime("dataAdmissao"));
                        listaFuncionario.Add(f);
                    }
                }
                return listaFuncionario;
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);   
            }

        }
    }
}
