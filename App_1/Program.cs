using App_1.Views;
using DuckDB.NET.Data;

namespace App_1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            var con = new DuckDBConnection("Data Source=shop.duckdb");
            con.Open();

            var commandCreateSeq = con.CreateCommand();
            commandCreateSeq.CommandText = """
                CREATE SEQUENCE IF NOT EXISTS supplier_id START 1;
                """;

            commandCreateSeq.ExecuteNonQuery();

            var commandCreateTable = con.CreateCommand();
            commandCreateTable.CommandText = """
                CREATE TABLE IF NOT EXISTS suppliers (
                    id INTEGER DEFAULT nextval('supplier_id') PRIMARY KEY,
                    inn VARCHAR UNIQUE,
                    name VARCHAR,
                    address VARCHAR,
                    email VARCHAR,
                    phone VARCHAR
                )
                """;

            commandCreateTable.ExecuteNonQuery();

            commandCreateSeq = con.CreateCommand();
            commandCreateSeq.CommandText = """
                CREATE SEQUENCE IF NOT EXISTS product_id START 1;
                """;

            commandCreateSeq.ExecuteNonQuery();

            commandCreateTable = con.CreateCommand();
            commandCreateTable.CommandText = """
                CREATE TABLE IF NOT EXISTS products (
                    id INTEGER DEFAULT nextval('product_id') PRIMARY KEY,
                    sku VARCHAR UNIQUE,
                    name VARCHAR,
                    price DOUBLE
                )
                """;

            commandCreateTable.ExecuteNonQuery();

            commandCreateSeq = con.CreateCommand();
            commandCreateSeq.CommandText = """
                CREATE SEQUENCE IF NOT EXISTS warehouse_id START 1;
                """;

            commandCreateSeq.ExecuteNonQuery();

            commandCreateTable = con.CreateCommand();
            commandCreateTable.CommandText = """
                CREATE TABLE IF NOT EXISTS warehouses (
                    id INTEGER DEFAULT nextval('warehouse_id') PRIMARY KEY,
                    name VARCHAR,
                    address VARCHAR UNIQUE
                )
                """;

            commandCreateTable.ExecuteNonQuery();

            commandCreateSeq = con.CreateCommand();
            commandCreateSeq.CommandText = """
                CREATE SEQUENCE IF NOT EXISTS movement_id START 1;
                """;

            commandCreateSeq.ExecuteNonQuery();

            commandCreateTable = con.CreateCommand();
            commandCreateTable.CommandText = """
                CREATE TABLE IF NOT EXISTS productMovements (
                    id INTEGER DEFAULT nextval('movement_id') PRIMARY KEY,
                    product_id INTEGER,
                    supplier_id INTEGER,
                    warehouse_id INTEGER,
                    movement_date TIMESTAMP,
                    amount DOUBLE,

                    FOREIGN KEY (product_id) REFERENCES products(id),
                    FOREIGN KEY (supplier_id) REFERENCES suppliers(id),
                    FOREIGN KEY (warehouse_id) REFERENCES warehouses(id)
                )
                """;

            commandCreateTable.ExecuteNonQuery();


            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            MainView mainView = new MainView();

            Application.Run(mainView);
        }
    }
}