List<int> numeros = new List<int>() { 1, 2,3,4,5,6};
int soma = numeros.SomarImpares();

Console.WriteLine($"Soma dos ímpares: {soma}");


public static class ListaExtensao
{
    public static int SomarImpares(this List<int> numeros)
    {
        if (numeros == null || numeros.Count == 0) return 0;

        int soma = numeros.Where(n=> n%2 != 0).Sum();

        return soma;
    }
}