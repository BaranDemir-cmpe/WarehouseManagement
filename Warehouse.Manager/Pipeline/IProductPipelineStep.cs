using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.Entity.Models;
using Warehouse.Manager.Query;

namespace Warehouse.Manager.Pipeline
{
    public interface IProductPipelineStep
    {
        IQueryable<Product> Execute(IQueryable<Product> products, ProductQuery query);
    }
}
