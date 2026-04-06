using MinhaApi.Models;

namespace MinhaApi.Repositories;

public interface IProdutoRepository
{
    List<Produto> ObterTodos();
    Produto? ObterPorId(int id);
    Produto Adicionar(Produto produto);
}