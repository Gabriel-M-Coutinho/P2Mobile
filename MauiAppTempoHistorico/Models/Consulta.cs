using SQLite;

namespace MauiAppTempoHistorico.Models;

// dados bindados do site da API https://home.openweathermap.org/ VVVVVVVVVV
public class Consulta
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    // Momento em que o usuário fez a consulta (usado na busca por período).
    [NotNull] public DateTime DataConsulta { get; set; }

    // Dados de identificação da cidade devolvidos pela API.
    [NotNull] public string Cidade { get; set; } = string.Empty;
    [NotNull] public string Pais { get; set; } = string.Empty;
    [NotNull] public double Latitude { get; set; }
    [NotNull] public double Longitude { get; set; }

    // Bloco "weather" da API.
    [NotNull] public string Condicao { get; set; } = string.Empty;   // ex.: Rain, Clouds
    [NotNull] public string Descricao { get; set; } = string.Empty;  // ex.: chuva leve
    [NotNull] public string Icone { get; set; } = string.Empty;      // ex.: 10d

    // Bloco "main" da API.
    [NotNull] public double Temperatura { get; set; }
    [NotNull] public double SensacaoTermica { get; set; }
    [NotNull] public double TempMinima { get; set; }
    [NotNull] public double TempMaxima { get; set; }
    [NotNull] public int Pressao { get; set; }
    [NotNull] public int Umidade { get; set; }

    // Demais blocos da API.
    [NotNull] public int Visibilidade { get; set; }
    [NotNull] public double VelocidadeVento { get; set; }
    [NotNull] public int DirecaoVento { get; set; }
    [NotNull] public int Nebulosidade { get; set; }
    [NotNull] public DateTime NascerDoSol { get; set; }
    [NotNull] public DateTime PorDoSol { get; set; }
    [NotNull] public int FusoHorario { get; set; }

    // true = dados gerados pelo mock (API fora do ar). bool nunca é nulo.
    public bool Simulado { get; set; }

    // ---------- Propriedades calculadas: [Ignore] = não viram coluna no banco ----------

    // URL do ícone oficial da OpenWeather (mesma usada no AppTempoAgora).
    [Ignore] public string UrlIcone => $"https://openweathermap.org/img/wn/{Icone}@2x.png";

    // Texto resumido usado na ListView: "23,5 °C - nublado".
    [Ignore] public string Resumo => $"{Temperatura:0.#} °C - {Descricao}";

    // Requisito 2: a apresentação muda conforme o ícone recebido.
    // Os dois primeiros caracteres do ícone indicam o tipo de tempo
    // (01 = céu limpo, 09/10 = chuva, 11 = tempestade...) e a última letra
    // indica dia (d) ou noite (n).
    [Ignore] string TipoIcone => Icone.Length >= 2 ? Icone[..2] : string.Empty;
    [Ignore] bool Noite => Icone.EndsWith('n');

    [Ignore]
    public string Mensagem => TipoIcone switch
    {
        "01" => Noite ? "Noite de céu limpo. Ótima para ver as estrelas!" : "Céu limpo! Use protetor solar.",
        "02" => "Poucas nuvens no céu.",
        "03" or "04" => "Tempo nublado.",
        "09" => "Chuva forte! Leve o guarda-chuva.",
        "10" => "Está chovendo. Não esqueça o guarda-chuva!",
        "11" => "Tempestade com raios! Evite sair de casa.",
        "13" => "Está nevando! Agasalhe-se bem.",
        "50" => "Névoa/neblina. Cuidado ao dirigir.",
        _ => Descricao
    };

    // Cor de fundo do cartão de acordo com a previsão.
    [Ignore]
    public Color CorFundo => TipoIcone switch
    {
        "01" => Noite ? Color.FromArgb("#3949AB") : Color.FromArgb("#FFA726"),
        "02" => Noite ? Color.FromArgb("#3F51B5") : Color.FromArgb("#42A5F5"),
        "03" or "04" => Color.FromArgb("#78909C"),
        "09" or "10" => Color.FromArgb("#1E88E5"),
        "11" => Color.FromArgb("#5C6BC0"),
        "13" => Color.FromArgb("#E3F2FD"),
        "50" => Color.FromArgb("#90A4AE"),
        _ => Color.FromArgb("#1E6FD9")
    };

    // Texto escuro em fundos claros (neve) e branco nos demais, para manter a leitura.
    [Ignore]
    public Color CorTexto => TipoIcone is "13" ? Color.FromArgb("#0D3B85") : Colors.White;


    [Ignore]
    public Brush Degrade => new LinearGradientBrush(
        new GradientStopCollection
        {
            new GradientStop(CorFundo, 0f),
            new GradientStop(CorFundo.WithLuminosity(CorFundo.GetLuminosity() * 0.65f), 1f)
        },
        new Point(0, 0), new Point(1, 1));

  
    [Ignore] public string TempCurta => $"{Temperatura:0}°";
}
