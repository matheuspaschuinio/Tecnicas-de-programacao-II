Operacao soma = Somar;
Operacao subtracao = Subtrair;
Operacao multiplicacao = Multiplicar;
Operacao divisao = Dividir;


Console.WriteLine("Soma");
Console.WriteLine(soma(3, 1.5));

Console.WriteLine("Subtração");
Console.WriteLine(subtracao(5, 3.5));

Console.WriteLine("Multiplicação");
Console.WriteLine(multiplicacao(7, 5.5));

Console.WriteLine("Divisão");
Console.WriteLine(divisao(7, 3.5));


static double Somar(double n1, double n2)
{
    return n1 + n2;
}
static double Subtrair(double n1, double n2)
{
    return n1 - n2;
}
static double Multiplicar(double n1, double n2)
{
    return n1 * n2;
}
static double Dividir(double n1, double n2)
{
    return n1 / n2; 
}


public delegate double Operacao(double num1, double num2);