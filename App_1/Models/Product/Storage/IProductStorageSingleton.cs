using App_1.Models.Product.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Product.Storage
{
    internal interface IProductStorageSingleton
    {
        public static abstract IProductStorage GetStorage(string filename);
    }
}
