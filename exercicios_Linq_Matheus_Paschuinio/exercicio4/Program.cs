Cliente cliente1 = new Cliente { Nome = "Ana Souza", CPF = "111.111.111-11" };
Cliente cliente2 = new Cliente { Nome = "Carlos Silva", CPF = "222.222.222-22" };

Produto produto1 = new Produto { Nome = "Notebook", Preco = 4500.00 };
Produto produto2 = new Produto { Nome = "Mouse Sem Fio", Preco = 120.00 };
Produto produto3 = new Produto { Nome = "Monitor 24\"", Preco = 850.00 };
Produto produto4 = new Produto { Nome = "Teclado Mecânico", Preco = 300.00 };

List<Pedido> pedidos = new List<Pedido>
{
    new Pedido
    {
        Quantidade = 2,
        DataPedido = "15/04/2026",
        Cliente = cliente1,
        Produtos = new List<Produto> { produto1, produto2 }
    },
    new Pedido
    {
        Quantidade = 1,
        DataPedido = "18/04/2026",
        Cliente = cliente1,
        Produtos = new List<Produto> { produto3 }
    },
    new Pedido
    {
        Quantidade = 3,
        DataPedido = "20/04/2026",
        Cliente = cliente2,
        Produtos = new List<Produto> { produto2, produto4 }
    }
};


var pedidosAgrupados = pedidos.GroupBy(p => p.Cliente);

Console.WriteLine("Pedidos agrupados por Cliente:");
foreach (var p in pedidosAgrupados)
{
    Console.WriteLine($"Cliente: {p.Key.Nome}");

    foreach (var item in p)
    {
        Console.WriteLine($"Data do Pedido: {item.DataPedido} - Quantidade: {item.Quantidade}");

        foreach (var produto in item.Produtos)
        {
            Console.WriteLine($"Produto: {produto.Nome} - Preço: R$ {produto.Preco}");
        }
    }
    Console.WriteLine("----------------------------------");
}

Console.WriteLine();
Console.WriteLine();


var pedidos500 = pedidos.Where(p => (p.Produtos.Sum(p => p.Preco) * p.Quantidade) > 500).Select(p => p.Cliente.Nome).Distinct();

Console.WriteLine("Clientes com pedidos acima de R$ 500,00");
foreach (var item in pedidos500)
{
    Console.WriteLine($"Cliente: {item}");
}

Console.WriteLine();
Console.WriteLine();

var valorPorCliente = pedidos.GroupBy(p => p.Cliente).Select(p => new
{
    NomeCLiente = p.Key.Nome,
    ValorTotal = p.Sum(pedido => pedido.Produtos.Sum(produto => produto.Preco) * pedido.Quantidade)
});

Console.WriteLine("Valor total de pedidos por cliente:");
foreach (var valor in valorPorCliente)
{
    Console.WriteLine($"Cliente: {valor.NomeCLiente} - Total: R$ {valor.ValorTotal}");
}



class Produto
{
    public string? Nome { get; set; }
    public double Preco { get; set; }
}

class Cliente
{
    public string? Nome { get; set; }
    public string? CPF { get; set; }
}

class Pedido
{
    public int Quantidade { get; set; }
    public string? DataPedido { get; set; }
    public List<Produto> Produtos { get; set; }
    public Cliente Cliente { get; set; }
}