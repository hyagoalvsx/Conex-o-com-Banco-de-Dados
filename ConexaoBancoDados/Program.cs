using ConexaoBancoDados.DAO;
using ConexaoBancoDados.Models;
using ConexaoBancoDados.Utilitarios;

FuncionarioDAO fdao = new FuncionarioDAO();

List<Funcionario> lista = new List<Funcionario>();

foreach (Funcionario f in lista)
{
    Console.WriteLine(f.Nome);
}

/*Funcionario f1 = new Funcionario();
f1.Id_funcionario = 1;
f1.Nome = "Hyago";
f1.Telefone = "69 99375-1316";
f1.Email = "hyago1305@gmail.com";
f1.DataNasc = new DateOnly(2005, 11, 13);
f1.DataAdmissao = new DateOnly(2025, 10, 19);
//fdao.Insert(f); //fdao.Delete(f); //fdao.Update(f); */