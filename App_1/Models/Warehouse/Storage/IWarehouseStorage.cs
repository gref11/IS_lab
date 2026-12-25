using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Warehouse.Storage
{
    internal interface IWarehouseStorage
    {
        public void Load();
        public void Save();

        public string Add(Warehouse warehouse);
        public Warehouse[] GetAll();
        public Warehouse GetById(string id);
        public Warehouse[] GetN(int ind, int count);
        public void Update(string id, Warehouse warehouse);
        public void Delete(string id);

        public int Count();
    }
}
