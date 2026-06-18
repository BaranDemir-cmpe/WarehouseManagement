using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.Entity.Models;
using Warehouse.Manager.Query;

namespace Warehouse.Manager.ManagerInterfaces
{
    public interface IProductManager
    {
        Task<IEnumerable<Product>> GetProductsByCompanyIdAsync(Guid companyId, ProductQuery query);

        Task<Product?> GetProductByIdAsync(Guid id, Guid companyId);

        Task CreateProductAsync(Product product);

        Task UpdateProductAsync(Product product);

        Task DeleteProductAsync(Guid id, Guid companyId);
    }
}
