using AutoMapper;
using BlazorServerApp.Application.Abstractions.Auth;
using BlazorServerApp.Application.Abstractions.Persistence;
using BlazorServerApp.Application.DTOs.Products;
using System.Data.Common;
using System.Data;
using System.Xml.Linq;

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



            //var newId = new SqlParameter("@NewId", SqlDbType.Int)
            //{
            //    Direction = ParameterDirection.Output
            //};

            //var status = new SqlParameter("@StatusCode", SqlDbType.Int)
            //{
            //    Direction = ParameterDirection.Output
            //};
            //var (rows, output) = await sp.ExecWithOutputAsync(
            //    $"EXEC dbo.usp_User_Insert @Name={name}, @Email={email}, @NewId={newId} OUT, @StatusCode={status} OUT",
            //    new DbParameter[] { newId, status },
            //    ct);

            //int createdId = (int)output["@NewId"]!;
            //int statusCode = (int)output["@StatusCode"]!;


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
            // var rows = await sp.QueryAsync<UserSummaryRow>(     $"EXEC dbo.usp_User_Summary @Status={status}",     ct);
            //SELECT + OUTPUT together(result rows + overall count / status)

            //var overallCount = new SqlParameter("@OverallCount", SqlDbType.Int)
            //{
            //    Direction = ParameterDirection.Output
            //};
            //var top = new SqlParameter("@Top", SqlDbType.Int) { Value = 10 };

            //var (rows, output) = await sp.QueryWithOutputAsync<TopCustomerId>(
            //    "EXEC dbo.SP_GET_TOP_IDS @Top, @OverallCount OUTPUT",
            //    new DbParameter[] { top, overallCount },
            //    ct);

            //var count = (int)output["@OverallCount"]!;

            throw new NotImplementedException();
        }

        Task IProductService.UpdateAsync(ProductDto product)
        {
            //var rows = await sp.UpdateAsync($"EXEC dbo.usp_User_Update @Id={id}, @Email={email}", ct);
            //var users = await sp.QueryAsync<User>($"EXEC dbo.usp_User_ListByStatus @Status={status}",  ct);
            throw new NotImplementedException();
        }
    }
}
