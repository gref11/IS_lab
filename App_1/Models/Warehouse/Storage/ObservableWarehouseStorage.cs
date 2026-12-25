using App_1.Models.Warehouse.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Warehouse.Storage
{
    internal class ObservableWarehouseStorage : IWarehouseStorage
    {
        private readonly IWarehouseStorage _warehouseStorage;

        public event Action DataChanged;

        public ObservableWarehouseStorage(IWarehouseStorage warehouseStorage)
        {
            _warehouseStorage = warehouseStorage;
        }

        public string Add(Warehouse warehouse)
        {
            var result = _warehouseStorage.Add(warehouse);
            DataChanged?.Invoke();
            return result;
        }

        public int Count()
        {
            var result = _warehouseStorage.Count();
            return result;
        }

        public void Delete(string id)
        {
            _warehouseStorage.Delete(id);
            DataChanged?.Invoke();
        }

        public Warehouse[] GetAll()
        {
            var result = _warehouseStorage.GetAll();
            return result;
        }

        public Warehouse GetById(string id)
        {
            var result = _warehouseStorage.GetById(id);
            return result;
        }

        public Warehouse[] GetN(int ind, int count)
        {
            var result = _warehouseStorage.GetN(ind, count);
            return result;
        }

        public void Load()
        {
            _warehouseStorage.Save();
            DataChanged?.Invoke();
        }

        public void Save()
        {
            _warehouseStorage.Save();
        }

        public void Update(string id, Warehouse warehouse)
        {
            _warehouseStorage.Update(id, warehouse);
            DataChanged?.Invoke();
        }
    }
}
