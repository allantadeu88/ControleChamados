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
    public void ListarChamados()
    {
        foreach (Chamado chamado in chamados)
        {
            Console.WriteLine($"Chamado nº {chamado.NumeroChamado} - {chamado.Cliente} - {chamado.Status}");
        }
    }
}
