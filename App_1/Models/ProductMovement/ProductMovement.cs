using App_1.Models.Warehouse;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace App_1.Models.ProductMovement
{
    internal class ProductMovement
    {
        string id;
        string productId;
        string supplierId;
        string warehouseId;
        DateTime movementDate;
        double amount;

        public ProductMovement(string id, string productId, string supplierId, string warehouseId, DateTime movementDate, double amount)
        {
            Id = id;
            ProductId = productId;
            SupplierId = supplierId;
            WarehouseId = warehouseId;
            MovementDate = movementDate;
            Amount = amount;
        }

        public ProductMovement(ProductMovement other, string id)
        {
            Id = id;
            ProductId = other.ProductId;
            SupplierId = other.SupplierId;
            WarehouseId = other.warehouseId;
            MovementDate = other.movementDate;
            Amount = other.Amount;
        }

        public ProductMovement() { }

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

        public string ProductId
        {
            get { return productId; }
            set
            {
                if (ValidateProductId(value))
                    productId = value;
                else
                    throw GetInvalidFieldException("productId");
            }
        }

        public string SupplierId
        {
            get { return supplierId; }
            set
            {
                if (ValidateSupplierId(value))
                    supplierId = value;
                else
                    throw GetInvalidFieldException("supplierId");
            }
        }

        public string WarehouseId
        {
            get { return warehouseId; }
            set
            {
                if (ValidateWarehouseId(value))
                    warehouseId = value;
                else
                    throw GetInvalidFieldException("warehouseId");
            }
        }

        public DateTime MovementDate
        {
            get { return movementDate; }
            set
            {
                if (ValidateMovementDate(value))
                    movementDate = value;
                else
                    throw GetInvalidFieldException("movementDate");
            }
        }

        public double Amount
        {
            get { return amount; }
            set
            {
                if (ValidateAmount(value))
                    amount = value;
                else
                    throw GetInvalidFieldException("amount");
            }
        }

        static Exception GetInvalidFieldException(string fieldSupplierId)
        {
            return new ArgumentException("Invalid productMovement " + fieldSupplierId);
        }

        static bool ValidateId(string id)
        {
            string pattern = @"^[0-9]{1,}$";
            Regex rg = new Regex(pattern);

            if (rg.IsMatch(id))
                return true;

            return false;
        }

        static bool ValidateProductId(string productId)
        {
            string pattern = @"^[0-9]{1,}$";
            Regex rg = new Regex(pattern);

            if (rg.IsMatch(productId))
                return true;

            return false;
        }

        static bool ValidateSupplierId(string supplierId)
        {
            string pattern = @"^[0-9]{1,}$";
            Regex rg = new Regex(pattern);

            if (rg.IsMatch(supplierId))
                return true;

            return false;
        }

        static bool ValidateWarehouseId(string warehouseId)
        {
            string pattern = @"^[0-9]{1,}$";
            Regex rg = new Regex(pattern);

            if (rg.IsMatch(warehouseId))
                return true;

            return false;
        }

        static bool ValidateMovementDate(DateTime movementDate)
        {
            DateTime nowDate = DateTime.Now;

            if (DateTime.Compare(movementDate, nowDate) <= 0)
                return true;

            return false;
        }

        static bool ValidateAmount(double amount)
        {
            if (amount > 0)
                return true;

            return false;
        }

        public override string ToString()
        {
            return string.Format("ProductMovement object -- id: {0}; productId: {1}; supplierId: {2}; warehouseId: {3}; movementDate: {4}; amount: {5}\n", id, productId, supplierId, warehouseId, Convert.ToString(movementDate), amount);
        }

        public string ToShortString()
        {
            return string.Format("ProductMovement object -- id: {0}; productId: {1}; supplierId: {2};", id, productId, supplierId);
        }

        public override bool Equals(object? obj)
        {
            if (obj is not ProductMovement sup)
                return false;

            if (id != sup.id)
                return false;
            return true;
        }
    }
}
