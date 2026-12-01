using System.Collections;
using TentativaSiriCascudo.Models;

namespace TentativaSiriCascudo.Repositories
{
    public interface IPedidoRepository
    {

        Task<IEnumerable<Pedido>> ListarTudo();


        //regra pra criar novos registros
        Task Adicionar(Pedido pedido);


        Task<Pedido?> Buscar(int id);


        Task Atualizar(Pedido pedido);


        Task Remover(Pedido pedido);
    }
}