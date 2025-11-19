using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProductInventoryManagement
{
    public interface ICategory
    {
        List<Category> GetAllcategories();
    }
}
