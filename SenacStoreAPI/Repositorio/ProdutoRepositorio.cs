using Microsoft.EntityFrameworkCore;
using SenacStoreAPI.Data;
using SenacStoreAPI.Interface;
using SenacStoreAPI.Models;

namespace SenacStoreAPI.Repositorio
{
    public class ProdutoRepositorio : IProduto
    {
        private readonly SenacStoreDbContext _context;
        public ProdutoRepositorio(SenacStoreDbContext context)
        {
            _context = context;
        }
        public async Task AddAsync(Produto produto)
        {
            await _context.Produtos.AddAsync(produto);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null)
            {
                _context.SaveChanges();
                await _context.SaveChangesAsync();
            }
        }

        public async Task<List<Produto>> GetAllAsync()
        {
            //lista todos registros
            return await _context.Produtos.ToListAsync();
        }

        public async Task<Produto> GetByIdAsync(int id)
        {
            return await _context.Produtos.FirstOrDefaultAsync(x => x.Id == id);
        }

    

        public async Task UpdateAsync(Produto produto)
        {
            _context.Produtos.Update(produto);
            await _context.SaveChangesAsync();
        }
    }
}   
