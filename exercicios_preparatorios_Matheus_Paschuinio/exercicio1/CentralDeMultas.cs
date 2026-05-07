using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace exercicio1
{
    public delegate void MultaHandler(Multa m);

    public class CentralDeMultas
    {
        public event MultaHandler? MultaRegistrada;
        
        public void registrar(Multa m)
        {
            Console.WriteLine("Registrando Multa");
            if(MultaRegistrada != null)
            {
                MultaRegistrada(m);
            }
        }

        public void listaMultas()
        {

        }

        public void salvar(Multa m)
        {
            var caminho = "pessoas.json";



            if (!File.Exists(caminho))
            {
                List<Multa> listaMulta = new List<Multa>();
                listaMulta.Add(m);

                string jsonString = JsonSerializer.Serialize(listaMulta, new JsonSerializerOptions { WriteIndented = true });

                File.WriteAllText(caminho, jsonString);
                Console.WriteLine("Arquivo json gravado");
            }

            if (File.Exists(caminho))
            {
                string conteudo = File.ReadAllText(caminho);
                List<Multa> listaConteudo = JsonSerializer.Deserialize<List<Multa>>(conteudo);
                listaConteudo.Add(m);

                string jsonString = JsonSerializer.Serialize(listaConteudo, new JsonSerializerOptions { WriteIndented = true });

                File.WriteAllText(caminho, jsonString);
                Console.WriteLine("Arquivo json gravado");
            }
        }
    }
}
