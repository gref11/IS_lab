using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Supplier.Storage
{
    internal class ObservableSupplierStorage : IObservableSupplierStorage
    {
        private readonly ISupplierStorage _supplierStorage;

        public event Action DataChanged;

        public ObservableSupplierStorage(ISupplierStorage supplierStorage)
        {
            _supplierStorage = supplierStorage;
        }

        public string Add(Supplier supplier)
        {
            var result = _supplierStorage.Add(supplier);
            DataChanged?.Invoke();
            return result;
        }

        public int Count()
        {
            var result = _supplierStorage.Count();
            return result;
        }

        public void Delete(string id)
        {
            _supplierStorage.Delete(id);
            DataChanged?.Invoke();
        }

        public Supplier[] GetAll()
        {
            var result = _supplierStorage.GetAll();
            return result;
        }

        public Supplier GetById(string id)
        {
            var result = _supplierStorage.GetById(id);
            return result;
        }

        public Supplier[] GetN(int ind, int count)
        {
            var result = _supplierStorage.GetN(ind, count);
            return result;
        }

        public void Load()
        {
            _supplierStorage.Save(); 
            DataChanged?.Invoke();
        }

        public void Save()
        {
            _supplierStorage.Save();
        }

        public void Update(string id, Supplier supplier)
        {
            _supplierStorage.Update(id, supplier);
            DataChanged?.Invoke();
        }
    }
}
