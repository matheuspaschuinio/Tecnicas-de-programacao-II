using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercicio
{
    class Operador
    {
        public string? Nome { get; set; }
        public Maquina? MaquinaOperador { get; set; }

        public Operador(string nome, Maquina? maquinaOperador)
        {
            Nome = nome;
            MaquinaOperador = maquinaOperador;
        }

        public async Task OperarMaquinaAsync(Fabrica fabrica, string modelo)
        {
            Console.WriteLine("Nome: " + Nome + " está tentando operar a máquina modelo " + MaquinaOperador.Modelo);

            await Task.Delay(2000);

            var maquinaEncontrada = fabrica.BuscarMaquinaPorModelo(modelo);

            if (maquinaEncontrada == null)
            {
                Console.WriteLine("Máquina Modelo " + modelo + " não encontrada na Fábrica " + fabrica.Nome);
            }
            else
            {
                Console.WriteLine(Nome + " agora está operando a máquina modelo " + maquinaEncontrada.Modelo);
                await Task.Delay(3000);
            }
        }
    }
}
