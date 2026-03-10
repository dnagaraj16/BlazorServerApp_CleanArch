using BlazorServerApp.Application.DTOs.Products;
using BlazorServerApp.Domain.Entities;

namespace BlazorServerApp.Application.Abstractions.Auth
{
    public interface IProductService
    {
        Task<List<ProductDto>> GetAllAsync(CancellationToken ct);
        Task<ProductDto?> GetByIdAsync(int id);
        Task<int> AddAsync(ProductDto product);
        Task UpdateAsync(ProductDto product);
    }
}
