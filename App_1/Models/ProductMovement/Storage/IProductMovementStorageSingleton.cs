using App_1.Models.ProductMovement.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.ProductMovement.Storage
{
    internal interface IProductMovementStorageSingleton
    {
        public static abstract IProductMovementStorage GetStorage(string filesupplierId);
    }
}
