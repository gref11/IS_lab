using DuckDB.NET.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.Warehouse.Storage
{
    internal class WarehouseStorageDuckDB : IWarehouseStorage
    {
        DuckDBConnection connection;
        DuckDBCommand commandAdd;
        DuckDBCommand commandCount;
        DuckDBCommand commandDelete;
        DuckDBCommand commandGetAll;
        DuckDBCommand commandGetById;
        DuckDBCommand commandGetN;
        DuckDBCommand commandUpdate;
        public WarehouseStorageDuckDB(string fileName)
        {
            connection = new DuckDBConnection(string.Format("Data Source={0}", fileName));
            connection.Open();

            commandAdd = connection.CreateCommand();
            commandAdd.CommandText = """
                INSERT INTO warehouses (address, name, price)
                VALUES ($address, $name, $price)
                RETURNING id
                """;

            commandCount = connection.CreateCommand();
            commandCount.CommandText = """
                SELECT count(1)
                FROM warehouses
                """;

            commandDelete = connection.CreateCommand();
            commandDelete.CommandText = """
                DELETE FROM warehouses
                WHERE id = $id
                """;

            commandGetAll = connection.CreateCommand();
            commandGetAll.CommandText = """
                SELECT * FROM warehouses
                """;

            commandGetById = connection.CreateCommand();
            commandGetById.CommandText = """
                SELECT * 
                FROM warehouses
                WHERE id = $id
                """;

            commandGetN = connection.CreateCommand();
            commandGetN.CommandText = """
                SELECT * FROM warehouses
                ORDER BY id
                LIMIT $n OFFSET $k
                """;

            commandUpdate = connection.CreateCommand();
            commandUpdate.CommandText = """
                UPDATE warehouses
                SET address = $address,
                    name = $name,
                    price = $price
                WHERE id = $id
                """;
        }

        public DuckDBConnection Connection { get { return connection; } }

        public string Add(Warehouse warehouse)
        {
            commandAdd.Parameters.Add(new DuckDBParameter("name", warehouse.Name));
            commandAdd.Parameters.Add(new DuckDBParameter("address", warehouse.Address));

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

        public Warehouse[] GetAll()
        {
            var reader = commandGetAll.ExecuteReader();

            List<Warehouse> warehouses = new List<Warehouse>();

            while (reader.Read())
            {
                Warehouse warehouse = new Warehouse(
                        Convert.ToString(reader["id"]),
                        Convert.ToString(reader["name"]),
                        Convert.ToString(reader["address"])
                    );

                warehouses.Add(warehouse);
            }

            return warehouses.ToArray();
        }

        public Warehouse GetById(string id)
        {
            commandGetById.Parameters.Add(new DuckDBParameter("id", int.Parse(id)));

            var reader = commandGetById.ExecuteReader();

            if (!reader.Read())
                throw new ArgumentException("Warehouse with given id does not exist");

            var warehouse = new Warehouse(
                    Convert.ToString(reader["id"]),
                    Convert.ToString(reader["name"]),
                    Convert.ToString(reader["address"])
                );

            commandGetById.Parameters.Clear();

            return warehouse;
        }

        public Warehouse[] GetN(int ind, int count)
        {
            commandGetN.Parameters.Add(new DuckDBParameter("n", count));
            commandGetN.Parameters.Add(new DuckDBParameter("k", ind * count));

            var reader = commandGetN.ExecuteReader();

            List<Warehouse> warehouses = new List<Warehouse>();

            while (reader.Read())
            {
                Warehouse warehouse = new Warehouse(
                        Convert.ToString(reader["id"]),
                        Convert.ToString(reader["name"]),
                        Convert.ToString(reader["address"])
                    );

                warehouses.Add(warehouse);
            }

            commandGetN.Parameters.Clear();

            return warehouses.ToArray();
        }

        public void Load()
        {
        }

        public void Save()
        {
        }

        public void Update(string id, Warehouse warehouse)
        {
            commandUpdate.Parameters.Add(new DuckDBParameter("id", int.Parse(id)));
            commandUpdate.Parameters.Add(new DuckDBParameter("name", warehouse.Name));
            commandUpdate.Parameters.Add(new DuckDBParameter("address", warehouse.Address));

            commandUpdate.ExecuteNonQuery();

            commandUpdate.Parameters.Clear();
        }
    }
}
