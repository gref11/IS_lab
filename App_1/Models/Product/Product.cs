using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace App_1.Models.Product
{
    internal class Product
    {
        string id;
        string sku;
        string name;
        double price;

        public Product(string id, string sku, string name, double price)
        {
            Id = id;
            Sku = sku;
            Name = name;
            Price = price;
        }

        public Product(Product other, string id)
        {
            Id = id;
            Sku = other.Sku;
            Name = other.Name;
            Price = other.Price;
        }

        public Product() { }

        public string Id
        {
            get { return id; }
            set
            {
                if (ValidateId(value))
                    id = value;
                else
                    throw GetInvalidFieldException("id");
            }
        }

        public string Sku
        {
            get { return sku; }
            set
            {
                if (ValidateSku(value))
                    sku = value;
                else
                    throw GetInvalidFieldException("sku");
            }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (ValidateName(value))
                    name = value;
                else
                    throw GetInvalidFieldException("name");
            }
        }

        public double Price
        {
            get { return price; }
            set
            {
                if (ValidatePrice(value))
                    price = value;
                else
                    throw GetInvalidFieldException("price");
            }
        }

        static Exception GetInvalidFieldException(string fieldName)
        {
            return new ArgumentException("Invalid product " + fieldName);
        }

        static bool ValidateId(string id)
        {
            string pattern = @"^[0-9]{1,}$";
            Regex rg = new Regex(pattern);

            if (rg.IsMatch(id))
                return true;

            return false;
        }

        static bool ValidateSku(string sku)
        {
            string pattern = @"^[A-Za-z0-9]{3,}$";
            Regex rg = new Regex(pattern);

            if (rg.IsMatch(sku))
                return true;

            return false;
        }

        static bool ValidateName(string name)
        {
            string pattern = @"^[a-zA-Z\ а-яА-Я.]{3,}$";
            Regex rg = new Regex(pattern);

            if (rg.IsMatch(name))
                return true;

            return false;
        }

        static bool ValidatePrice(double price)
        {
            if (price > 0)
                return true;

            return false;
        }

        public override string ToString()
        {
            return string.Format("Product object -- id: {0}; sku: {1}; name: {2}; price: {3}\n", id, sku, name, price);
        }

        public string ToShortString()
        {
            return string.Format("Supplier object -- id: {0}; sku: {1}; name: {2};", id, sku, name);
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Product sup)
                return false;

            if (sku != sup.sku)
                return false;
            return true;
        }
    }
}
