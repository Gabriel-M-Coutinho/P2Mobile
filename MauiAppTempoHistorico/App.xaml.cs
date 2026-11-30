using MauiAppTempoHistorico.Helper;

namespace MauiAppTempoHistorico
{
    public partial class App : Application
    {
        // Mesmo padrão do AppMinhasCompras: uma única instância do helper do SQLite,
        // criada só na primeira vez que alguém acessa App.Db (inicialização "preguiçosa").
        static DatabaseHelper? _db;

        public static DatabaseHelper Db => _db ??= CriarDatabase();

        static DatabaseHelper CriarDatabase()
        {
            // O arquivo .db3 fica na pasta de dados local do app (funciona em Android e Windows).
            string path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "historico_tempo.db3");

            return new DatabaseHelper(path);
        }

        public App()
        {
            InitializeComponent();

            // Datas e números no formato brasileiro (dd/MM/yyyy, vírgula decimal).
            Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("pt-BR");
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var janela = new Window(new AppShell());

            janela.Width = 400;
            janela.Height = 750;

            return janela;
        }
    }
}
