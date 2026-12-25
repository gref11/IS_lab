using App_1.Models.Product.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Product.Storage
{
    internal class ObservableProductStorage : IProductStorage
    {
        private readonly IProductStorage _productStorage;

        public event Action DataChanged;

        public ObservableProductStorage(IProductStorage productStorage)
        {
            _productStorage = productStorage;
        }

        public string Add(Product product)
        {
            var result = _productStorage.Add(product);
            DataChanged?.Invoke();
            return result;
        }

        public int Count()
        {
            var result = _productStorage.Count();
            return result;
        }

        public void Delete(string id)
        {
            _productStorage.Delete(id);
            DataChanged?.Invoke();
        }

        public Product[] GetAll()
        {
            var result = _productStorage.GetAll();
            return result;
        }

        public Product GetById(string id)
        {
            var result = _productStorage.GetById(id);
            return result;
        }

        public Product[] GetN(int ind, int count)
        {
            var result = _productStorage.GetN(ind, count);
            return result;
        }

        public void Load()
        {
            _productStorage.Save();
            DataChanged?.Invoke();
        }

        public void Save()
        {
            _productStorage.Save();
        }

        public void Update(string id, Product product)
        {
            _productStorage.Update(id, product);
            DataChanged?.Invoke();
        }
    }
}
