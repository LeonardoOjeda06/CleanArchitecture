
using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture.Infrastructure.Repositories
{
    public class ProductRepository : IProductRepository
    {
        protected readonly ApplicationDbContext _dbContext;

        public ProductRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task AddAsync(Product item)
        {
            await _dbContext.Products.AddAsync(item);
        }

        public async Task RemoveAsync(Product item)
        {
            _dbContext.Products.Remove(item);
        }

        public async Task UpdateAsync(Product item)
        {
            _dbContext.Products.Update(item);
        }

        public async Task<IEnumerable<Product>> GetAllAsync()
        {
            // AsNoTracking -> evita que ef al traer datos los vigile como si se
            // Fuesen actualizar, recomendado solo al momento de hacer get 
            // o solo lectura de datos, esto optimiza memoria
            return await _dbContext.Products.AsNoTracking().ToListAsync();
        }

        public async Task<Product?> GetByIdAsync(Guid id)
        {
            // AsNoTracking -> evita que ef al traer datos los vigile como si se
            // Fuesen actualizar, recomendado solo al momento de hacer get 
            // o solo lectura de datos, esto optimiza memoria
            return await _dbContext.Products.AsNoTracking().FirstOrDefaultAsync(item => item.Id == id);
        }

    }
}