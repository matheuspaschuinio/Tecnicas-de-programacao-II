using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio
{
    class Fabrica
    {
        public string Nome { get; set; }
        public ICollection<Maquina> Maquinas { get; set; } = new List<Maquina>();

        public Fabrica(string nomeFabrica, string nome, string modelo, DateTime dataFabricacao, string horaOperacao, string observacao)
        {
            Nome = nomeFabrica;
            Maquinas.Add(new Maquina(nome, modelo, dataFabricacao, horaOperacao, observacao));
            // Maquinas = new List<Maquina>();
        }

        public void AdicionarMaquina(string nome, string modelo, DateTime dataFabricacao, string horaOperacao, string observacao)
        {
            Maquinas.Add(new Maquina(nome, modelo, dataFabricacao, horaOperacao, observacao));
        }

        public void ListarMaquinas()
        {
            Console.WriteLine("\nMáquinas da Fábrica " + Nome);

            foreach (var maquina in Maquinas)
            {
                Console.WriteLine($"Modelo : {maquina.Modelo}\nHoras Operação: {maquina.HoraOperacao}\nNúmero de Série: {maquina.NumeroSerie}\nNome do Equipamento: {maquina.Nome}\nData da Fabricação: {maquina.DataFabricacao}");
                Console.WriteLine("----------------");
            }
        }

        public Maquina BuscarMaquinaPorModelo(string modelo)
        {
            /*foreach (var maquina in Maquinas)
            {
                if (maquina.Modelo == modelo)
                {
                    return maquina;
                }
            }
            return null;*/

            var lista = Maquinas.ToList();
            var maquina = lista.Find(m=>m.Modelo == modelo);
            return maquina;
        }
    }
}
