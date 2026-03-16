int[] numeros = new int[10] {1, 2, 3, 4, 5, 6, 7, 8, 9, 10};
int[] valores;
valores = new int[2] { 20, 10 };
string[] nomes = new string[5] { "Maria", "Paulo", "Pedro", "Matheus", "João" };
// classe array
Array.Reverse(numeros);
Array.Sort(nomes);
int indice = Array.BinarySearch(nomes, "Matheus");
Console.WriteLine($"Encontrou Matheus no índice {indice}");
// mostrar com foreach
foreach (var dado in nomes)
{
    Console.WriteLine(dado);    
}
for  (int x = 0; x < 2;  x++)
{
    Console.WriteLine(valores[x]);
}
// Matriz de mais do que uma dimensão
int[,] Mat1;
Mat1 = new int[2, 3];
Mat1[0, 1] = 1;
int[,] mat2 = new int[3,2] { { 1, 2 }, { 3, 4 }, { 5, 6 } };
for(int x = 0; x < mat2.GetLength(0); x++)
{
    for(int y = 0; y < mat2.GetLength(1); y++)
    {
        Console.WriteLine(mat2[x, y]);
    }
}

foreach(var dado in mat2)
{
    Console.WriteLine(dado);
}