using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.Interfaces
{
    public interface IProductRepository
    {
        Task AddAsync(Product item);
        Task UpdateAsync(Product item);
        Task RemoveAsync(Product item);
        Task<Product> GetByIdAsync(Guid id);
        Task<IEnumerable<Product>> GetAllAsync();
    }
} 