using System.Collections.Generic;
using ConexaoBancoDados.Models;
namespace ConexaoBancoDados.Interfaces
{
    internal interface IPlano:IDao<Plano>
    {
        Plano GetId(int id);
    }
}
