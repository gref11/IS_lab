using App_1.Models;
using App_1.Views;

namespace App_1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            ListSupplierView listSupplierView = new ListSupplierView();
            IObservableSupplierStorage storage = new ObservableSupplierStorage(SupplierStorageSingletonDuckDB.GetStorage("shop.duckdb"));
            ListSupplierController listSupplierController = new ListSupplierController(listSupplierView, storage);

            Application.Run(listSupplierView);
        }
    }
}