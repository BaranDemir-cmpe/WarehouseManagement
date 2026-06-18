using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.Entity.Models;

namespace Warehouse.Repository.Interfaces
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetProductsByCompanyIdAsync(Guid companyId);

        Task<Product?> GetProductByIdAsync(Guid id);

        Task CreateProductAsync(Product product);

        void UpdateProduct(Product product);

        void DeleteProduct(Product product);

        IQueryable<Product> GetProductsQueryable();
    }
}
