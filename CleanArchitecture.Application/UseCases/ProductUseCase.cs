using CleanArchitecture.Application.Interfaces;
using CleanArchitecture.Application.UseCases.Dto;
using CleanArchitecture.Domain.Entities;

namespace CleanArchitecture.Application.UseCases
{
    public class ProductUseCase
    {
        private readonly IProductRepository _Respository;
        private readonly IUnitOfWork _UnitOfWork;

        public ProductUseCase(IProductRepository respository, IUnitOfWork unitOfWork)
        {
            _Respository = respository;
            _UnitOfWork = unitOfWork;
        }

        public async Task<ProductResponse> CreateAsync(ProductRequest productRequest)
        {
            var product = new Product(productRequest.Name, productRequest.Price, productRequest.Stock);

            await _Respository.AddAsync(product);
            await _UnitOfWork.SaveChangesAsync();

            return ProductResponse.FromEntity(product);
        }

        public async Task<bool> UpdateAsync(Guid id, ProductRequest productRequest)
        {
            var findProduct = await _Respository.GetByIdAsync(id);
            if(findProduct == null)
                return false;
            
            findProduct.Update(productRequest.Name, productRequest.Price, productRequest.Stock);

            await _Respository.UpdateAsync(findProduct);
            await _UnitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RemoveAsync(Guid id)
        {
            var findProduct = await _Respository.GetByIdAsync(id);
            if(findProduct == null)
                return false;

            await _Respository.RemoveAsync(findProduct);
            await _UnitOfWork.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<ProductResponse>> GetAllProducts()
        {
            var products = await _Respository.GetAllAsync();
            return products.Select(item => ProductResponse.FromEntity(item));
        }

        public async Task<ProductResponse?> GetProductById(Guid id)
        {
            var findProduct = await _Respository.GetByIdAsync(id);

            if(findProduct == null)
                return null;

            return ProductResponse.FromEntity(findProduct);
        }
    }
}