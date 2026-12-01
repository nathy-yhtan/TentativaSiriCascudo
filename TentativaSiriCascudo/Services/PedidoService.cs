using TentativaSiriCascudo.DTOs;
using TentativaSiriCascudo.Models;
using TentativaSiriCascudo.Repositories;

namespace TentativaSiriCascudo.Services
{
    public class PedidoService : IPedidoService
    {

        private readonly IPedidoRepository _repository;


        public PedidoService(IPedidoRepository repository)
        {
            _repository = repository;
        }


        public async Task<IEnumerable<Pedido>> ListarTudo() =>
            await _repository.ListarTudo();


        public async Task Criar(PedidoDTO pedidoDTO)
        {

            //validação e mapeamento de entidade
            var pedido = new Pedido
            {
                DataHora = pedidoDTO.DataHora,
                NMesa = pedidoDTO.NMesa
            };


            await _repository.Adicionar(pedido);

        }


        //put
        public async Task Atualizar(int id, PedidoDTO pedidoDTO)
        {
            var pedido = await _repository.Buscar(id);

            if (pedido == null)
            {
                throw new Exception("Pedido não encontrado");
            }

            pedido.DataHora = pedidoDTO.DataHora;
            pedido.NMesa = pedidoDTO.NMesa;

            await _repository.Atualizar(pedido);
        }


        //delete
        public async Task Remover(int id)
        {
            var pedido = await _repository.Buscar(id);

            if (pedido == null)
            {
                throw new Exception("Pedido não encontrado");
            }

            await _repository.Remover(pedido);
        }


    }
}
