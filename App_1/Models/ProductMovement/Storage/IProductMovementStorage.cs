using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.ProductMovement.Storage
{
    internal interface IProductMovementStorage
    {
        public void Load();
        public void Save();

        public string Add(ProductMovement productMovement);
        public ProductMovement[] GetAll();
        public ProductMovement GetById(string id);
        public ProductMovement[] GetN(int ind, int count);
        public void Update(string id, ProductMovement productMovement);
        public void Delete(string id);

        //public void SortBySupplierId(bool reverse=false);
        public int Count();

        public double GetProductBalance(string productId, string warehouseId);
    }
}
