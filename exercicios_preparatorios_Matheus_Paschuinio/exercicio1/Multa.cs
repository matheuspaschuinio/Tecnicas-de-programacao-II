using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exercicio1
{
    public class Multa
    {
        public Multa()
        {
            
        }
        public Multa(string placa, string tipoInfracao, double valor, DateOnly data)
        {
            Placa = placa;
            TipoInfracao = tipoInfracao;
            Valor = valor;
            Data = data;
        }

        public string Placa { get; set; }
        public string TipoInfracao { get; set; }
        public double Valor { get; set; }
        public DateOnly Data { get; set; }
    }
}
