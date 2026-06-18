namespace WarehouseManagement.API.DTOs.Product
{
    public class ResultProductDto
    {
        public Guid Id { get; set; }

        public Guid CompanyId { get; set; }

        public string Name { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public int CurrentStockCount { get; set; }

        public string Category { get; set; } = string.Empty;
    }
}
