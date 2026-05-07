int[] numeros = { 1, 2, 3, 4, 5, 6 };
var pares = from n in numeros where n % 2 == 0 select n;
foreach(var num in pares)
{
    Console.WriteLine(num);
}

Console.WriteLine("Exemplo usando Lambda\n");
// outra sintaxe usando lambda
var pares2 = numeros.Where(n=>n%2 == 0);
foreach (var num in pares2)
{
    Console.WriteLine(num);
}