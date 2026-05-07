Botao botao = new Botao();

ContadorCliques contadorCliques = new ContadorCliques();

botao.Clique += contadorCliques.ContarCliques;

botao.SimularClique();

botao.SimularClique();

botao.SimularClique();

botao.SimularClique();


delegate void Clique();

class Botao
{
    public event Clique? Clique;

    public void SimularClique()
    {
        Console.WriteLine("Clicando");
        if(Clique != null)
        {
            Clique();
        }
    }
}

class ContadorCliques
{
    int contador = 0;

    public void ContarCliques()
    {
        contador += 1;
        Console.WriteLine($"Total de cliques: {contador}");
    }
}