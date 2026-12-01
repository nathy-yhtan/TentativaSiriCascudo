using Microsoft.EntityFrameworkCore;
using TentativaSiriCascudo.Data;
using TentativaSiriCascudo.Models;

namespace TentativaSiriCascudo.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {

        //conexão com o B.D., variável banco de dados
        private readonly AppDbContext _context;


        //construtor
        public ProdutoRepository(AppDbContext context)
        {
            _context = context;
        }


        //retornar todos os Produto
        public async Task<IEnumerable<Produto>> ListarTudo()
        {
            return await _context.Produtos
                .ToListAsync();
        }


        //salvar no B.D.
        public async Task Adicionar(Produto produto)
        {
            object value = await _context.Produtos.AddAsync(produto);
            await _context.SaveChangesAsync();
        }


        //buscar no banco
        public async Task<Produto?> Buscar(int id)
        {
            return await _context.Produtos.FindAsync(id);
        }


        //put
        public async Task Atualizar(Produto produto)
        {
            _context.Produtos.Update(produto);
            await _context.SaveChangesAsync();
        }


        //delete
        public async Task Remover(Produto produto)
        {
            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
        }


    }
}
