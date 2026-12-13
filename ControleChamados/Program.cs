GerenciadorChamados gerenciador = new GerenciadorChamados();
Chamado chamado1 = new Chamado("Colegio ABC", "Ricoh SP 4510SF", "Atolamento de papel");
chamado1.Fechar();

Console.WriteLine($"Chamado nº {chamado1.NumeroChamado}");
Console.WriteLine(chamado1.Cliente);
Console.WriteLine(chamado1.Equipamento);
Console.WriteLine(chamado1.Problema);
Console.WriteLine(chamado1.DataAbertura);
Console.WriteLine(chamado1.PrazoSLA);
Console.WriteLine($"Status do chamado {chamado1.Status}");
Console.WriteLine($"Data de fechamento: {chamado1.DataFechamento}");
gerenciador.Cadastrar(chamado1);
// Cria linhas em branco.
Console.WriteLine();
Console.WriteLine();


Chamado chamado2= new Chamado("Fabrica de chocolate", "Kyocera ECOSYS M3655idn", "Erro 7400 na tela");

Console.WriteLine($"Chamado nº {chamado2.NumeroChamado}");
Console.WriteLine(chamado2.Cliente);
Console.WriteLine(chamado2.Equipamento);
Console.WriteLine(chamado2.Problema);
Console.WriteLine(chamado2.DataAbertura);
Console.WriteLine(chamado2.PrazoSLA);
Console.WriteLine($"Status do chamado: {chamado2.Status}");
gerenciador.Cadastrar(chamado2);

gerenciador.ListarChamados();

Console.WriteLine();
Console.WriteLine("Lista de chamados abertos:");
gerenciador.ListarChamadosAbertos();


