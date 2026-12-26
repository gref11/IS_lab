using DuckDB.NET.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Models.ProductMovement.Storage
{
    internal class ProductMovementStorageDuckDB : IProductMovementStorage
    {
        DuckDBConnection connection;
        DuckDBCommand commandAdd;
        DuckDBCommand commandCount;
        DuckDBCommand commandDelete;
        DuckDBCommand commandGetAll;
        DuckDBCommand commandGetById;
        DuckDBCommand commandGetN;
        DuckDBCommand commandUpdate;
        DuckDBCommand commandBalance;
        public ProductMovementStorageDuckDB(string fileSupplierId)
        {
            connection = new DuckDBConnection(string.Format("Data Source={0}", fileSupplierId));
            connection.Open();

            commandAdd = connection.CreateCommand();
            commandAdd.CommandText = """
                INSERT INTO productMovements (product_id, supplier_id, warehouse_id, movement_date, amount)
                VALUES ($productId, $supplierId, $warehouseId, $movementDate, $amount)
                RETURNING id
                """;

            commandCount = connection.CreateCommand();
            commandCount.CommandText = """
                SELECT count(1)
                FROM productMovements
                """;

            commandDelete = connection.CreateCommand();
            commandDelete.CommandText = """
                DELETE FROM productMovements
                WHERE id = $id
                """;

            commandGetAll = connection.CreateCommand();
            commandGetAll.CommandText = """
                SELECT * FROM productMovements
                """;

            commandGetById = connection.CreateCommand();
            commandGetById.CommandText = """
                SELECT * 
                FROM productMovements
                WHERE id = $id
                """;

            commandGetN = connection.CreateCommand();
            commandGetN.CommandText = """
                SELECT * FROM productMovements
                ORDER BY id
                LIMIT $n OFFSET $k
                """;

            commandUpdate = connection.CreateCommand();
            commandUpdate.CommandText = """
                UPDATE productMovements
                SET product_id = $productId,
                    supplier_id = $supplierId,
                    warehouse_id = $warehouseId,
                    movement_date = $movementDate,
                    amount = $amount
                WHERE id = $id
                """;

            commandBalance = connection.CreateCommand();
            commandBalance.CommandText = """
                SELECT sum(amount)
                FROM productMovement
                WHERE product_id = $productId,
                    warehouse_id = $warehouseId
                """;
        }

        public DuckDBConnection Connection { get { return connection; } }

        public string Add(ProductMovement productMovement)
        {
            commandAdd.Parameters.Add(new DuckDBParameter("productId", productMovement.ProductId));
            commandAdd.Parameters.Add(new DuckDBParameter("supplierId", productMovement.SupplierId));
            commandAdd.Parameters.Add(new DuckDBParameter("warehouseId", productMovement.WarehouseId));
            commandAdd.Parameters.Add(new DuckDBParameter("movementDate", productMovement.MovementDate));
            commandAdd.Parameters.Add(new DuckDBParameter("amount", productMovement.Amount));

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

        public ProductMovement[] GetAll()
        {
            var reader = commandGetAll.ExecuteReader();

            List<ProductMovement> productMovements = new List<ProductMovement>();

            while (reader.Read())
            {
                ProductMovement productMovement = new ProductMovement(
                        Convert.ToString(reader["id"]),
                        Convert.ToString(reader["product_id"]),
                        Convert.ToString(reader["supplier_id"]),
                        Convert.ToString(reader["warehouse_id"]),
                        Convert.ToDateTime(reader["movement_date"]),
                        Convert.ToDouble(reader["amount"])
                    );

                productMovements.Add(productMovement);
            }

            return productMovements.ToArray();
        }

        public ProductMovement GetById(string id)
        {
            commandGetById.Parameters.Add(new DuckDBParameter("id", int.Parse(id)));

            var reader = commandGetById.ExecuteReader();

            if (!reader.Read())
                throw new ArgumentException("ProductMovement with given id does not exist");

            var productMovement = new ProductMovement(
                    Convert.ToString(reader["id"]),
                    Convert.ToString(reader["product_id"]),
                    Convert.ToString(reader["supplier_id"]),
                    Convert.ToString(reader["warehouse_id"]),
                    Convert.ToDateTime(reader["movement_date"]),
                    Convert.ToDouble(reader["amount"])
                );

            commandGetById.Parameters.Clear();

            return productMovement;
        }

        public ProductMovement[] GetN(int ind, int count)
        {
            commandGetN.Parameters.Add(new DuckDBParameter("n", count));
            commandGetN.Parameters.Add(new DuckDBParameter("k", ind * count));

            var reader = commandGetN.ExecuteReader();

            List<ProductMovement> productMovements = new List<ProductMovement>();

            while (reader.Read())
            {
                ProductMovement productMovement = new ProductMovement(
                        Convert.ToString(reader["id"]),
                        Convert.ToString(reader["product_id"]),
                        Convert.ToString(reader["supplier_id"]),
                        Convert.ToString(reader["warehouse_id"]),
                        Convert.ToDateTime(reader["movement_date"]),
                        Convert.ToDouble(reader["amount"])
                    );

                productMovements.Add(productMovement);
            }

            commandGetN.Parameters.Clear();

            return productMovements.ToArray();
        }

        public double GetProductBalance(string productId, string warehouseId)
        {
            commandBalance.Parameters.Add(new DuckDBParameter("productId", productId));
            commandBalance.Parameters.Add(new DuckDBParameter("warehouseId", warehouseId));

            double balance = Convert.ToDouble(commandBalance.ExecuteScalar());

            commandBalance.Parameters.Clear();

            return balance;
        }

        public void Load()
        {
        }

        public void Save()
        {
        }

        public void Update(string id, ProductMovement productMovement)
        {
            commandUpdate.Parameters.Add(new DuckDBParameter("id", int.Parse(id)));
            commandUpdate.Parameters.Add(new DuckDBParameter("productId", productMovement.ProductId));
            commandUpdate.Parameters.Add(new DuckDBParameter("supplierId", productMovement.SupplierId));
            commandUpdate.Parameters.Add(new DuckDBParameter("warehouseId", productMovement.WarehouseId));
            commandUpdate.Parameters.Add(new DuckDBParameter("movementDate", productMovement.MovementDate));
            commandUpdate.Parameters.Add(new DuckDBParameter("amount", productMovement.Amount));

            commandUpdate.ExecuteNonQuery();

            commandUpdate.Parameters.Clear();
        }
    }
}
