using MauiAppTempoHistorico.Models;
using System.Collections.ObjectModel;

namespace MauiAppTempoHistorico.Views;

// Estrutura adaptada do ListaProdutos do AppMinhasCompras.
public partial class ListaConsultas : ContentPage
{
    // ObservableCollection avisa a ListView sempre que um item entra ou sai,
    // então a tela se atualiza sozinha ao remover uma consulta.
    readonly ObservableCollection<Consulta> lista_consultas = new();

    public ListaConsultas()
    {
        InitializeComponent();
        lst_consultas.ItemsSource = lista_consultas;
    }

    // Recarrega sempre que a tela aparece (ex.: ao voltar da "Nova consulta").
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await CarregarConsultasAsync();
    }

    private async Task CarregarConsultasAsync()
    {
        try
        {
            lista_consultas.Clear();
            foreach (var c in await App.Db.Select())
                lista_consultas.Add(c);

            AtualizarTotal();
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Erro", ex.Message, "OK");
        }
    }

    // Atualiza o texto do cabeçalho e mostra a mensagem de "lista vazia" quando preciso.
    private void AtualizarTotal()
    {
        lbl_total.Text = lista_consultas.Count switch
        {
            0 => "Nenhuma consulta ainda",
            1 => "1 consulta salva",
            int n => $"{n} consultas salvas"
        };
        lbl_vazio.IsVisible = lista_consultas.Count == 0;
    }

    private async void lst_consultas_Refreshing(object? sender, EventArgs e)
    {
        await CarregarConsultasAsync();
        lst_consultas.IsRefreshing = false;
    }

    // Navegação por rota do Shell (rotas registradas no AppShell.xaml.cs).
    private async void Button_Clicked_Nova(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("NovaConsulta");

    private async void Button_Clicked_Buscar(object? sender, EventArgs e)
        => await Shell.Current.GoToAsync("BuscaConsultas");

    // Ao tocar num item, abre o cartão customizado daquela consulta.
    // Aqui usamos PushAsync passando o objeto no BindingContext (como no EditarProduto do AppMinhasCompras).
    private async void lst_consultas_ItemTapped(object? sender, ItemTappedEventArgs e)
    {
        if (e.Item is Consulta consulta)
            await Navigation.PushAsync(new DetalheConsulta { BindingContext = consulta });

        lst_consultas.SelectedItem = null;
    }

    // Requisito 5: item "Remover" do menu de contexto.
    // O BindingContext do MenuItem é a Consulta da linha em que o menu foi aberto.
    private async void MenuItem_Clicked_Remover(object? sender, EventArgs e)
    {
        try
        {
            if ((sender as MenuItem)?.BindingContext is not Consulta consulta)
                return;

            bool confirmacao = await DisplayAlertAsync(
                "Tem certeza?",
                $"Remover a consulta de {consulta.Cidade} feita em {consulta.DataConsulta:dd/MM/yyyy HH:mm}?",
                "Sim", "Não");

            if (confirmacao)
            {
                await App.Db.Delete(consulta.Id);   // apaga do SQLite
                lista_consultas.Remove(consulta);   // tira da tela
                AtualizarTotal();
            }
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Ops", ex.Message, "OK");
        }
    }
}
