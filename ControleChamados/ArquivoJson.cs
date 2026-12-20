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

}