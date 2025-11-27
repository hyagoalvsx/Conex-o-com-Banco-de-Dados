using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConexaoBancoDados.Models
{
    internal class Plano
    {
        public int Id_plano { get; set; }
        public string Descricao { get; set; }
        private double _valorSugerido;
        public double ValorSugerido
        {
            get { return _valorSugerido; }
            set
            {
                if (value > 0)
                {
                    _valorSugerido = value;
                }
                else
                {
                    throw new Exception("Valor Invalido");
                }
            }
        }
        public bool Atv { get; set; }
    }
}
