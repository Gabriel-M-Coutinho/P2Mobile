using MauiAppTempoHistorico.Views;

namespace MauiAppTempoHistorico
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            // Mesmo padrão do AppMeuCombustivel: registra as rotas para navegar
            // com Shell.Current.GoToAsync("NomeDaRota").
            Routing.RegisterRoute("NovaConsulta", typeof(NovaConsulta));
            Routing.RegisterRoute("BuscaConsultas", typeof(BuscaConsultas));
        }
    }
}
