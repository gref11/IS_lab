using App_1.Models;
using App_1.Models.Supplier.Storage;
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

            SupplierListView listSupplierView = new SupplierListView();
            IObservableSupplierStorage storage = new ObservableSupplierStorage(SupplierStorageSingletonDuckDB.GetStorage("shop.duckdb"));
            SupplierListController listSupplierController = new SupplierListController(listSupplierView, storage);

            Application.Run(listSupplierView);
        }
    }
}