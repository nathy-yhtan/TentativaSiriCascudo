using TentativaSiriCascudo.DTOs;
using TentativaSiriCascudo.Models;
using TentativaSiriCascudo.Repositories;

namespace TentativaSiriCascudo.Services
{
    public class ItenspedidoService : IItenspedidoService
    {

        private readonly IItenspedidoRepository _repository;


        public ItenspedidoService(IItenspedidoRepository repository)
        {
            _repository = repository;
        }


        public async Task<IEnumerable<Itenspedido>> ListarTudo() =>
            await _repository.ListarTudo();


        public async Task Criar(ItenspedidoDTO itenspedidoDTO)
        {

            //validação e mapeamento de entidade
            var itenspedido = new Itenspedido
            {
                Qtd = itenspedidoDTO.Qtd,
                ProdutoId = itenspedidoDTO.ProdutoId,
                PedidoId = itenspedidoDTO.PedidoId
            };


            await _repository.Adicionar(itenspedido);

        }


        //put
        public async Task Atualizar(int id, ItenspedidoDTO itenspedidoDTO)
        {
            var itenspedido = await _repository.Buscar(id);

            if (itenspedido == null)
            {
                throw new Exception("Item do pedido não encontrado");
            }

            itenspedido.Qtd = itenspedidoDTO.Qtd;
            itenspedido.ProdutoId = itenspedidoDTO.ProdutoId;
            itenspedido.PedidoId = itenspedidoDTO.PedidoId;

            await _repository.Atualizar(itenspedido);
        }


        //delete
        public async Task Remover(int id)
        {
            var itenspedido = await _repository.Buscar(id);

            if (itenspedido == null)
            {
                throw new Exception("Item do pedido não encontrado");
            }

            await _repository.Remover(itenspedido);
        }


    }
}
