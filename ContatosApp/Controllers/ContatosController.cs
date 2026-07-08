using ContatosApp.Application.DTOs;
using ContatosApp.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace ContatosApp.Controllers;

[ApiController]
[Route("api")]
public class ContatosController : ControllerBase
{
    private readonly IContatoService _service;

    public ContatosController(IContatoService service)
    {
        _service = service;
    }

    /// <summary>
    /// Listar contatos ativos
    /// </summary>
    /// <remarks>
    /// Retorna uma lista com todos os contatos que estão com status ativo no sistema.
    /// </remarks>
    /// <response code="200">Lista de contatos retornada com sucesso</response>
    [HttpGet("buscaContatos")]
    [SwaggerOperation(OperationId = "BuscarContatos", Summary = "Listar contatos ativos")]
    [ProducesResponseType(typeof(IEnumerable<ContatoDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IEnumerable<ContatoDto>>> BuscarContatos()
    {
        var contatos = await _service.GetAllActiveAsync();
        return Ok(contatos);
    }

    /// <summary>
    /// Consultar contato por ID
    /// </summary>
    /// <remarks>
    /// Retorna as informações completas de um contato com base no ID fornecido.
    /// </remarks>
    /// <param name="id">ID do contato a ser consultado</param>
    /// <response code="200">Contato encontrado com sucesso</response>
    /// <response code="404">Contato não encontrado</response>
    [HttpGet("buscaContato/{id}")]
    [SwaggerOperation(OperationId = "BuscarContato", Summary = "Consultar contato")]
    [ProducesResponseType(typeof(ContatoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContatoDto>> BuscarContato(int id)
    {
        var contato = await _service.GetByIdAsync(id);

        if (contato == null)
            return NotFound(new { message = "Contato não encontrado" });

        return Ok(contato);
    }

    /// <summary>
    /// Registrar novo contato
    /// </summary>
    /// <remarks>
    /// Cadastra um novo contato com os dados fornecidos. O contato deve ser maior de 18 anos.
    /// </remarks>
    /// <param name="dto">Dados do contato a ser criado</param>
    /// <response code="201">Contato criado com sucesso</response>
    /// <response code="400">Dados inválidos fornecidos</response>
    [HttpPost("registrarContato")]
    [SwaggerOperation(OperationId = "RegistrarContato", Summary = "Registrar contato")]
    [ProducesResponseType(typeof(ContatoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ContatoDto>> RegistrarContato([FromBody] CreateContatoDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var contato = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(BuscarContato), new { id = contato.Id }, contato);
    }

    /// <summary>
    /// Atualizar contato existente
    /// </summary>
    /// <remarks>
    /// Atualiza as informações de um contato específico. Apenas contatos ativos podem ser atualizados.
    /// </remarks>
    /// <param name="id">ID do contato a ser atualizado</param>
    /// <param name="dto">Novos dados do contato</param>
    /// <response code="200">Contato atualizado com sucesso</response>
    /// <response code="400">Dados inválidos fornecidos</response>
    /// <response code="404">Contato não encontrado</response>
    [HttpPut("atualizarContato/{id}")]
    [SwaggerOperation(OperationId = "AtualizarContato", Summary = "Atualizar contato")]
    [ProducesResponseType(typeof(ContatoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContatoDto>> AtualizarContato(int id, [FromBody] UpdateContatoDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var contato = await _service.UpdateAsync(id, dto);

        if (contato == null)
            return NotFound(new { message = "Contato não encontrado" });

        return Ok(contato);
    }

    /// <summary>
    /// Inativar contato
    /// </summary>
    /// <remarks>
    /// Marca um contato como inativo sem removê-lo permanentemente do banco de dados.
    /// </remarks>
    /// <param name="id">ID do contato a ser inativado</param>
    /// <response code="204">Contato inativado com sucesso</response>
    /// <response code="404">Contato não encontrado</response>
    [HttpPatch("inativarContato/{id}")]
    [SwaggerOperation(OperationId = "InativarContato", Summary = "Inativar contato")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> InativarContato(int id)
    {
        var result = await _service.DeactivateAsync(id);

        if (!result)
            return NotFound(new { message = "Contato não encontrado" });

        return NoContent();
    }

    /// <summary>
    /// Excluir contato permanentemente
    /// </summary>
    /// <remarks>
    /// Remove permanentemente um contato do banco de dados. Esta ação não pode ser desfeita.
    /// </remarks>
    /// <param name="id">ID do contato a ser excluído</param>
    /// <response code="204">Contato excluído com sucesso</response>
    /// <response code="404">Contato não encontrado</response>
    [HttpDelete("deletarContato/{id}")]
    [SwaggerOperation(OperationId = "DeletarContato", Summary = "Excluir contato")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeletarContato(int id)
    {
        var result = await _service.DeleteAsync(id);

        if (!result)
            return NotFound(new { message = "Contato não encontrado" });

        return NoContent();
    }
}
