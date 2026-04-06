using Microsoft.AspNetCore.Mvc;
using MinhaApi.DTOs;
using MinhaApi.Services;

namespace MinhaApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProdutosController : ControllerBase
{
    private readonly IProdutoService _service;

    public ProdutosController(IProdutoService service)
    {
        _service = service;
    }

    [HttpGet]
    public ActionResult<List<ProdutoResponseDto>> Get()
    {
        return Ok(_service.ObterTodos());
    }

    [HttpGet("{id}")]
    public ActionResult<ProdutoResponseDto> GetById(int id)
    {
        var produto = _service.ObterPorId(id);
        if (produto == null)
            return NotFound();

        return Ok(produto);
    }

    [HttpPost]
    public ActionResult<ProdutoResponseDto> Post([FromBody] ProdutoCreateDto dto)
    {
        var produtoCriado = _service.Adicionar(dto);
        return CreatedAtAction(nameof(GetById), new { id = produtoCriado.Id }, produtoCriado);
    }
}
