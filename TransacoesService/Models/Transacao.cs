using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace TransacoesService.Models;

/// <summary>
/// Representa uma transação financeira (entrada ou saída).
/// Esta classe segue o princípio SRP (Single Responsibility Principle) -
/// sua única responsabilidade é representar os dados de uma transação.
/// </summary>
public class Transacao
{
    /// <summary>
    /// Identificador único da transação no MongoDB.
    /// O atributo [BsonId] indica que esta propriedade é a chave primária.
    /// O [BsonRepresentation] permite que o MongoDB armazene como ObjectId,
    /// mas nós trabalhemos com string no código C#.
    /// </summary>
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    /// <summary>
    /// Descrição da transação (ex: "Pagamento de salário", "Compra de material").
    /// O atributo [BsonElement] mapeia esta propriedade para o campo "Descricao" no MongoDB.
    /// </summary>
    [BsonElement("Descricao")]
    public string Descricao { get; set; } = string.Empty;

    /// <summary>
    /// Valor monetário da transação.
    /// Usando decimal para precisão financeira (evita problemas de arredondamento do float/double).
    /// </summary>
    [BsonElement("Valor")]
    public decimal Valor { get; set; }

    /// <summary>
    /// Data e hora em que a transação foi realizada.
    /// </summary>
    [BsonElement("Data")]
    public DateTime Data { get; set; }

    /// <summary>
    /// Tipo da transação: "Entrada" ou "Saida".
    /// Em um sistema mais robusto, isso poderia ser um enum.
    /// </summary>
    [BsonElement("Tipo")]
    public string Tipo { get; set; } = string.Empty;
}
