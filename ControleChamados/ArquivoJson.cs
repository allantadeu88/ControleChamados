// Importa as ferramentas para trabalhar com JSON.
using System.Text.Json;

// Classe responsável por salvar e carregar os chamados em JSON.
class ArquivoJson
{
    // Método responsável por salvar a lista de chamados.
    public void Salvar(List<Chamado> chamados)
    {
        // Transforma a lista de chamados em um texto no formato JSON.
        string json = JsonSerializer.Serialize(chamados);
        
        // Grava o texto JSON em um arquivo.
        File.WriteAllText("chamados.json", json);

    }

    // Método responsável por recuperar os chamados salvos.
    public List<Chamado> Carregar()
    {
        // Se o arquivo não existir, retorna uma lista vazia.
        if (!File.Exists("chamados.json"))
        {
            return new List<Chamado>();
        }

        // Lê o conteúdo do arquivo JSON.
        string json = File.ReadAllText("chamados.json");

        // Transforma o texto JSON em uma lista de chamados.
        return JsonSerializer.Deserialize<List<Chamado>>(json) ?? new List<Chamado>();
    }

}