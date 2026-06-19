using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.Entity.Models;

namespace Warehouse.Manager.ManagerInterfaces
{
    public interface IStockMovementManager
    {
        Task<IEnumerable<StockMovement>> GetStockMovementsByCompanyIdAsync(Guid companyId);
        Task<StockMovement?> GetStockMovementByIdAsync(Guid id, Guid companyId);
        Task CreateStockMovementAsync(StockMovement stockMovement);
        Task DeleteStockMovement(StockMovement stockMovement);
    }
}
