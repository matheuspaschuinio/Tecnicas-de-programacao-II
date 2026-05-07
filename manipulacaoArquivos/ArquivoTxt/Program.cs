var caminho = @"C:\programacao\tecnicas_programacao_ii\manipulacaoArquivos\arquivo1.txt";
if (!File.Exists(caminho))
{
    File.WriteAllText(caminho, "Autor Desconhecido");
}

var novoTexto = "\r\nQuem canta seus males espanta" + Environment.NewLine + "Água mole em pedra dura tanto bate até que fura\r\nCasa de ferreiro espeto é de pau";
File.AppendAllText(caminho, novoTexto);
string conteudo = File.ReadAllText(caminho);
Console.WriteLine(conteudo);