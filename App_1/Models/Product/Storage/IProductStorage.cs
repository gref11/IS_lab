using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Product.Storage
{
    internal interface IProductStorage
    {
        public void Load();
        public void Save();

        public string Add(Product product);
        public Product[] GetAll();
        public Product GetById(string id);
        public Product[] GetN(int ind, int count);
        public void Update(string id, Product product);
        public void Delete(string id);

        //public void SortByName(bool reverse=false);
        public int Count();
    }
}
