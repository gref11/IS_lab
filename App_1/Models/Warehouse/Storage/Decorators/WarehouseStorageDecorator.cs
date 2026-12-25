using App_1.Models.Warehouse.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Warehouse.Storage.Decorators
{
    internal class WarehouseStorageDecorator : IWarehouseStorage
    {
        protected IWarehouseStorage storage;

        public virtual string Add(Warehouse warehouse)
        {
            return storage.Add(warehouse);
        }

        public virtual int Count()
        {
            return storage.Count();
        }

        public virtual void Delete(string id)
        {
            storage.Delete(id);
        }

        public virtual Warehouse[] GetAll()
        {
            return storage.GetAll();
        }

        public virtual Warehouse GetById(string id)
        {
            return storage.GetById(id);
        }

        public virtual Warehouse[] GetN(int ind, int count)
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

        public virtual void Update(string id, Warehouse warehouse)
        {
            storage.Update(id, warehouse);
        }
    }
}
