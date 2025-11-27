using System.Collections.Generic; //importação generica

namespace ConexaoBancoDados.Interfaces
{
    internal interface IDao<T>
    {
        void Create(T t);
        void Update(T t);
        void Delete(int id);
        List<T> GetAll();
    }
}
