using BlazorServerApp.Application.DTOs.Products;
using BlazorServerApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorServerApp.Application.Abstractions.Persistence
{
    public interface IProductRepository
    {
        Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct);
        Task<Product?> GetByIdAsync(int id, CancellationToken ct);
        Task<int> InsertAsync(ProductDto product, CancellationToken ct);   // SP-based
        Task<bool> UpdateAsync(Product product, CancellationToken ct);  // SP-based
        Task<bool> DeleteAsync(int id, CancellationToken ct);           // SP-based
    }

}
