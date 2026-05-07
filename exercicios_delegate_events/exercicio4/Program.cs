Estoque p1 = new Estoque("Fatias de bolo", 15);

p1.OnEstoqueBaixo += EnviarAlerta.Alerta;

Console.WriteLine($"Produto: {p1.Produto} - Estoque: {p1.Quantidade}");

Console.WriteLine("Vendendo 11 fatias!");

p1.Vender(11);
Console.ReadKey();

class EstoqueBaixo: EventArgs
{
    public string? Produto { get; set; }
    public int? Quantidade { get; set; }
}

class Estoque
{
    public string? Produto { get; set; }
    public int? Quantidade { get; set; }

    public Estoque(string nome, int quantidade)
    {
        Produto = nome;
        Quantidade = quantidade;
    }

    public event EventHandler<EstoqueBaixo>? OnEstoqueBaixo;

    public void Vender(int quantidadeVendida)
    {
        Quantidade -= quantidadeVendida;

        if(Quantidade < 5)
        {
            if(OnEstoqueBaixo != null)
            {
                OnEstoqueBaixo(this, new EstoqueBaixo
                {
                    Produto = Produto,
                    Quantidade = Quantidade
                });
            }
        }
    }
}

class EnviarAlerta
{
    public static void Alerta(Object? sender, EstoqueBaixo e)
    {
        Console.WriteLine($"Aviso! Produto: {e.Produto} está com menos de 5 quantidades no estoque.");
        Console.WriteLine($"Estoque atual: {e.Quantidade}");
    }
}