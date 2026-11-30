namespace MauiAppTempoHistorico.Views;

// Mesmo padrão do EditarProduto do AppMinhasCompras: quem abre a página
// passa o objeto pelo BindingContext (new DetalheConsulta { BindingContext = consulta }).
public partial class DetalheConsulta : ContentPage
{
    public DetalheConsulta()
    {
        InitializeComponent();
    }

    // Botão "Voltar" do cabeçalho próprio: ".." volta uma tela na navegação do Shell.
    private async void Button_Clicked_Voltar(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("..");
}
