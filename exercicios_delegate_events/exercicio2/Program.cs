ArCondicionado arCondicionado = new ArCondicionado(15.5, 26, 13);

arCondicionado.AlarmeTemperatura += Monitor.Alerta;

Console.WriteLine($"Temperatura atual: {arCondicionado.Temperatura}");
Console.WriteLine($"Limite Superior: {arCondicionado.LimiteSuperior}");
Console.WriteLine($"Limite Inferior: {arCondicionado.LimiteInferior}");
Console.WriteLine("Ajustando temperatura para 27.8");

arCondicionado.AjustarTemperatura(27.8);

Console.ReadKey();



class ArCondicionado
{
    public double Temperatura { get; set; }

    public double LimiteSuperior { get; set; }
    public double LimiteInferior { get; set; }

    public ArCondicionado(double temperatura, double limiteSuperior, double limiteInferior)
    {
        Temperatura = temperatura;
        LimiteSuperior = limiteSuperior;
        LimiteInferior = limiteInferior;
    }

    public event AlarmeTemperatura? AlarmeTemperatura;

    public void AjustarTemperatura(double novaTemperatura)
    {
        Temperatura = novaTemperatura;

        if(Temperatura > LimiteSuperior || Temperatura < LimiteInferior)
        {
            if(AlarmeTemperatura != null)
            {
                AlarmeTemperatura();
            }
        }
    }
}

delegate void AlarmeTemperatura();

class Monitor
{
    public static void Alerta()
    {
        Console.WriteLine("Atenção! A temperatura não está nos limites permitidos.");
    }
}