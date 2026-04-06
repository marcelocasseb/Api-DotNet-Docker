using MinhaApi.DTOs;
namespace MinhaApi.Services;
public interface IProdutoService
{
    List<ProdutoResponseDto> ObterTodos();
    ProdutoResponseDto? ObterPorId(int id);
    ProdutoResponseDto Adicionar(ProdutoCreateDto dto);
}