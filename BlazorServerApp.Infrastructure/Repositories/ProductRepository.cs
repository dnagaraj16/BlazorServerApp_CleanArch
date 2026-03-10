using BlazorServerApp.Application.Abstractions.Persistence;
using BlazorServerApp.Application.DTOs.Products;
using BlazorServerApp.Domain.Entities;
using BlazorServerApp.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlazorServerApp.Infrastructure.Repositories
{
    //dbo.sp_Product_List
    //dbo.sp_Product_GetById @Id
    //dbo.sp_Product_Insert @Code, @Name, @Price, @IsActive
    //dbo.sp_Product_Update @Id, @Code, @Name, @Price, @IsActive
    //dbo.sp_Product_Delete @Id

    public class ProductRepository : IProductRepository
    {
        private readonly AppDbContext _db;
        private readonly SpExecutor _sp;

        public ProductRepository(AppDbContext db, SpExecutor sp)
        {
            _db = db;
            _sp = sp;
        }

        public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct)
        {
            // Stored procedure returning rows mapped to Product
            var list = await _db.Products
                .FromSqlInterpolated($"EXEC dbo.sp_Product_List")
                .AsNoTracking()
                .ToListAsync(ct);

            return list;
        }

        public async Task<Product?> GetByIdAsync(int id, CancellationToken ct)
        {
            var rows = await _db.Products
                .FromSqlInterpolated($"EXEC dbo.sp_Product_GetById @Id={id}")
                .AsNoTracking()
                .ToListAsync(ct);

            return rows.FirstOrDefault();
        }

        public async Task<int> InsertAsync(ProductDto product, CancellationToken ct)
        {
            // returns rows affected (or adapt to OUTPUT param if you need new Id)
            return await _sp.ExecAsync(
                $"EXEC dbo.sp_Product_Insert @Code={product.Code}, @Name={product.Name}, @Price={product.Price}, @IsActive={product.IsActive}",
                ct);
        }

        public async Task<bool> UpdateAsync(Product product, CancellationToken ct)
        {
            var affected = await _sp.ExecAsync(
                $"EXEC dbo.sp_Product_Update @Id={product.Id}, @Code={product.Code}, @Name={product.Name}, @Price={product.Price}, @IsActive={product.IsActive}",
                ct);

            return affected > 0;
        }

        public async Task<bool> DeleteAsync(int id, CancellationToken ct)
        {
            var affected = await _sp.ExecAsync($"EXEC dbo.sp_Product_Delete @Id={id}", ct);
            return affected > 0;
        }
    }

}
