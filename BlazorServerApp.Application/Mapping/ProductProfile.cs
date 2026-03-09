using AutoMapper;
using BlazorServerApp.Application.DTOs.Products;
using BlazorServerApp.Domain.Entities;

namespace BlazorServerApp.Application.Mapping
{

    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductUpsertRequest>().ReverseMap();
            CreateMap<Product, ProductDto>().ReverseMap();

        }
    }

}
