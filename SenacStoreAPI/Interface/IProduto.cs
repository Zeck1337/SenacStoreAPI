using SenacStoreAPI.Models;

namespace SenacStoreAPI.Interface
{
    public interface IProduto
    {
        Task<List<Produto>> GetAllAsync();
        Task<Produto> GetByIdAsync(int id);        
        Task AddAsync (Produto produto);
        Task DeleteAsync(int id);
        Task UpdateAsync (Produto produto);

    }
}
