using AutoMapper;
using BlazorServerApp.Application.Abstractions.Auth;
using BlazorServerApp.Application.Abstractions.Persistence;
using BlazorServerApp.Application.DTOs.Products;

namespace BlazorServerApp.Application.Services
{
    public class ProductService (IProductRepository productRepository, IMapper mapper) : IProductService
    {
        //private readonly IProductRepository _productRepository;
        //public ProductService(IProductRepository productRepository)
        //{
        //    _productRepository = productRepository;
        //}
        async Task<int> IProductService.AddAsync(ProductDto product)
        {
            int productID = 0;
            productID= await productRepository.InsertAsync(product, CancellationToken.None);
            return productID;
        }

        async Task<List<ProductDto>> IProductService.GetAllAsync(CancellationToken ct)
        {

            var products = await productRepository.GetAllAsync(ct );
            //var products = await productRepository.GetAllAsync(ct );
            var productDtos = mapper.Map<List<ProductDto>>(products);
            return productDtos;

           // throw new NotImplementedException();
        }

        Task<ProductDto?> IProductService.GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }

        Task IProductService.UpdateAsync(ProductDto product)
        {
            throw new NotImplementedException();
        }
    }
}
