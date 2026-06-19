using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.Entity.Context;
using Warehouse.Entity.Models;
using Warehouse.Repository.Interfaces;

namespace Warehouse.Repository.Repositories
{
    public class StockMovementRepository : IStockMovementRepository
    {
        private readonly AppDbContext _context;

        public StockMovementRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task CreateStockMovementAsync(StockMovement stockMovement)
        {
            await _context.StockMovements.AddAsync(stockMovement);
        }

        public void DeleteStockMovement(StockMovement stockMovement)
        {
            stockMovement.IsDeleted = true;
        }

        public async Task<StockMovement?> GetStockMovementByIdAsync(Guid id)
        {
            return await _context.StockMovements
                .FirstOrDefaultAsync(sm => sm.Id == id && !sm.IsDeleted);
        }

        public async Task<IEnumerable<StockMovement>> GetStockMovementsByCompanyIdAsync(Guid companyId)
        {
            return await _context.StockMovements.Where(sm => sm.CompanyId == companyId && !sm.IsDeleted)
                .ToListAsync();
        }
    }
}
