using App_1.Models.Product.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Product.Storage
{
    internal class ProductStorageSingletonDuckDB : IProductStorageSingleton
    {
        private static Dictionary<string, IProductStorage> Storages = new Dictionary<string, IProductStorage>();

        public static IProductStorage GetStorage(string filename)
        {
            if (Storages.ContainsKey(filename))
                return Storages[filename];

            Storages[filename] = new ProductStorageDuckDB(filename);
            return Storages[filename];
        }
    }
}
