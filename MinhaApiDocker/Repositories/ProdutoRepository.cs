using MinhaApi.Models;

namespace MinhaApi.Repositories;

public class ProdutoRepository : IProdutoRepository
{
    private static readonly List<Produto> _produtos = new();
    private static int _proximoId = 1;

    public List<Produto> ObterTodos()
    {
        return _produtos;
    }

    public Produto? ObterPorId(int id)
    {
        return _produtos.FirstOrDefault(p => p.Id == id);
    }

    public Produto Adicionar(Produto produto)
    {
        produto.Id = _proximoId++;
        _produtos.Add(produto);
        return produto;
    }
}