// Importa ferramentas para configurar a conversão de dados em JSON e sua recuperação.
using System.Text.Json.Serialization;

// Nesta classe teremos sobrecarga de construtores que são 2 construtores na mesma classe
class Chamado
{
    // Contador de chamados
    private static int contador = 0;
    // Construtor das propriedades criadas
    public Chamado(string cliente, string equipamento, string problema)
    {
        // Construtor receve o valor da vareável
        //propriedade = vareável 
        contador++;
        NumeroChamado = contador;
        Cliente = cliente;
        Equipamento = equipamento;
        Problema = problema;
        // DateTime.Now retorna a data e a hora atuais.
        DataAbertura = DateTime.Now;

        //AddHours() serve para acrescentar horas a uma data.
        // Acrescenta 24 horas à data de abertura
        PrazoSLA = DataAbertura.AddHours(24);
        // Chamado inicia sem data de fechamento
        // null significa que a informação ainda não possui um valor.
        DataFechamento = null;
        // Todo chamado inicia com o status Aberto
        Status = StatusChamado.Aberto;
    }

    // Construtor responsável por recuperar os chamados salvos no JSON.
    [JsonConstructor]
    public Chamado(int numeroChamado, string cliente, string equipamento,
        string problema, DateTime dataAbertura, DateTime prazoSLA,
        DateTime? dataFechamento, StatusChamado status)
    {
        // Atribui às propriedades os valores recuperados do JSON.
        NumeroChamado = numeroChamado;
        Cliente = cliente;
        Equipamento = equipamento;
        Problema = problema;
        DataAbertura = dataAbertura;
        PrazoSLA = prazoSLA;
        DataFechamento = dataFechamento;
        Status = status;

        // Atualiza o contador para evitar números de chamados repetidos.
        if (numeroChamado > contador)
        {
            contador = numeroChamado;
        }
    }


    // Informações basicas do chamado
    public int NumeroChamado { get; }
    public string Cliente  { get; set; }
    public string Equipamento  { get; set; }
    public string Problema { get; set; }

    // Controle do prazo de atendimento
    public DateTime DataAbertura { get; }
    public DateTime PrazoSLA { get; }
    public DateTime? DataFechamento { get; private set; }

    // Situação atual do chamado
    public StatusChamado Status { get; private set; }

    // Método responsável pelo fechamento do chamado
    public void Fechar()
    {
        Status = StatusChamado.Fechado;
        DataFechamento = DateTime.Now;
    }
    // Altera o status do chamado para em deslocamento.
    public void IniciarDeslocamento()
    {
        Status = StatusChamado.Deslocamento;
    }
    // Altera o status do chamado para em Atendimento.
    public void IniciarAtendimento()
    {
        Status = StatusChamado.Atendimento;
    }

}

