using App_1.Models.Warehouse.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Warehouse.Storage.Decorators
{
    internal class WarehouseStorageDecoratorFilter : WarehouseStorageDecorator
    {
        public string? Id { get; init; }
        public string? Address { get; init; }
        public string? Name { get; init; }
        public double? Price { get; init; }
        public string? OrderBy { get; init; }
        public bool? Reverse { get; init; }

        public WarehouseStorageDecoratorFilter(IWarehouseStorage storage)
        {
            this.storage = storage;
        }

        public override Warehouse[] GetN(int ind, int count)
        {
            List<Warehouse> resWarehouses = new List<Warehouse>();

            foreach (Warehouse warehouse in storage.GetAll())
                if (CheckWarehouse(warehouse))
                    resWarehouses.Add(warehouse);

            switch (OrderBy?.ToLower() ?? "id")
            {
                case "id":
                    resWarehouses.Sort((a, b) => string.Compare(a.Id, b.Id));
                    break;
                case "address":
                    resWarehouses.Sort((a, b) => string.Compare(a.Address, b.Address));
                    break;
                case "name":
                    resWarehouses.Sort((a, b) => string.Compare(a.Name, b.Name));
                    break;
                default:
                    throw new ArgumentException("Invalid sorting field");
            }

            if (Reverse == true)
                resWarehouses.Reverse();

            return resWarehouses.Skip(ind * count).Take(count).ToArray();
        }

        private bool CheckWarehouse(Warehouse warehouse)
        {
            if (Id is not null)
                if (warehouse.Id != Id)
                    return false;
            if (Address is not null)
                if (warehouse.Address != Address)
                    return false;
            if (Name is not null)
                if (warehouse.Name != Name)
                    return false;

            return true;
        }
    }
}
