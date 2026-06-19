using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.Entity.Models;
using Warehouse.Manager.CustomExceptions;
using Warehouse.Manager.ManagerInterfaces;
using Warehouse.Manager.Pipeline;
using Warehouse.Manager.Query;
using Warehouse.Repository.Interfaces;

namespace Warehouse.Manager.Managers
{
    public class ProductManager : IProductManager
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ProductPipeline _productPipeline;

        public ProductManager(IProductRepository productRepository, IUnitOfWork unitOfWork, ProductPipeline productPipeline)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
            _productPipeline = productPipeline;
        }
        public async Task CreateProductAsync(Product product)
        {
            ThrowIfProductIsNull(product);

            product.Id = Guid.NewGuid();
            await _productRepository.CreateProductAsync(product);
            await _unitOfWork.SaveChangesAsync();

        }

        public async Task DeleteProductAsync(Guid id, Guid companyId)
        {
            CheckProductId(id);
            var existingProduct = await _productRepository.GetProductByIdAsync(id) ??
                throw new ProductNotFoundException($"Product with ID {id} not found.");

            if (existingProduct.CompanyId != companyId)
            {
                throw new UnauthorizedAccessException($"Access denied for product with ID {id}.");
            }

            _productRepository.DeleteProduct(existingProduct);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<Product?> GetProductByIdAsync(Guid id, Guid companyId)
        {
            CheckProductId(id);

            var product = await _productRepository.GetProductByIdAsync(id)
                ?? throw new ProductNotFoundException($"Product with ID {id} not found.");

            if (product.CompanyId != companyId)
            {
                throw new UnauthorizedAccessException($"Access denied for product with ID {id}.");
            }

            return product;
        }

        

        public async Task<IEnumerable<Product>> GetProductsByCompanyIdAsync(Guid companyId, ProductQuery query)
        {   
            query.PageSize =  query.PageSize <=0 ? 10 : query.PageSize;
            query.Page = query.Page <= 0 ? 1 : query.Page;
            var productsQuery = _productRepository.GetProductsQueryable().Where(p => p.CompanyId == companyId);
            productsQuery = _productPipeline.Execute(productsQuery, query);

            var pagedProducts = productsQuery
                .Skip((query.Page - 1) * query.PageSize)
                .Take(query.PageSize);

            var products = await pagedProducts.ToListAsync();
            return products;
        }

        public async Task UpdateProductAsync(Product product)
        {
            CheckProductId(product.Id);
            ThrowIfProductIsNull(product);

            var existingProduct = await _productRepository.GetProductByIdAsync(product.Id) ??
                throw new ProductNotFoundException($"Product with ID {product.Id} not found.");

            if (existingProduct.CompanyId != product.CompanyId)
            {
                throw new UnauthorizedAccessException($"Access denied for product with ID {product.Id}.");
            }

            existingProduct.Name = product.Name;
            existingProduct.Description = product.Description;
            existingProduct.Price = product.Price;
            existingProduct.Category = product.Category;
            existingProduct.CurrentStockCount = product.CurrentStockCount;


            _productRepository.UpdateProduct(existingProduct);
            await _unitOfWork.SaveChangesAsync();
        }

        private static void ThrowIfProductIsNull(Product product)
        {
            ArgumentNullException.ThrowIfNull(product);
        }

        private static void CheckProductId(Guid id)
        {
            if (id == Guid.Empty)
            {
                throw new ArgumentException("Product ID cannot be empty.");
            }
        }
    }
}
