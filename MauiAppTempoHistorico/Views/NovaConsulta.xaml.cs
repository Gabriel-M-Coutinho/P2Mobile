using MauiAppTempoHistorico.Models;
using MauiAppTempoHistorico.Services;

namespace MauiAppTempoHistorico.Views;

public partial class NovaConsulta : ContentPage
{
    public NovaConsulta()
    {
        InitializeComponent();
    }

    // Botão "Voltar" do cabeçalho próprio: ".." volta uma tela na navegação do Shell.
    private async void Button_Clicked_Voltar(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("..");

    // Disparado pelo botão "Pesquisar" e também pelo Enter no Entry.
    private async void Button_Clicked_Previsao(object? sender, EventArgs e)
    {
        ai_carregando.IsRunning = true;
        ai_carregando.IsVisible = true;

        try
        {
            string cidade = txt_cidade.Text ?? string.Empty;
            Consulta consulta;

            try
            {
                // 1) Consulta o web service (DataService adaptado do AppTempoAgora).
                //    Se algum dado vier nulo, o DataService lança exceção e nada é gravado.
                consulta = await DataService.GetTempo(cidade);
                lbl_status.Text = "Consulta salva no histórico.";
            }
            catch (ApiIndisponivelException ex)
            {
                // API fora do ar ou chave ainda não ativada: usa o mock para o app
                // continuar funcionando. O registro fica marcado como "Simulado".
                consulta = DataService.GerarMock(cidade);
                lbl_status.Text = $"{ex.Message} Mostrando dados SIMULADOS (salvos no histórico).";
            }

            // 2) Requisito 1: grava a consulta no histórico do SQLite.
            await App.Db.Insert(consulta);

            // 3) Requisito 2: entrega a Consulta ao cartão; os Bindings trocam
            //    cor de fundo, ícone e mensagem de acordo com a previsão.
            cartao.BindingContext = consulta;
            cartao.IsVisible = true;
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
        finally
        {
            ai_carregando.IsRunning = false;
            ai_carregando.IsVisible = false;
        }
    }
}
