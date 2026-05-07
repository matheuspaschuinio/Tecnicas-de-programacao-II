List<int> numeros = new List<int> { 5, 12, 8, 20, 3, 15, 7 };

int maiorNumero = numeros.Max();

Console.WriteLine($"O maior número da lista é: {maiorNumero}");

int somaValoresMaiorQue10 = numeros.Where(n => n > 10).Sum();

Console.WriteLine($"A soma dos valores maiores que 10: {somaValoresMaiorQue10}");