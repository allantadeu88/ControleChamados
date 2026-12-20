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
        int abertos = 0;
        int fechados = 0;

        // Repetição que percorre a lista de chamados
        foreach (Chamado chamado in chamados)
        {
            Console.WriteLine($"Chamado nº {chamado.NumeroChamado} - {chamado.Cliente} - {chamado.Status}");

            // Verifica se o chamado está aberto 
            if (chamado.Status == StatusChamado.Aberto)
            {
                abertos++; // Acrescenta 1 ao contador de abertos.
            }
            // verifica se o chamado está fechado
            else if (chamado.Status == StatusChamado.Fechado)
            {
                fechados++; // Acrescenta 1 ao contador de fechados.
            }
        }
        // Cria uma linha em branco
        Console.WriteLine();
        // Exibe os totais após percorrer toda a lista.
        Console.WriteLine($"Total de chamados abertos: {abertos}");
        Console.WriteLine($"Total de chamados fechados: {fechados}");
    }

    // Lista somente os chamados com status aberto.
    public void ListarChamadosAbertos()
    {
        // Repetição que percorre a lista de chamados
        foreach (Chamado chamado in chamados)
        {
            if (chamado.Status == StatusChamado.Aberto)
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
}
