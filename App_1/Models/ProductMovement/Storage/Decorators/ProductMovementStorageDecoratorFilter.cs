using App_1.Models.ProductMovement.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.ProductMovement.Storage.Decorators
{
    internal class ProductMovementStorageDecoratorFilter : ProductMovementStorageDecorator
    {
        public string? Id { get; init; }
        public string? ProductId { get; init; }
        public string? SupplierId { get; init; }
        public string? WarehouseId { get; init; }
        public DateTime? MovementDate { get; init; }
        public double? Amount { get; init; }
        public string? OrderBy { get; init; }
        public bool? Reverse { get; init; }

        public ProductMovementStorageDecoratorFilter(IProductMovementStorage storage)
        {
            this.storage = storage;
        }

        public override ProductMovement[] GetN(int ind, int count)
        {
            List<ProductMovement> resProductMovements = new List<ProductMovement>();

            foreach (ProductMovement productMovement in storage.GetAll())
                if (CheckProductMovement(productMovement))
                    resProductMovements.Add(productMovement);

            switch (OrderBy?.ToLower() ?? "id")
            {
                case "id":
                    resProductMovements.Sort((a, b) => string.Compare(a.Id, b.Id));
                    break;
                case "productid":
                    resProductMovements.Sort((a, b) => string.Compare(a.ProductId, b.ProductId));
                    break;
                case "supplierid":
                    resProductMovements.Sort((a, b) => string.Compare(a.SupplierId, b.SupplierId));
                    break;
                case "warehouseid":
                    resProductMovements.Sort((a, b) => string.Compare(a.WarehouseId, b.WarehouseId));
                    break;
                case "movementdate":
                    resProductMovements.Sort((a, b) => DateTime.Compare(a.MovementDate, b.MovementDate));
                    break;
                case "amount":
                    resProductMovements.Sort((a, b) => (int)((a.Amount - b.Amount) * 1000));
                    break;
                default:
                    throw new ArgumentException("Invalid sorting field");
            }

            if (Reverse == true)
                resProductMovements.Reverse();

            return resProductMovements.Skip(ind * count).Take(count).ToArray();
        }

        private bool CheckProductMovement(ProductMovement productMovement)
        {
            if (Id is not null)
                if (productMovement.Id != Id)
                    return false;
            if (ProductId is not null)
                if (productMovement.ProductId != ProductId)
                    return false;
            if (SupplierId is not null)
                if (productMovement.SupplierId != SupplierId)
                    return false;
            if (Amount is not null)
                if (productMovement.Amount != Amount)
                    return false;

            return true;
        }
    }
}
