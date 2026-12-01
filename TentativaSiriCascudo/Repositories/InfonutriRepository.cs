using Microsoft.EntityFrameworkCore;
using TentativaSiriCascudo.Data;
using TentativaSiriCascudo.Models;

namespace TentativaSiriCascudo.Repositories
{

    //boa pratica separar pois aqui é a infraestrutura de dados "como o sistema vai salvar"
    //a interface é a regra de negocios
    public class InfonutriRepository : IInfonutriRepository
    {

        //conexão com o B.D., variável banco de dados
        private readonly AppDbContext _context;


        //construtor
        public InfonutriRepository(AppDbContext context)
        {
            _context = context;
        }


        //retornar todas as Infonutri
        public async Task<IEnumerable<Infonutri>> ListarTudo()
        {
            return await _context.Infonutris
                .ToListAsync();
        }


        //salvar no B.D.
        public async Task Adicionar(Infonutri infonutri)
        {
            await _context.Infonutris.AddAsync(infonutri);
            await _context.SaveChangesAsync();
        }


        //buscar no banco
        public async Task<Infonutri?> Buscar(int id)
        {
            return await _context.Infonutris.FindAsync(id);
        }


        //put
        public async Task Atualizar(Infonutri infonutri)
        {
            _context.Infonutris.Update(infonutri);
            await _context.SaveChangesAsync();
        }


        //delete
        public async Task Remover(Infonutri infonutri)
        {
            _context.Infonutris.Remove(infonutri);
            await _context.SaveChangesAsync();
        }


    }

}