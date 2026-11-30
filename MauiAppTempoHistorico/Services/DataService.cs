using MauiAppTempoHistorico.Models;
using Newtonsoft.Json.Linq;
using System.Net;

namespace MauiAppTempoHistorico.Services;

public static class DataService
{

    static readonly HttpClient _client = new() { Timeout = TimeSpan.FromSeconds(10) };


    // Chaves da OpenWeather (toda requisição exige o parâmetro appid):
    // 1) Chave principal (a minha): vem da variável OPENWEATHER_API_KEY, definida no
    //    Properties/launchSettings.json. Se não existir (ex.: no Android, que não usa
    //    o launchSettings), usa a mesma chave fixada aqui.
    static readonly string Chave =
        Environment.GetEnvironmentVariable("OPENWEATHER_API_KEY")
        ?? "6135072afe7f6cec1537d5cb08a5a1a2";

    // 2) Chave reserva (a do professor, usada no AppTempoAgora): só é usada se a
    //    principal for recusada pela API (HTTP 401 = chave inválida/desativada).
    const string ChaveReserva = "dbf1a5c328bfc458aab4b2579c0d5903";

    // Monta a URL da consulta do tempo atual para a cidade e a chave informadas.
    static string MontarUrl(string cidade, string chave)
        => "https://api.openweathermap.org/data/2.5/weather?" +
           $"q={Uri.EscapeDataString(cidade.Trim())}&units=metric&lang=pt_br&appid={chave}";

    public static async Task<Consulta> GetTempo(string cidade)
    {
        if (string.IsNullOrWhiteSpace(cidade))
            throw new Exception("Informe a cidade.");

        HttpResponseMessage resposta;
        try
        {
            resposta = await _client.GetAsync(MontarUrl(cidade, Chave));

            // Se a minha chave for recusada, tenta de novo com a do professor.
            if (resposta.StatusCode == HttpStatusCode.Unauthorized)
            {
                resposta.Dispose();
                resposta = await _client.GetAsync(MontarUrl(cidade, ChaveReserva));
            }
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            // Sem internet ou tempo esgotado: a API está indisponível.
            throw new ApiIndisponivelException("Sem conexão com a OpenWeather.");
        }

        using var _ = resposta;

        if (resposta.StatusCode == HttpStatusCode.NotFound)
            throw new Exception($"Cidade \"{cidade}\" não encontrada.");

        // 401 = chave inválida ou ainda não ativada; 429/5xx = limite ou servidor fora.
        if (!resposta.IsSuccessStatusCode)
            throw new ApiIndisponivelException($"OpenWeather respondeu {(int)resposta.StatusCode}.");

        JObject dados = JObject.Parse(await resposta.Content.ReadAsStringAsync());

        // Lê cada campo como anulável: se a API não mandar algum deles, fica null.
        string? nome = (string?)dados["name"];
        string? pais = (string?)dados["sys"]?["country"];
        double? lat = (double?)dados["coord"]?["lat"];
        double? lon = (double?)dados["coord"]?["lon"];
        string? condicao = (string?)dados["weather"]?[0]?["main"];
        string? descricao = (string?)dados["weather"]?[0]?["description"];
        string? icone = (string?)dados["weather"]?[0]?["icon"];
        double? temp = (double?)dados["main"]?["temp"];
        double? sensacao = (double?)dados["main"]?["feels_like"];
        double? tempMin = (double?)dados["main"]?["temp_min"];
        double? tempMax = (double?)dados["main"]?["temp_max"];
        int? pressao = (int?)dados["main"]?["pressure"];
        int? umidade = (int?)dados["main"]?["humidity"];
        int? visibilidade = (int?)dados["visibility"];
        double? vento = (double?)dados["wind"]?["speed"];
        int? direcaoVento = (int?)dados["wind"]?["deg"];
        int? nuvens = (int?)dados["clouds"]?["all"];
        long? nascer = (long?)dados["sys"]?["sunrise"];
        long? poente = (long?)dados["sys"]?["sunset"];
        int? fuso = (int?)dados["timezone"];

        // Requisito 1 - "Não grave dados nulos": se QUALQUER campo vier nulo/vazio,
        // a consulta é recusada aqui e nada é gravado no banco.
        if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(pais) ||
            string.IsNullOrWhiteSpace(condicao) || string.IsNullOrWhiteSpace(descricao) ||
            string.IsNullOrWhiteSpace(icone) ||
            lat is null || lon is null || temp is null || sensacao is null ||
            tempMin is null || tempMax is null || pressao is null || umidade is null ||
            visibilidade is null || vento is null || direcaoVento is null || nuvens is null ||
            nascer is null || poente is null || fuso is null)
        {
            throw new Exception("O web service retornou dados incompletos. " +
                                "A consulta não foi gravada para não salvar dados nulos.");
        }

