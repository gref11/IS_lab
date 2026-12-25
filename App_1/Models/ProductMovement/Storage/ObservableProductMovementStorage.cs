using App_1.Models.ProductMovement.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.ProductMovement.Storage
{
    internal class ObservableProductMovementStorage : IProductMovementStorage
    {
        private readonly IProductMovementStorage _productMovementStorage;

        public event Action DataChanged;

        public ObservableProductMovementStorage(IProductMovementStorage productMovementStorage)
        {
            _productMovementStorage = productMovementStorage;
        }

        public string Add(ProductMovement productMovement)
        {
            var result = _productMovementStorage.Add(productMovement);
            DataChanged?.Invoke();
            return result;
        }

        public int Count()
        {
            var result = _productMovementStorage.Count();
            return result;
        }

        public void Delete(string id)
        {
            _productMovementStorage.Delete(id);
            DataChanged?.Invoke();
        }

        public ProductMovement[] GetAll()
        {
            var result = _productMovementStorage.GetAll();
            return result;
        }

        public ProductMovement GetById(string id)
        {
            var result = _productMovementStorage.GetById(id);
            return result;
        }

        public ProductMovement[] GetN(int ind, int count)
        {
            var result = _productMovementStorage.GetN(ind, count);
            return result;
        }

        public void Load()
        {
            _productMovementStorage.Save();
            DataChanged?.Invoke();
        }

        public void Save()
        {
            _productMovementStorage.Save();
        }

        public void Update(string id, ProductMovement productMovement)
        {
            _productMovementStorage.Update(id, productMovement);
            DataChanged?.Invoke();
        }

        public double GetProductBalance(string productId, string warehouseId)
        {
            var result = _productMovementStorage.GetProductBalance(productId, warehouseId);
            return result;
        }
    }
}
