using AutoMapper;
using Warehouse.Entity.Models;
using WarehouseManagement.API.DTOs.Product;

namespace WarehouseManagement.API.Mapping
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<Product, ResultProductDto>().ReverseMap();
            CreateMap<Product, CreateProductDto>().ReverseMap();
            CreateMap<Product, UpdateProductDto>().ReverseMap();
            CreateMap<Product, DeleteProductDto>().ReverseMap();
        }
    }
}
