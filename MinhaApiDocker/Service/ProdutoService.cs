using MinhaApi.DTOs;
using MinhaApi.Models;
using MinhaApi.Repositories;

namespace MinhaApi.Services;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _repository;

    public ProdutoService(IProdutoRepository repository)
    {
        _repository = repository;
    }

    public List<ProdutoResponseDto> ObterTodos()
    {
        return _repository.ObterTodos()
            .Select(p => new ProdutoResponseDto
            {
                Id = p.Id,
                Nome = p.Nome,
                Preco = p.Preco
            })
            .ToList();
    }

    public ProdutoResponseDto? ObterPorId(int id)
    {
        var produto = _repository.ObterPorId(id);
        if (produto == null)
            return null;

        return new ProdutoResponseDto
        {
            Id = produto.Id,
            Nome = produto.Nome,
            Preco = produto.Preco
        };
    }

    public ProdutoResponseDto Adicionar(ProdutoCreateDto dto)
    {
        var produto = new Produto
        {
            Nome = dto.Nome,
            Preco = dto.Preco
        };

        var produtoCriado = _repository.Adicionar(produto);
        return new ProdutoResponseDto
        {
            Id = produtoCriado.Id,
            Nome = produtoCriado.Nome,
            Preco = produtoCriado.Preco
        };
    }
}
