using System.Runtime.CompilerServices;
using CleanArchitecture.Application.UseCases;
using CleanArchitecture.Application.UseCases.Dto;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.Api.Controllers
{
    [ApiController]
    [Route("api/product")]
    public class ProductController : ControllerBase
    {
        private readonly ProductUseCase _productUseCase;

        public ProductController(ProductUseCase productUseCase)
        {
            _productUseCase = productUseCase;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(ProductRequest request)
        {
            var result = await _productUseCase.CreateAsync(request);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(Guid id, ProductRequest request)
        {
            var result = await _productUseCase.UpdateAsync(id, request);
            return result ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var result = await _productUseCase.RemoveAsync(id);
            return result ? NoContent(): NotFound();
        }

        [HttpGet]
        public async Task<IActionResult> GetAllProducts()
        {
            var result = await _productUseCase.GetAllProducts();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _productUseCase.GetProductById(id);
            return result != null ? Ok(result) : NotFound();
        }
    }
}