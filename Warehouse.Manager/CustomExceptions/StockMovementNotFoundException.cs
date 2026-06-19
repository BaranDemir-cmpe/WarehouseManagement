using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse.Manager.CustomExceptions
{
    public class StockMovementNotFoundException : Exception
    {
        public StockMovementNotFoundException() : base()
        {
        }

        public StockMovementNotFoundException(string message) : base(message)
        {
        }
    }
}
