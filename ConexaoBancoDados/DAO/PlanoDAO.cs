
using ConexaoBancoDados.Interfaces;
using ConexaoBancoDados.Models;
using ConexaoBancoDados.Utilitarios;
using MySql.Data.MySqlClient;

namespace ConexaoBancoDados.DAO
{
    internal class PlanoDAO : IPlano
    {

        public void Create(Plano plano)
        {
            try
            {
                string sql = @"INSERT INTO plano (Descricao, ValorSugerido, Atv ) Values (@Descricao, @ValorSugerido, @Atv)";
                using (var conectar = Conexao.Conectar())
                using (var cmd = new MySqlCommand(sql, conectar))
                {
                    cmd.Parameters.AddWithValue("@Descricao", plano.Descricao);
                    cmd.Parameters.AddWithValue("@ValorSugerido", plano.ValorSugerido);
                    cmd.Parameters.AddWithValue("@Atv", plano.Atv);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }


        public void Update(Plano plano)
        {
            try
            {
                string sql = @"UPDATE  plano SET Descricao = @Descricao, ValorSugerido = @ValorSugerido, Atv = @Atv WHERE id_plano = @id_plano)";
                using (var conectar = Conexao.Conectar())
                using (var cmd = new MySqlCommand(sql, conectar))
                {
                    cmd.Parameters.AddWithValue("@Descricao", plano.Descricao);
                    cmd.Parameters.AddWithValue("@ValorSugerido", plano.ValorSugerido);
                    cmd.Parameters.AddWithValue("@Atv", plano.Atv);
                    cmd.Parameters.AddWithValue("@id_funcionario", plano.Id_plano);
                    var linhas = cmd.ExecuteNonQuery();

                    if (linhas == 0)
                        throw new Exception("Nenhum registro foi atualizado (verifique o id_plano)");
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
        }

        public void Delete(int id_plano)
        {
            try
            {
                string sql = "DELETE FROM plano WHERE id_plano = @id_plano";
                using (var conectar = Conexao.Conectar())
                using (var cmd = new MySqlCommand(sql, conectar))
                {
                    cmd.Parameters.AddWithValue("@id_plano", id_plano);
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
    
        public Plano GetId(int id)
        {
            throw new NotImplementedException();
        }

        public List<Plano> GetAll()
        {
            List<Plano> listaPlano = new List<Plano>();
            try
            {
                var sql = "SELECT * FROM plano ORDER BY Descricao";
                using (var conectar = Conexao.Conectar())
                using (var cmd = new MySqlCommand(sql, conectar))
                {
                    var dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        Plano p = new Plano();
                        p.Id_plano = dr.GetInt32("id_plano");
                        p.Descricao = dr.GetString("Descricao");
                        p.Atv = dr.GetBoolean("Atv");
                        listaPlano.Add(p);
                    }
                }
                return listaPlano;
            }
            catch (Exception ex) 
            {
                throw new Exception(ex.Message);
            }
        }

        
    }
}
