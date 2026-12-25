using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Supplier.Storage.Decorators
{
    internal class SupplierStorageDecoratorFilterFile : SupplierStorageDecorator
    {
        public string? Id { get; init; }
        public string? Inn { get; init; }
        public string? Name { get; init; }
        public string? Address { get; init; }
        public string? Email { get; init; }
        public string? Phone { get; init; }
        public string? OrderBy { get; init; }
        public bool? Reverse { get; init; }

        public SupplierStorageDecoratorFilterFile(ISupplierStorage storage)
        {
            this.storage = storage;
        }

        public override Supplier[] GetN(int ind, int count)
        {
            List<Supplier> resSuppliers = new List<Supplier>();

            foreach (Supplier supplier in storage.GetAll())
                if (CheckSupplier(supplier))
                    resSuppliers.Add(supplier);

            switch (OrderBy?.ToLower() ?? "id")
            {
                case "id":
                    resSuppliers.Sort((a, b) => string.Compare(a.Id, b.Id));
                    break;
                case "inn":
                    resSuppliers.Sort((a, b) => string.Compare(a.Inn, b.Inn));
                    break;
                case "name":
                    resSuppliers.Sort((a, b) => string.Compare(a.Name, b.Name));
                    break;
                case "address":
                    resSuppliers.Sort((a, b) => string.Compare(a.Address, b.Address));
                    break;
                case "email":
                    resSuppliers.Sort((a, b) => string.Compare(a.Email, b.Email));
                    break;
                case "phone":
                    resSuppliers.Sort((a, b) => string.Compare(a.Phone, b.Phone));
                    break;
                default:
                    throw new ArgumentException("Invalid sorting field");
            }

            if (Reverse == true)
                resSuppliers.Reverse();

            return resSuppliers.Skip(ind * count).Take(count).ToArray();
        }

        private bool CheckSupplier(Supplier supplier)
        {
            if (Id is not null)
                if (supplier.Id != Id)
                    return false;
            if (Inn is not null)
                if (supplier.Inn != Inn)
                    return false;
            if (Name is not null)
                if (supplier.Name != Name)
                    return false;
            if (Address is not null)
                if (supplier.Address != Address)
                    return false;
            if (Email is not null)
                if (supplier.Email != Email)
                    return false;
            if (Phone is not null)
                if (supplier.Phone != Phone)
                    return false;

            return true;
        }
    }
}
