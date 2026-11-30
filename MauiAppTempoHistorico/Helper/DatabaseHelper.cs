using MauiAppTempoHistorico.Models;
using SQLite;

namespace MauiAppTempoHistorico.Helper;


public class DatabaseHelper
{
    readonly SQLiteAsyncConnection _conn;

    public DatabaseHelper(string path)
    {
        _conn = new SQLiteAsyncConnection(path);


        _conn.CreateTableAsync<Consulta>().Wait();
    }

    // Requisito 1: grava uma consulta no histórico.
    public Task<int> Insert(Consulta c) => _conn.InsertAsync(c);

    // Requisito 4: lista todas as consultas, das mais recentes para as mais antigas.
    public Task<List<Consulta>> Select()
        => _conn.Table<Consulta>()
                .OrderByDescending(c => c.DataConsulta)
                .ToListAsync();

    // Requisito 5: remove uma consulta pelo Id.
    public Task<int> Delete(int id)
        => _conn.Table<Consulta>().DeleteAsync(c => c.Id == id);

    // Requisito 3: busca por cidade e por período (data/hora inicial e final).

    public Task<List<Consulta>> Search(string cidade, DateTime inicio, DateTime fim)
    {
        string termo = cidade?.Trim() ?? string.Empty;

        return _conn.Table<Consulta>()
                    .Where(c => c.Cidade.Contains(termo)
                             && c.DataConsulta >= inicio
                             && c.DataConsulta <= fim)
                    .OrderByDescending(c => c.DataConsulta)
                    .ToListAsync();
    }
}
