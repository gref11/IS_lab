using App_1.Models.Product.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Product.Storage.Decorators
{
    internal class ProductStorageDecorator : IProductStorage
    {
        protected IProductStorage storage;

        public virtual string Add(Product product)
        {
            return storage.Add(product);
        }

        public virtual int Count()
        {
            return storage.Count();
        }

        public virtual void Delete(string id)
        {
            storage.Delete(id);
        }

        public virtual Product[] GetAll()
        {
            return storage.GetAll();
        }

        public virtual Product GetById(string id)
        {
            return storage.GetById(id);
        }

        public virtual Product[] GetN(int ind, int count)
        {
            return storage.GetN(ind, count);
        }

        public virtual void Load()
        {
            storage.Load();
        }

        public virtual void Save()
        {
            storage.Save();
        }

        public virtual void Update(string id, Product product)
        {
            storage.Update(id, product);
        }
    }
}
