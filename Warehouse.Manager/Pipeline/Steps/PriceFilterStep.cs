using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.Entity.Models;
using Warehouse.Manager.Query;

namespace Warehouse.Manager.Pipeline.Steps
{
    public class PriceFilterStep : IProductPipelineStep
    {
        public IQueryable<Product> Execute(IQueryable<Product> products, ProductQuery query)
        {
            if(query.MinPrice.HasValue)
            {
                products = products.Where(p => p.Price >= query.MinPrice.Value);
            }

            if(query.MaxPrice.HasValue)
            {
                products = products.Where(p => p.Price <= query.MaxPrice.Value);
            }

            return products;
        }
    }
}
