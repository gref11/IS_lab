using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace App_1.Models.Warehouse
{
    internal class Warehouse
    {
        string id;
        string name;
        string address;

        public Warehouse(string id, string name, string address)
        {
            Id = id;
            Name = name;
            Address = address;
        }

        public Warehouse(Warehouse other, string id)
        {
            Id = id;
            Name = other.Name;
            Address = other.Address;
        }

        public Warehouse() { }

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

        public string Address
        {
            get { return address; }
            set
            {
                if (ValidateAddress(value))
                    address = value;
                else
                    throw GetInvalidFieldException("address");
            }
        }

        static Exception GetInvalidFieldException(string fieldName)
        {
            return new ArgumentException("Invalid warehouse " + fieldName);
        }

        static bool ValidateId(string id)
        {
            string pattern = @"^[0-9]{1,}$";
            Regex rg = new Regex(pattern);

            if (rg.IsMatch(id))
                return true;

            return false;
        }

        static bool ValidateName(string name)
        {
            string pattern = @"^[a-zA-Zа-яА-Я0-9\ .,\-]{3,}$";
            Regex rg = new Regex(pattern);

            if (rg.IsMatch(name))
                return true;

            return false;
        }

        static bool ValidateAddress(string address)
        {
            string pattern = @"^[А-Яа-яa-zA-Z0-9\.\,\-\ ]{3,}$";
            Regex rg = new Regex(pattern);

            if (rg.IsMatch(address))
                return true;

            return false;
        }

        public override string ToString()
        {
            return string.Format("Warehouse object -- id: {0}; name: {1}; address: {2}\n", id, name, address);
        }

        public string ToShortString()
        {
            return string.Format("Warehouse object -- id: {0}; name: {1};", id, name);
        }

        public override bool Equals(object? obj)
        {
            if (obj is not Warehouse sup)
                return false;

            if (address != sup.address)
                return false;
            return true;
        }
    }
}
