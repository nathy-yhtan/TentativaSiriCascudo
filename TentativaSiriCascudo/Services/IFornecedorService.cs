using TentativaSiriCascudo.DTOs;
using TentativaSiriCascudo.Models;

namespace TentativaSiriCascudo.Services
{
    public interface IFornecedorService
    {

        Task<IEnumerable<Fornecedor>> ListarTudo();

        Task Criar(FornecedorDTO fornecedorDTO);

        Task Atualizar(int id, FornecedorDTO fornecedorDTO);

        Task Remover(int id);

    }
}
