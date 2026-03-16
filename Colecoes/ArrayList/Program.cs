using System.Collections;

ArrayList lista = new ArrayList(5);
ArrayList lista2 = new (2);
//adiciona um elemento na ordem
lista.Add("Maria");
lista.Add(18);
lista.Add(1.65);
lista.Add(true);
lista.Add(null);
//adiciona um elemento no índice especificado
lista.Insert(3, 65);

int[] array1 = {1, 2, 3};
//adiciona uma coleção no final do arraylist
lista.AddRange(array1);
//adiciona uma coleção a partir do índice especificado
lista.InsertRange(0, array1);

//remove - remove um elemento da arraylist específico
lista.Remove("Maria");

//removeAt - remove de um índice especificado
lista.RemoveAt(1);

//removeRange - iniciar o remove de um índice e a partir dele a quantidade especificada
lista.RemoveRange(2, 4);

foreach (var dado in lista)
{
    Console.WriteLine(dado);
}

var lista3 = new ArrayList() { "Maria", "Paulo", "Ana", "a"};
lista3.Sort();
var res1 = lista3.Contains("a");

foreach (var dado in lista3)
{
    Console.WriteLine(dado);
}
if(res1)
{
    Console.WriteLine("Contém");
}
else
{
    Console.WriteLine("Não contém");
}

lista3.Clear();

foreach (var dado in lista3)
{
    Console.WriteLine(dado);
}