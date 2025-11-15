using Microsoft.Extensions.Options;
using MongoDB.Driver;
using TransacoesService.Models;

namespace TransacoesService.Services;

/// <summary>
/// Serviço responsável por todas as operações de dados relacionadas a Transações.
/// Segue o princípio SRP - única responsabilidade é gerenciar o acesso aos dados de transações.
/// Segue o princípio DIP (Dependency Inversion) - depende da abstração IOptions, não de configuração concreta.
/// </summary>
public class TransacaoService
{
    private readonly IMongoCollection<Transacao> _transacoesCollection;

    /// <summary>
    /// Construtor que recebe as configurações do banco de dados via Injeção de Dependência.
    /// O IOptions<DatabaseSettings> é uma abstração do .NET para acessar configurações.
    /// </summary>
    /// <param name="databaseSettings">Configurações do MongoDB injetadas pelo container de DI</param>
    public TransacaoService(IOptions<DatabaseSettings> databaseSettings)
    {
        // Extrai os valores das configurações
        var settings = databaseSettings.Value;

        // Cria o cliente MongoDB usando a connection string
        var mongoClient = new MongoClient(settings.ConnectionString);

        // Obtém referência ao banco de dados
        var mongoDatabase = mongoClient.GetDatabase(settings.DatabaseName);

        // Obtém referência à coleção de transações
        // Esta coleção será criada automaticamente no primeiro insert, se não existir
        _transacoesCollection = mongoDatabase.GetCollection<Transacao>(settings.CollectionName);
    }

    /// <summary>
    /// Recupera todas as transações do banco de dados de forma assíncrona.
    /// </summary>
    /// <returns>Lista de todas as transações</returns>
    public async Task<List<Transacao>> GetAsync()
    {
        // Find(_ => true) significa "buscar todos os documentos"
        // ToListAsync() executa a query e retorna uma lista
        return await _transacoesCollection.Find(_ => true).ToListAsync();
    }

    /// <summary>
    /// Recupera uma transação específica pelo seu ID.
    /// </summary>
    /// <param name="id">ID da transação a ser buscada</param>
    /// <returns>A transação encontrada ou null se não existir</returns>
    public async Task<Transacao?> GetAsync(string id)
    {
        return await _transacoesCollection.Find(x => x.Id == id).FirstOrDefaultAsync();
    }

    /// <summary>
    /// Cria uma nova transação no banco de dados.
    /// </summary>
    /// <param name="novaTransacao">Objeto da transação a ser inserida</param>
    public async Task CreateAsync(Transacao novaTransacao)
    {
        // InsertOneAsync adiciona um novo documento à coleção
        // O MongoDB gera automaticamente o ObjectId se não for fornecido
        await _transacoesCollection.InsertOneAsync(novaTransacao);
    }

    /// <summary>
    /// Atualiza uma transação existente.
    /// </summary>
    /// <param name="id">ID da transação a ser atualizada</param>
    /// <param name="transacaoAtualizada">Objeto com os novos dados</param>
    public async Task UpdateAsync(string id, Transacao transacaoAtualizada)
    {
        // ReplaceOneAsync substitui completamente o documento
        await _transacoesCollection.ReplaceOneAsync(x => x.Id == id, transacaoAtualizada);
    }

    /// <summary>
    /// Remove uma transação do banco de dados.
    /// </summary>
    /// <param name="id">ID da transação a ser removida</param>
    public async Task RemoveAsync(string id)
    {
        // DeleteOneAsync remove o documento que corresponde ao filtro
        await _transacoesCollection.DeleteOneAsync(x => x.Id == id);
    }
}
