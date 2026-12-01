using TentativaSiriCascudo.DTOs;
using TentativaSiriCascudo.Models;
using TentativaSiriCascudo.Repositories;

//serviço aplica as regras de negocio, seguimento de fluxo e validações
namespace TentativaSiriCascudo.Services
{

    public class InfonutriService : IInfonutriService
    {

        //enviar para o repositorio pq ele q entra em contato com o B.D.
        private readonly IInfonutriRepository _repository;


        public InfonutriService(IInfonutriRepository repository)
        {
            _repository = repository;
        }


        public async Task<IEnumerable<Infonutri>> ListarTudo() =>
            await _repository.ListarTudo();


        public async Task Criar(InfonutriDTO infonutriDTO)
        {

            //validação e mapeamento de entidade
            var infonutri = new Infonutri
            {
                Nome = infonutriDTO.Nome
            };


            await _repository.Adicionar(infonutri);

        }


        //put
        public async Task Atualizar(int id, InfonutriDTO infonutriDTO)
        {
            var infonutri = await _repository.Buscar(id);

            if (infonutri == null)
            {
                throw new Exception("Informação nutricional não encontrada");
            }

            infonutri.Nome = infonutriDTO.Nome;

            await _repository.Atualizar(infonutri);
        }


        //delete
        public async Task Remover(int id)
        {
            var infonutri = await _repository.Buscar(id);

            if (infonutri == null)
            {
                throw new Exception("Informação nutricional não encontrada");
            }

            await _repository.Remover(infonutri);
        }


    }

}