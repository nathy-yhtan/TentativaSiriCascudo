using Microsoft.EntityFrameworkCore;
using TentativaSiriCascudo.Data;
using TentativaSiriCascudo.Models;

namespace TentativaSiriCascudo.Repositories
{
    //camada de acesso aos dados, so ele se comunica com o B.D. e o E.F.
    public class FornecedorRepository : IFornecedorRepository
    {

        //conexão com o B.D., variável banco de dados
        private readonly AppDbContext _context;


        //construtor
        public FornecedorRepository(AppDbContext context)
        {
            _context = context;
        }


        //retornar todo os Fornecedor
        public async Task<IEnumerable<Fornecedor>> ListarTudo()
        {
            return await _context.Fornecedores
                .ToListAsync();
        }


        //salvar no B.D.
        public async Task Adicionar(Fornecedor fornecedor)
        {
            try
            {
                await _context.Fornecedores.AddAsync(fornecedor);

                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                // Inspect this message in your debugger or logs
                var innerMessage = ex.InnerException?.Message ?? ex.Message;
                Console.WriteLine(innerMessage);
                throw;
            }

        }


        //buscar no B.D.
        public async Task<Fornecedor?> Buscar(int id)
        {
            return await _context.Fornecedores.FindAsync(id);
        }


        //put
        public async Task Atualizar(Fornecedor fornecedor)
        {
            _context.Fornecedores.Update(fornecedor);
            await _context.SaveChangesAsync();
        }


        //delete
        public async Task Remover(Fornecedor fornecedor)
        {
            _context.Fornecedores.Remove(fornecedor);
            await _context.SaveChangesAsync();
        }


    }
}