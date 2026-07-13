using CrudAntDesign.Application.DTOs;
using CrudAntDesign.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CrudAntDesign.Api.Controllers;

[ApiController]
[Route("api/produtos-dapper")]
public class ProdutosDapperController : ControllerBase
{
    private readonly IProdutoDapperService _service;

    public ProdutosDapperController(IProdutoDapperService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProdutoDto>>> Listar([FromQuery] string? nome, [FromQuery] string? categoria)
        => Ok(await _service.ListarAsync(nome, categoria));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProdutoDto>> ObterPorId(int id)
    {
        var produto = await _service.ObterPorIdAsync(id);
        return produto is null ? NotFound() : Ok(produto);
    }

    [HttpPost]
    public async Task<ActionResult<ProdutoDto>> Criar(CriarProdutoDto dto)
    {
        var criado = await _service.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = criado.Id }, criado);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Atualizar(int id, AtualizarProdutoDto dto)
    {
        var atualizado = await _service.AtualizarAsync(id, dto);
        return atualizado ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id)
    {
        var excluido = await _service.ExcluirAsync(id);
        return excluido ? NoContent() : NotFound();
    }

    [HttpGet("{id:int}/historico")]
    public async Task<ActionResult<IEnumerable<ProdutoHistoricoDto>>> ObterHistorico(int id)
        => Ok(await _service.ObterHistoricoAsync(id));
}
