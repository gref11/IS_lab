using DuckDB.NET.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Product.Storage
{
    internal class ProductStorageDuckDB : IProductStorage
    {
        DuckDBConnection connection;
        DuckDBCommand commandAdd;
        DuckDBCommand commandCount;
        DuckDBCommand commandDelete;
        DuckDBCommand commandGetAll;
        DuckDBCommand commandGetById;
        DuckDBCommand commandGetN;
        DuckDBCommand commandUpdate;
        public ProductStorageDuckDB(string fileName)
        {
            connection = new DuckDBConnection(string.Format("Data Source={0}", fileName));
            connection.Open();

            commandAdd = connection.CreateCommand();
            commandAdd.CommandText = """
                INSERT INTO products (sku, name, price)
                VALUES ($sku, $name, $price)
                RETURNING id
                """;

            commandCount = connection.CreateCommand();
            commandCount.CommandText = """
                SELECT count(1)
                FROM products
                """;

            commandDelete = connection.CreateCommand();
            commandDelete.CommandText = """
                DELETE FROM products
                WHERE id = $id
                """;

            commandGetAll = connection.CreateCommand();
            commandGetAll.CommandText = """
                SELECT * FROM products
                """;

            commandGetById = connection.CreateCommand();
            commandGetById.CommandText = """
                SELECT * 
                FROM SUPPLIERS
                WHERE id = $id
                """;

            commandGetN = connection.CreateCommand();
            commandGetN.CommandText = """
                SELECT * FROM products
                ORDER BY id
                LIMIT $n OFFSET $k
                """;

            commandUpdate = connection.CreateCommand();
            commandUpdate.CommandText = """
                UPDATE products
                SET sku = $sku,
                    name = $name,
                    price = $price
                WHERE id = $id
                """;
        }

        public DuckDBConnection Connection { get { return connection; } }

        public string Add(Product product)
        {
            commandAdd.Parameters.Add(new DuckDBParameter("sku", product.Sku));
            commandAdd.Parameters.Add(new DuckDBParameter("name", product.Name));
            commandAdd.Parameters.Add(new DuckDBParameter("price", product.Price));

            string newId = Convert.ToString(commandAdd.ExecuteScalar());

            commandAdd.Parameters.Clear();

            return newId;
        }

        public int Count()
        {
            int count = Convert.ToInt32(commandCount.ExecuteScalar());

            return count;
        }

        public void Delete(string id)
        {
            commandDelete.Parameters.Add(new DuckDBParameter("id", int.Parse(id)));

            commandDelete.ExecuteNonQuery();

            commandDelete.Parameters.Clear();
        }

        public Product[] GetAll()
        {
            var reader = commandGetAll.ExecuteReader();

            List<Product> products = new List<Product>();

            while (reader.Read())
            {
                Product product = new Product(
                        Convert.ToString(reader["id"]),
                        Convert.ToString(reader["sku"]),
                        Convert.ToString(reader["name"]),
                        Convert.ToDouble(reader["price"])
                    );

                products.Add(product);
            }

            return products.ToArray();
        }

        public Product GetById(string id)
        {
            commandGetById.Parameters.Add(new DuckDBParameter("id", int.Parse(id)));

            var reader = commandGetById.ExecuteReader();

            if (!reader.Read())
                throw new ArgumentException("Product with given id does not exist");

            var product = new Product(
                    Convert.ToString(reader["id"]),
                    Convert.ToString(reader["sku"]),
                    Convert.ToString(reader["name"]),
                    Convert.ToDouble(reader["price"])
                );

            commandGetById.Parameters.Clear();

            return product;
        }

        public Product[] GetN(int ind, int count)
        {
            commandGetN.Parameters.Add(new DuckDBParameter("n", count));
            commandGetN.Parameters.Add(new DuckDBParameter("k", ind * count));

            var reader = commandGetN.ExecuteReader();

            List<Product> products = new List<Product>();

            while (reader.Read())
            {
                Product product = new Product(
                        Convert.ToString(reader["id"]),
                        Convert.ToString(reader["sku"]),
                        Convert.ToString(reader["name"]),
                        Convert.ToDouble(reader["price"])
                    );

                products.Add(product);
            }

            commandGetN.Parameters.Clear();

            return products.ToArray();
        }

        public void Load()
        {
        }

        public void Save()
        {
        }

        public void Update(string id, Product product)
        {
            commandUpdate.Parameters.Add(new DuckDBParameter("id", int.Parse(id)));
            commandUpdate.Parameters.Add(new DuckDBParameter("sku", product.Sku));
            commandUpdate.Parameters.Add(new DuckDBParameter("name", product.Name));
            commandUpdate.Parameters.Add(new DuckDBParameter("price", product.Price));

            commandUpdate.ExecuteNonQuery();

            commandUpdate.Parameters.Clear();
        }
    }
}
