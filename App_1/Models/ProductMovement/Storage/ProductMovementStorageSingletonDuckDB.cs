using App_1.Models.ProductMovement.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.ProductMovement.Storage
{
    internal class ProductMovementStorageSingletonDuckDB : IProductMovementStorageSingleton
    {
        private static Dictionary<string, IProductMovementStorage> Storages = new Dictionary<string, IProductMovementStorage>();

        public static IProductMovementStorage GetStorage(string filesupplierId)
        {
            if (Storages.ContainsKey(filesupplierId))
                return Storages[filesupplierId];

            Storages[filesupplierId] = new ProductMovementStorageDuckDB(filesupplierId);
            return Storages[filesupplierId];
        }
    }
}
