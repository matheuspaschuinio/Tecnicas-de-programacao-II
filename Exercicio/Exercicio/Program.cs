using Exercicio;

Fabrica fabrica1 = new Fabrica("Fabrica1", "Torno mecanico", "5001", new DateTime(2019, 5, 10), "08:00 - 12:00", "Revisada");

fabrica1.AdicionarMaquina("Fresa cnc", "cnc-x", new DateTime(2022, 8, 15), "24h", "Operação normal");

fabrica1.AdicionarMaquina("Equipamento 6", "modelo 1", new DateTime(2025, 8, 15), "12h", "Operação normal");

fabrica1.ListarMaquinas();
Console.WriteLine();

Maquina maquina1 = new Maquina("Equipamento 7", "Modelo5", new DateTime(2022, 12, 23), "5000", "Máquina Nova");

Operador operador = new Operador("Matheus", maquina1);

await operador.OperarMaquinaAsync(fabrica1, "5001");
Console.WriteLine();

await operador.OperarMaquinaAsync(fabrica1, "TM-400");
Console.WriteLine();

await operador.OperarMaquinaAsync(fabrica1, "modelo 1");

Console.WriteLine("Fim");




