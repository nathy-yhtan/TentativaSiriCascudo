using System.Collections;
using TentativaSiriCascudo.Models;

namespace TentativaSiriCascudo.Repositories
{
    public interface IFornecedorRepository
    {

        Task<IEnumerable<Fornecedor>> ListarTudo();


        //regra pra criar novos registros
        Task Adicionar(Fornecedor fornecedor);


        //buscar
        Task<Fornecedor?> Buscar(int id);


        //put
        Task Atualizar(Fornecedor fornecedor);


        //delete
        Task Remover(Fornecedor fornecedor);

    }
}