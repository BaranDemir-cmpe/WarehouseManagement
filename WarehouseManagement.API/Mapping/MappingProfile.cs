using AutoMapper;
using Warehouse.Entity.Models;
using WarehouseManagement.API.DTOs.Product;
using WarehouseManagement.API.DTOs.StockMovement;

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

            CreateMap<StockMovement, ResultStockMovementDto>().ReverseMap();
            CreateMap<StockMovement, CreateStockMovementDto>().ReverseMap();
            CreateMap<StockMovement, DeleteStockMovementDto>().ReverseMap();
        }
    }
}
