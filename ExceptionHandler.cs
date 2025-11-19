using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductInventoryManagement
{
    public class ExceptionHandler : ApplicationException
    {
        public ExceptionHandler() : base()
        {
        }
        public ExceptionHandler(string message) : base(message)
        {
        }
        public ExceptionHandler(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
