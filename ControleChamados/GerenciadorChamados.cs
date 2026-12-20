class GerenciadorChamados
{
    // Lista de chamados
    private List<Chamado> chamados = new List<Chamado>();

    // Adiciona à lista de chamados cadastrados.
    public void Cadastrar(Chamado chamado)
    {
        chamados.Add(chamado);
    }

    // Repetição para percorrer a lista de chamados cadastrados.
    // Lista os chamados e contabiliza seus status.
    public void ListarChamados()
    {
        // Contadores dos chamados por status.
        int abertos = 0;
        int deslocamento = 0;
        int atendimento = 0;
        int encerrados = 0;

        // Repetição que percorre a lista de chamados
        foreach (Chamado chamado in chamados)
        {
            Console.WriteLine($"Chamado nº {chamado.NumeroChamado} - {chamado.Cliente} - {chamado.Status}");

            /// Verifica se o chamado está aberto.
            if (chamado.Status == StatusChamado.Aberto)
            {
                abertos++;
            }
            // Verifica se o chamado está em deslocamento.
            else if (chamado.Status == StatusChamado.Deslocamento)
            {
                deslocamento++;
            }
            // Verifica se o chamado está em atendimento.
            else if (chamado.Status == StatusChamado.Atendimento)
            {
                atendimento++;
            }
            // Verifica se o chamado está encerrado.
            else if (chamado.Status == StatusChamado.Fechado)
            {
                encerrados++;
            }
        }
        // Cria uma linha em branco
        Console.WriteLine();

        // Exibe o resumo gerencial dos chamados.
        Console.WriteLine($"Total de chamados em aberto: {abertos + deslocamento + atendimento}");
        Console.WriteLine($"    Aguardando ação técnica: {abertos}");
        Console.WriteLine($"    Em deslocamento: {deslocamento}");
        Console.WriteLine($"    Em atendimento: {atendimento}");
        Console.WriteLine();
        Console.WriteLine();
        Console.WriteLine($"Total de chamados encerrados: {encerrados}");
        Console.WriteLine($"Total geral de chamados: {chamados.Count}");

    }

    // Lista todos os chamados que ainda não foram encerrados.
    public void ListarChamadosAbertos()
    {
        // Repetição que percorre a lista de chamados
        foreach (Chamado chamado in chamados)
        {
            if (chamado.Status != StatusChamado.Fechado)
            {
                Console.WriteLine($"Chamado nº {chamado.NumeroChamado} - {chamado.Cliente}");
            }
        }
    }

    // Localiza e fecha um chamado pelo seu número.
    public void FecharChamado(int numero)
    {
        // Percorre a lista de chamados cadastrados.
        foreach (Chamado chamado in chamados)
        {
            // Verifica se o número do chamado é igual ao número recebido.
            if (chamado.NumeroChamado == numero)
            {
                chamado.Fechar();
            }
        }
    }

    // Envia a lista de chamados para ser salva em JSON.
    public void SalvarChamados()
    {
        ArquivoJson arquivo = new ArquivoJson();
        arquivo.Salvar(chamados);
    }

    // Recupera a lista de chamados armazenada no JSON.
    public void CarregarChamados()
    {
        ArquivoJson arquivo = new ArquivoJson();
        chamados = arquivo.Carregar();
    }

    // Método responsável por listar os chamados de um determinado cliente.
    public void ListarPorCliente(string cliente)
    {
        // Percorre a lista de chamados cadastrados.
        foreach (Chamado chamado in chamados)
        {
            // Verifica se o cliente do chamado é igual ao cliente pesquisado.
            if (chamado.Cliente == cliente)
            {
                Console.WriteLine($"Chamado nº {chamado.NumeroChamado} - {chamado.Cliente} - {chamado.Status}");
            }
        }
    }

    // Método responsável por listar os chamados de acordo com o status.
    public void ListarPorStatus(StatusChamado status)
    {
        // Percorre a lista de chamados cadastrados.
        foreach (Chamado chamado in chamados)
        {
            // Compara o status do chamado com o status pesquisado.
            if (chamado.Status == status)
            {
                Console.WriteLine($"Chamado nº {chamado.NumeroChamado} - {chamado.Cliente} - {chamado.Status}");
            }
        }
    }

    // Lista os chamados em aberto por ordem de urgência do SLA.
    public void ListarPorSLA()
    {
        // Seleciona os chamados não encerrados e ordena pelo prazo do SLA.
        var chamadosOrdenados = chamados
            .Where(chamado => chamado.Status != StatusChamado.Fechado)
            .OrderBy(chamado => chamado.PrazoSLA);

        // Percorre e exibe os chamados ordenados pela urgência do SLA.
        foreach (Chamado chamado in chamadosOrdenados)
        {
            // Calcula o tempo restante até o vencimento do SLA.
            TimeSpan tempoRestante = chamado.PrazoSLA - DateTime.Now;

            // Verifica se o prazo do SLA está vencido.
            if (tempoRestante.TotalHours < 0)
            {
                Console.WriteLine($"Chamado nº {chamado.NumeroChamado} - {chamado.Cliente} - SLA vencido");
            }
            else
            {
                Console.WriteLine($"Chamado nº {chamado.NumeroChamado} - {chamado.Cliente} - Restam {tempoRestante.TotalHours:F2} horas");
            }
        }


    }
}
