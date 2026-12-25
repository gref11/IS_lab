using App_1.Models.ProductMovement.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.ProductMovement.Storage.Decorators
{
    internal class ProductMovementStorageDecorator : IProductMovementStorage
    {
        protected IProductMovementStorage storage;

        public virtual string Add(ProductMovement productMovement)
        {
            return storage.Add(productMovement);
        }

        public virtual int Count()
        {
            return storage.Count();
        }

        public virtual void Delete(string id)
        {
            storage.Delete(id);
        }

        public virtual ProductMovement[] GetAll()
        {
            return storage.GetAll();
        }

        public virtual ProductMovement GetById(string id)
        {
            return storage.GetById(id);
        }

        public virtual ProductMovement[] GetN(int ind, int count)
        {
            return storage.GetN(ind, count);
        }

        public double GetProductBalance(string productId, string warehouseId)
        {
            return storage.GetProductBalance(productId, warehouseId);
        }

        public virtual void Load()
        {
            storage.Load();
        }

        public virtual void Save()
        {
            storage.Save();
        }

        public virtual void Update(string id, ProductMovement productMovement)
        {
            storage.Update(id, productMovement);
        }
    }
}
