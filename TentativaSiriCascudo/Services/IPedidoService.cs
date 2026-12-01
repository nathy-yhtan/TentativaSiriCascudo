using TentativaSiriCascudo.DTOs;
using TentativaSiriCascudo.Models;

namespace TentativaSiriCascudo.Services
{
    public interface IPedidoService
    {

        Task<IEnumerable<Pedido>> ListarTudo();

        Task Criar(PedidoDTO pedidoDTO);

        Task Atualizar(int id, PedidoDTO pedidoDTO);

        Task Remover(int id);

    }
}
