using App_1.Models.Warehouse.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Warehouse.Storage
{
    internal interface IWarehouseStorageSingleton
    {
        public static abstract IWarehouseStorage GetStorage(string filename);
    }
}
