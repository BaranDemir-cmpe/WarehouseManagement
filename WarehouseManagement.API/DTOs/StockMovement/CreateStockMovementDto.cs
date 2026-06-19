using Warehouse.Entity.Models;

namespace WarehouseManagement.API.DTOs.StockMovement
{
    public class CreateStockMovementDto
    {
        public Guid ProductId { get; set; }

        public Guid CompanyId { get; set; }

        public MovementType MovementType { get; set; }

        public int Quantity { get; set; }

        public string? Note { get; set; }
    }
}
