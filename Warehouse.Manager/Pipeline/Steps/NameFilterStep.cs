using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.Entity.Models;
using Warehouse.Manager.Query;

namespace Warehouse.Manager.Pipeline.Steps
{
    public class NameFilterStep : IProductPipelineStep
    {
        public IQueryable<Product> Execute(IQueryable<Product> products, ProductQuery query)
        {
            if (!string.IsNullOrWhiteSpace(query.Name))
            {
                products = products.Where(p => p.Name.Contains(query.Name));
            }

            return products;
        }
    }
}