        // Tudo preenchido: monta a entidade com valores não anuláveis (.Value).
        return new Consulta
        {
            DataConsulta = DateTime.Now,
            Cidade = nome,
            Pais = pais,
            Latitude = lat.Value,
            Longitude = lon.Value,
            Condicao = condicao,
            Descricao = descricao,
            Icone = icone,
            Temperatura = temp.Value,
            SensacaoTermica = sensacao.Value,
            TempMinima = tempMin.Value,
            TempMaxima = tempMax.Value,
            Pressao = pressao.Value,
            Umidade = umidade.Value,
            Visibilidade = visibilidade.Value,
            VelocidadeVento = vento.Value,
            DirecaoVento = direcaoVento.Value,
            Nebulosidade = nuvens.Value,
            // A API manda horários em Unix Time; convertemos para a hora local.
            NascerDoSol = DateTimeOffset.FromUnixTimeSeconds(nascer.Value).LocalDateTime,
            PorDoSol = DateTimeOffset.FromUnixTimeSeconds(poente.Value).LocalDateTime,
            FusoHorario = fuso.Value
        };
    }

    // ---------------------------------------------------------------------------
    // MOCK (dados simulados)
    // Usado quando a API não responde (ex.: chave nova da OpenWeather, que leva
    // até 2 horas para ser ativada). Gera uma Consulta com TODOS os campos
    // preenchidos (nenhum nulo) e um tempo sorteado, para dar para ver as cores
    // e os ícones diferentes do requisito 2.
    // ---------------------------------------------------------------------------

    // Cada linha: condição, descrição, ícone, temperatura base.
    static readonly (string condicao, string descricao, string icone, double temp)[] _climasMock =
    {
        ("Clear", "céu limpo", "01d", 30),
        ("Clear", "céu limpo", "01n", 19),
        ("Clouds", "poucas nuvens", "02d", 26),
        ("Clouds", "nublado", "04d", 22),
        ("Rain", "chuva leve", "10d", 20),
        ("Rain", "chuva forte", "09d", 18),
        ("Thunderstorm", "trovoadas", "11d", 21),
        ("Snow", "neve", "13d", -2),
        ("Mist", "névoa", "50d", 15),
    };

    public static Consulta GerarMock(string cidade)
    {
        var r = Random.Shared;
        var clima = _climasMock[r.Next(_climasMock.Length)];
        double temp = Math.Round(clima.temp + r.NextDouble() * 4 - 2, 1);

        return new Consulta
        {
            DataConsulta = DateTime.Now,
            // Primeira letra maiúscula, como a API devolveria.
            Cidade = cidade.Trim().Length > 1
                ? char.ToUpper(cidade.Trim()[0]) + cidade.Trim()[1..]
                : cidade.Trim().ToUpper(),
            Pais = "BR",
            Latitude = -22.29,
            Longitude = -48.56,
            Condicao = clima.condicao,
            Descricao = clima.descricao,
            Icone = clima.icone,
            Temperatura = temp,
            SensacaoTermica = Math.Round(temp + 1.5, 1),
            TempMinima = Math.Round(temp - 3, 1),
            TempMaxima = Math.Round(temp + 4, 1),
            Pressao = 1010 + r.Next(10),
            Umidade = 40 + r.Next(50),
            Visibilidade = 10000,
            VelocidadeVento = Math.Round(r.NextDouble() * 8, 1),
            DirecaoVento = r.Next(360),
            Nebulosidade = r.Next(101),
            NascerDoSol = DateTime.Today.AddHours(5).AddMinutes(45),
            PorDoSol = DateTime.Today.AddHours(18).AddMinutes(40),
            FusoHorario = -10800,
            Simulado = true
        };
    }
}

// Exceção própria para "a API não respondeu": é o sinal para usar o mock.
// Erros do usuário (cidade vazia ou inexistente) continuam como Exception comum.
public class ApiIndisponivelException(string mensagem) : Exception(mensagem);
