using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio
{
    class Maquina : Equipamento
    {
        public string Modelo { get; set; }
        public string HoraOperacao { get; set; }
        public Guid numeroSerie = Guid.NewGuid();
        public Guid NumeroSerie
        {
            get {  return numeroSerie; }
        }
        private string _observacao;
        public string Observacao
        {
            set { _observacao = value; }
        }

        public Maquina(string nome, string modelo, DateTime dataFabricacao, string horaOperacao, string observacao) : base(nome, dataFabricacao)
        {
            Modelo = modelo;
            HoraOperacao = horaOperacao;
            Observacao = observacao;

        }
    }
}
