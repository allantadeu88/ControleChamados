GerenciadorChamados gerenciador = new GerenciadorChamados();

// Recupera os chamados salvos no JSON.
gerenciador.CarregarChamados();

// Cadastra os chamados de exemplo somente se o JSON não existir.
if (!File.Exists("chamados.json"))
{

    //Chamado nº 1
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

    //Chamado nº 2
    Chamado chamado2 = new Chamado("Fabrica de chocolate", "Kyocera ECOSYS M3655idn", "Erro 7400 na tela");

    Console.WriteLine($"Chamado nº {chamado2.NumeroChamado}");
    Console.WriteLine(chamado2.Cliente);
    Console.WriteLine(chamado2.Equipamento);
    Console.WriteLine(chamado2.Problema);
    Console.WriteLine(chamado2.DataAbertura);
    Console.WriteLine(chamado2.PrazoSLA);
    Console.WriteLine($"Status do chamado: {chamado2.Status}");
    gerenciador.Cadastrar(chamado2);
    // Cria linhas em branco.
    Console.WriteLine();
    Console.WriteLine();

    //Chamado nº 3
    Chamado chamado3 = new Chamado("Papelaria", "Samsung M4070", "Impressões manchadas");
    chamado3.IniciarDeslocamento();

    Console.WriteLine($"Chamado nº {chamado3.NumeroChamado}");
    Console.WriteLine(chamado3.Cliente);
    Console.WriteLine(chamado3.Equipamento);
    Console.WriteLine(chamado3.Problema);
    Console.WriteLine(chamado3.DataAbertura);
    Console.WriteLine(chamado3.PrazoSLA);
    Console.WriteLine($"Status do chamado: {chamado3.Status.ToString().Replace("EmDeslocamento", "Em deslocamento")}");
    gerenciador.Cadastrar(chamado3);
    // Cria linhas em branco.
    Console.WriteLine();
    Console.WriteLine();

    // Chamado nº 4
    Chamado chamado4 = new Chamado("Mecado", "brother dcp 5652dn", "Erro ao scannear");
    chamado4.IniciarAtendimento();

    Console.WriteLine($"Chamado nº {chamado4.NumeroChamado}");
    Console.WriteLine(chamado4.Cliente);
    Console.WriteLine(chamado4.Equipamento);
    Console.WriteLine(chamado4.Problema);
    Console.WriteLine(chamado4.DataAbertura);
    Console.WriteLine(chamado4.PrazoSLA);
    Console.WriteLine($"Status do chamado: {chamado4.Status.ToString().Replace("EmAtendimento", "Em atendimento")}");
    gerenciador.Cadastrar(chamado4);


   
    // Testa o fechamento do chamado pelo seu número.
    gerenciador.FecharChamado(2);


    // Salva a lista de chamados em um arquivo JSON.
    gerenciador.SalvarChamados();
}

// Exibe os chamados recuperados.
gerenciador.ListarChamados();

// Exibe somente os chamados que ainda não foram encerrados.
Console.WriteLine();
Console.WriteLine("Lista de chamados em aberto:");
gerenciador.ListarChamadosAbertos();

// Testa a pesquisa de chamados pelo nome do cliente.
Console.WriteLine();
Console.WriteLine("Pesquisa por cliente:");
gerenciador.ListarPorCliente("Papelaria");

// Testa a pesquisa de chamados pelo status.
Console.WriteLine();
Console.WriteLine("Pesquisa por status - Encerrados:");
gerenciador.ListarPorStatus(StatusChamado.Fechado);

// Exibe os chamados por ordem de urgência do SLA.
Console.WriteLine();
Console.WriteLine("Chamados por urgência do SLA:");
gerenciador.ListarPorSLA();

