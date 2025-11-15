using Microsoft.AspNetCore.Mvc;
using TransacoesService.Models;
using TransacoesService.Services;

namespace TransacoesService.Controllers;

/// <summary>
/// Controlador REST API para gerenciar transações financeiras.
/// Segue o princípio SRP - responsável apenas por receber requisições HTTP e delegar ao serviço.
/// Segue o princípio DIP - depende da abstração (TransacaoService) injetada, não de implementação concreta.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TransacoesController : ControllerBase
{
    private readonly TransacaoService _transacaoService;

    /// <summary>
    /// Construtor que recebe o serviço de transações via Injeção de Dependência.
    /// O ASP.NET Core automaticamente injeta a instância registrada no Program.cs.
    /// </summary>
    /// <param name="transacaoService">Serviço de transações injetado pelo container de DI</param>
    public TransacoesController(TransacaoService transacaoService)
    {
        _transacaoService = transacaoService;
    }

    /// <summary>
    /// GET api/transacoes
    /// Retorna todas as transações cadastradas.
    /// </summary>
    /// <returns>Lista de transações com status 200 OK</returns>
    [HttpGet]
    public async Task<ActionResult<List<Transacao>>> Get()
    {
        var transacoes = await _transacaoService.GetAsync();
        return Ok(transacoes);
    }

    /// <summary>
    /// GET api/transacoes/{id}
    /// Retorna uma transação específica pelo ID.
    /// </summary>
    /// <param name="id">ID da transação</param>
    /// <returns>Transação encontrada (200 OK) ou 404 Not Found</returns>
    [HttpGet("{id}")]
    public async Task<ActionResult<Transacao>> Get(string id)
    {
        var transacao = await _transacaoService.GetAsync(id);

        if (transacao == null)
        {
            return NotFound(new { mensagem = $"Transação com ID {id} não encontrada." });
        }

        return Ok(transacao);
    }

    /// <summary>
    /// POST api/transacoes
    /// Cria uma nova transação.
    /// </summary>
    /// <param name="novaTransacao">Dados da transação a ser criada (enviados no corpo da requisição)</param>
    /// <returns>201 Created com a localização do recurso criado</returns>
    [HttpPost]
    public async Task<ActionResult<Transacao>> Post([FromBody] Transacao novaTransacao)
    {
        // Validação básica
        if (string.IsNullOrWhiteSpace(novaTransacao.Descricao))
        {
            return BadRequest(new { mensagem = "Descrição é obrigatória." });
        }

        if (novaTransacao.Valor <= 0)
        {
            return BadRequest(new { mensagem = "Valor deve ser maior que zero." });
        }

        if (novaTransacao.Tipo != "Entrada" && novaTransacao.Tipo != "Saida")
        {
            return BadRequest(new { mensagem = "Tipo deve ser 'Entrada' ou 'Saida'." });
        }

        // Define a data atual se não foi fornecida
        if (novaTransacao.Data == default(DateTime))
        {
            novaTransacao.Data = DateTime.UtcNow;
        }

        await _transacaoService.CreateAsync(novaTransacao);

        // CreatedAtAction retorna 201 Created com o header Location apontando para o recurso criado
        // O primeiro parâmetro é o nome da action (método Get)
        // O segundo são os parâmetros de rota (id)
        // O terceiro é o objeto criado
        return CreatedAtAction(nameof(Get), new { id = novaTransacao.Id }, novaTransacao);
    }

    /// <summary>
    /// PUT api/transacoes/{id}
    /// Atualiza uma transação existente.
    /// </summary>
    /// <param name="id">ID da transação a ser atualizada</param>
    /// <param name="transacaoAtualizada">Novos dados da transação</param>
    /// <returns>204 No Content ou 404 Not Found</returns>
    [HttpPut("{id}")]
    public async Task<IActionResult> Put(string id, [FromBody] Transacao transacaoAtualizada)
    {
        var transacaoExistente = await _transacaoService.GetAsync(id);

        if (transacaoExistente == null)
        {
            return NotFound(new { mensagem = $"Transação com ID {id} não encontrada." });
        }

        // Mantém o ID original
        transacaoAtualizada.Id = id;

        await _transacaoService.UpdateAsync(id, transacaoAtualizada);

        // NoContent retorna 204, indicando sucesso sem corpo de resposta
        return NoContent();
    }

    /// <summary>
    /// DELETE api/transacoes/{id}
    /// Remove uma transação.
    /// </summary>
    /// <param name="id">ID da transação a ser removida</param>
    /// <returns>204 No Content ou 404 Not Found</returns>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var transacao = await _transacaoService.GetAsync(id);

        if (transacao == null)
        {
            return NotFound(new { mensagem = $"Transação com ID {id} não encontrada." });
        }

        await _transacaoService.RemoveAsync(id);

        return NoContent();
    }
}
