namespace TransacoesService.Models;

/// <summary>
/// Classe de configuração para conexão com o MongoDB.
/// Segue o padrão Options Pattern do .NET para configurações fortemente tipadas.
/// Esta classe será preenchida automaticamente com os valores do appsettings.json.
/// </summary>
public class DatabaseSettings
{
    /// <summary>
    /// String de conexão do MongoDB.
    /// Formato: mongodb://localhost:27017 ou mongodb://usuario:senha@host:porta
    /// </summary>
    public string ConnectionString { get; set; } = string.Empty;

    /// <summary>
    /// Nome do banco de dados no MongoDB.
    /// </summary>
    public string DatabaseName { get; set; } = string.Empty;

    /// <summary>
    /// Nome da coleção (equivalente a uma tabela em SQL) onde as transações serão armazenadas.
    /// </summary>
    public string CollectionName { get; set; } = string.Empty;
}
