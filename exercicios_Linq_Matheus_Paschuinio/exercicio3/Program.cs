List<Pessoa> pessoas = new List<Pessoa>
{
    new Pessoa { Nome = "João", Idade = 17 },
    new Pessoa { Nome = "Maria", Idade = 22 },
    new Pessoa { Nome = "Carlos", Idade = 30 }
};

var maior18Anos = pessoas.Where(p => p.Idade >= 18);

Console.WriteLine("Pessoas com mais de 18 anos:");
foreach (var item in maior18Anos)
{
    Console.WriteLine($"Nome: {item.Nome} - Idade: {item.Idade}");
}

Console.WriteLine("-------------------------");

var nomesOrdenados = pessoas.OrderBy(p => p.Nome);

Console.WriteLine("Nomes Ordenados:");

foreach (var item in nomesOrdenados)
{
    Console.WriteLine($"Nome: {item.Nome} - Idade: {item.Idade}");
}



class Pessoa
{
    public string Nome { get; set; }
    public int Idade { get; set; }
}

