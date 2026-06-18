namespace WarehouseManagement.API.DTOs.Product
{
    public class CreateProductDto
    {
        public Guid CompanyId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string Category { get; set; } = string.Empty;

        public int CurrentStockCount { get; set; }
    }
}
