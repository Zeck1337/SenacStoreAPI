using Microsoft.EntityFrameworkCore;
using SenacStoreAPI.Models;

namespace SenacStoreAPI.Data
{
    public class SenacStoreDbContext:DbContext
    {
        public SenacStoreDbContext(DbContextOptions<SenacStoreDbContext> options) : base(options) { }

        //Models
        public DbSet<Produto> Produtos { get; set; }
    }
}
