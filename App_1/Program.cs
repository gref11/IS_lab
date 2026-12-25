/*
using App_1;
using DuckDB.NET.Data;

//var con = new DuckDBConnection("Data Source=shop.duckdb");
//con.Open();

//var commandCreateSeq = con.CreateCommand();
//commandCreateSeq.CommandText = """
//    CREATE SEQUENCE supplier_id START 1;
//    """;

//commandCreateSeq.ExecuteNonQuery();

//var commandCreate = con.CreateCommand();
//commandCreate.CommandText = """
//    CREATE TABLE suppliers (
//        id INTEGER DEFAULT nextval('supplier_id') PRIMARY KEY,
//        inn VARCHAR UNIQUE,
//        name VARCHAR,
//        address VARCHAR,
//        email VARCHAR,
//        phone VARCHAR
//    )
//    """;

//commandCreate.ExecuteNonQuery();
*/

using App_1.Models;
using App_1.Models.Supplier.Storage;
using App_1.Views;
using DuckDB.NET.Data;

namespace App_1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            MainView mainView = new MainView();

            Application.Run(mainView);
        }
    }
}