using App_1.Models.Product.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Product.Storage.Decorators
{
    internal class ProductStorageDecoratorFilter : ProductStorageDecorator
    {
        public string? Id { get; init; }
        public string? Sku { get; init; }
        public string? Name { get; init; }
        public double? Price { get; init; }
        public string? OrderBy { get; init; }
        public bool? Reverse { get; init; }

        public ProductStorageDecoratorFilter(IProductStorage storage)
        {
            this.storage = storage;
        }

        public override Product[] GetN(int ind, int count)
        {
            List<Product> resProducts = new List<Product>();

            foreach (Product product in storage.GetAll())
                if (CheckProduct(product))
                    resProducts.Add(product);

            switch (OrderBy?.ToLower() ?? "id")
            {
                case "id":
                    resProducts.Sort((a, b) => string.Compare(a.Id, b.Id));
                    break;
                case "sku":
                    resProducts.Sort((a, b) => string.Compare(a.Sku, b.Sku));
                    break;
                case "name":
                    resProducts.Sort((a, b) => string.Compare(a.Name, b.Name));
                    break;
                case "price":
                    resProducts.Sort((a, b) => (int)((a.Price - b.Price) * 100));
                    break;
                default:
                    throw new ArgumentException("Invalid sorting field");
            }

            if (Reverse == true)
                resProducts.Reverse();

            return resProducts.Skip(ind * count).Take(count).ToArray();
        }

        private bool CheckProduct(Product product)
        {
            if (Id is not null)
                if (product.Id != Id)
                    return false;
            if (Sku is not null)
                if (product.Sku != Sku)
                    return false;
            if (Name is not null)
                if (product.Name != Name)
                    return false;
            if (Price is not null)
                if (product.Price != Price)
                    return false;

            return true;
        }
    }
}
