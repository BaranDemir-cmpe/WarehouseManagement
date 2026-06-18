using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.Entity.Models;
using Warehouse.Manager.Query;

namespace Warehouse.Manager.Pipeline
{
    public class ProductPipeline
    {
        private readonly IEnumerable<IProductPipelineStep> _steps;

        public ProductPipeline(IEnumerable<IProductPipelineStep> steps)
        {
            _steps = steps;
        }

        public IQueryable<Product> Execute(IQueryable<Product> products, ProductQuery query)
        {
            foreach (var step in _steps)
            {
                products = step.Execute(products, query);
            }
            return products;
        }
    }
}
