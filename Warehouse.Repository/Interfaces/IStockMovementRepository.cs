using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.Entity.Models;

namespace Warehouse.Repository.Interfaces
{
    public interface IStockMovementRepository
    {
        Task<IEnumerable<StockMovement>> GetStockMovementsByCompanyIdAsync(Guid companyId);

        Task<StockMovement?> GetStockMovementByIdAsync(Guid id);

        Task CreateStockMovementAsync(StockMovement stockMovement);

        void DeleteStockMovement(StockMovement stockMovement);
    }
}
