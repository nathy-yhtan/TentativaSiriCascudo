using TentativaSiriCascudo.DTOs;
using TentativaSiriCascudo.Models;

namespace TentativaSiriCascudo.Services
{
    public interface IProdutoService
    {
        Task<IEnumerable<Produto>> ListarTudo();

        Task Criar(ProdutoDTO produtoDTO);

        Task Atualizar(int id, ProdutoDTO produtoDTO);

        Task Remover(int id);
    }
}