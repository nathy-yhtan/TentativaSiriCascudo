using System.Collections;
using TentativaSiriCascudo.Models;

namespace TentativaSiriCascudo.Repositories
{
    public interface IProdutoRepository
    {

        Task<IEnumerable<Produto>> ListarTudo();


        //regra pra criar novos registros
        Task Adicionar(Produto produto);


        Task<Produto?> Buscar(int id);


        Task Atualizar(Produto produto);


        Task Remover(Produto produto);

    }
}