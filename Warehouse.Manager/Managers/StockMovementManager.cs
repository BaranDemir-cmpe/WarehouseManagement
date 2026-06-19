using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.Entity.Models;
using Warehouse.Manager.CustomExceptions;
using Warehouse.Manager.ManagerInterfaces;
using Warehouse.Repository.Interfaces;

namespace Warehouse.Manager.Managers
{
    public class StockMovementManager : IStockMovementManager
    {

        private readonly IStockMovementRepository _stockMovementRepository;
        private readonly IProductManager _productManager;
        private readonly IUnitOfWork _unitOfWork;

        public StockMovementManager(IStockMovementRepository stockMovementRepository, IProductManager productManager, IUnitOfWork unitOfWork)
        {
            _stockMovementRepository = stockMovementRepository;
            _productManager = productManager;
            _unitOfWork = unitOfWork;
        }

        public async Task CreateStockMovementAsync(StockMovement stockMovement)
        {
            stockMovement.Id = Guid.NewGuid();

            var product = await _productManager.GetProductByIdAsync(stockMovement.ProductId, stockMovement.CompanyId);

            if (product!.CompanyId != stockMovement.CompanyId)
            {
                throw new UnauthorizedAccessException("Product does not belong to the specified company.");
            }

            if (stockMovement.Quantity <= 0)
            {
                throw new InvalidOperationException("Quantity must be greater than zero.");
            }

            if (stockMovement.MovementType == MovementType.In)
            {
                product!.CurrentStockCount += stockMovement.Quantity;
            }
            else if (stockMovement.MovementType == MovementType.Out)
            {
                if (product!.CurrentStockCount < stockMovement.Quantity)
                {
                    throw new InvalidOperationException("Not enough stock available for this movement.");
                }
                product.CurrentStockCount -= stockMovement.Quantity;
            }

            await _stockMovementRepository.CreateStockMovementAsync(stockMovement);
            await _productManager.UpdateProductAsync(product!);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteStockMovement(StockMovement stockMovement)
        {
            if (stockMovement.IsDeleted)
            {
                throw new InvalidOperationException("Stock movement is already deleted.");
            }

            var existingStockMovement = await _stockMovementRepository.GetStockMovementByIdAsync(stockMovement.Id) ??
                throw new StockMovementNotFoundException("Stock movement not found.");

            if (existingStockMovement.CompanyId != stockMovement.CompanyId)
            {
                throw new UnauthorizedAccessException("Access denied");
            }

            _stockMovementRepository.DeleteStockMovement(existingStockMovement);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<StockMovement?> GetStockMovementByIdAsync(Guid id, Guid companyId)
        {   
            var stockMovement = await _stockMovementRepository.GetStockMovementByIdAsync(id) ??
                throw new StockMovementNotFoundException("Stock movement not found.");

            if (stockMovement.CompanyId != companyId)
            {
                throw new UnauthorizedAccessException("Access denied");
            }

            return stockMovement;
        }

        public async Task<IEnumerable<StockMovement>> GetStockMovementsByCompanyIdAsync(Guid companyId)
        {   
            return await _stockMovementRepository.GetStockMovementsByCompanyIdAsync(companyId);
        }
    }
}
