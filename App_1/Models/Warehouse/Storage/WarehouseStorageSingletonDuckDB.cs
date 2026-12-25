using App_1.Models.Warehouse.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Warehouse.Storage
{
    internal class WarehouseStorageSingletonDuckDB
    {
        private static Dictionary<string, IWarehouseStorage> Storages = new Dictionary<string, IWarehouseStorage>();

        public static IWarehouseStorage GetStorage(string filename)
        {
            if (Storages.ContainsKey(filename))
                return Storages[filename];

            Storages[filename] = new WarehouseStorageDuckDB(filename);
            return Storages[filename];
        }
    }
}
