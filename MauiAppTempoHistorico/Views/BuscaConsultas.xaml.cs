using MauiAppTempoHistorico.Models;
using System.Collections.ObjectModel;

namespace MauiAppTempoHistorico.Views;

public partial class BuscaConsultas : ContentPage
{
    readonly ObservableCollection<Consulta> resultado = new();

    public BuscaConsultas()
    {
        InitializeComponent();
        lst_resultado.ItemsSource = resultado;

        // Período padrão: dos últimos 7 dias até agora.
        dtp_inicio.Date = DateTime.Today.AddDays(-7);
        tmp_inicio.Time = TimeSpan.Zero;
        dtp_fim.Date = DateTime.Today;
        tmp_fim.Time = new TimeSpan(23, 59, 0);
    }

    // Botão "Voltar" do cabeçalho próprio: ".." volta uma tela na navegação do Shell.
    private async void Button_Clicked_Voltar(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("..");

    private async void Button_Clicked_Buscar(object? sender, EventArgs e)
    {
        try
        {
            // Junta a data do DatePicker com a hora do TimePicker.
            // (No .NET 10 essas propriedades são anuláveis, por isso o "??".)
            DateTime inicio = (dtp_inicio.Date ?? DateTime.Today).Date + (tmp_inicio.Time ?? TimeSpan.Zero);
            // Soma 59 segundos para incluir as consultas feitas dentro do último minuto escolhido.
            DateTime fim = (dtp_fim.Date ?? DateTime.Today).Date + (tmp_fim.Time ?? TimeSpan.Zero)
                           + TimeSpan.FromSeconds(59);

            if (fim < inicio)
            {
                await DisplayAlertAsync("Atenção", "A data/hora final deve ser depois da inicial.", "OK");
                return;
            }

            resultado.Clear();
            foreach (var c in await App.Db.Search(txt_cidade.Text ?? string.Empty, inicio, fim))
                resultado.Add(c);

            lbl_total.Text = $"{resultado.Count} consulta(s) encontrada(s).";
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }

    private async void lst_resultado_ItemTapped(object? sender, ItemTappedEventArgs e)
    {
        if (e.Item is Consulta consulta)
            await Navigation.PushAsync(new DetalheConsulta { BindingContext = consulta });

        lst_resultado.SelectedItem = null;
    }

    // Mesmo menu de contexto da tela inicial (requisito 5).
    private async void MenuItem_Clicked_Remover(object? sender, EventArgs e)
    {
        try
        {
            if ((sender as MenuItem)?.BindingContext is not Consulta consulta)
                return;

            if (await DisplayAlertAsync("Tem certeza?", $"Remover a consulta de {consulta.Cidade}?", "Sim", "Não"))
            {
                await App.Db.Delete(consulta.Id);
                resultado.Remove(consulta);
                lbl_total.Text = $"{resultado.Count} consulta(s) encontrada(s).";
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }
}
