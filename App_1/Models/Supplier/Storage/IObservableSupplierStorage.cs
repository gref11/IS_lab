using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Supplier.Storage
{
    internal interface IObservableSupplierStorage : ISupplierStorage
    {
        public event Action DataChanged;
    }
}
