using App_1.Controllers;
using App_1.Models.Product.Storage;
using App_1.Models.Supplier.Storage;
using App_1.Models.Warehouse.Storage;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace App_1.Views
{
    public partial class MainView : Form
    {
        IObservableSupplierStorage _supplierStorage = new ObservableSupplierStorage(SupplierStorageSingletonDuckDB.GetStorage("shop.duckdb"));
        ObservableProductStorage _productStorage = new ObservableProductStorage(ProductStorageSingletonDuckDB.GetStorage("shop.duckdb"));
        ObservableWarehouseStorage _warehouseStorage = new ObservableWarehouseStorage(WarehouseStorageSingletonDuckDB.GetStorage("shop.duckdb"));

        public MainView()
        {
            InitializeComponent();
        }

        public void OpenSupplierListView(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SupplierListView listSupplierView = new SupplierListView();
            SupplierListController listSupplierController = new SupplierListController(listSupplierView, _supplierStorage);

            listSupplierView.Show();
        }

        public void OpenProductListView(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ProductListView listProductView = new ProductListView();
            ProductListController listProductController = new ProductListController(listProductView, _productStorage);

            listProductView.Show();
        }

        public void OpenWarehouseListView(object sender, LinkLabelLinkClickedEventArgs e)
        {
            WarehouseListView listWarehouseView = new WarehouseListView();
            WarehouseListController listWarehouseController = new WarehouseListController(listWarehouseView, _warehouseStorage);

            listWarehouseView.Show();
        }

        public void OpenSupplyListView(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SupplierListView listSupplierView = new SupplierListView();
            IObservableSupplierStorage storage = new ObservableSupplierStorage(SupplierStorageSingletonDuckDB.GetStorage("shop.duckdb"));
            SupplierListController listSupplierController = new SupplierListController(listSupplierView, storage);

            listSupplierView.Show();
        }

        public void OpenProductInWarehouseListView(object sender, LinkLabelLinkClickedEventArgs e)
        {
            SupplierListView listSupplierView = new SupplierListView();
            IObservableSupplierStorage storage = new ObservableSupplierStorage(SupplierStorageSingletonDuckDB.GetStorage("shop.duckdb"));
            SupplierListController listSupplierController = new SupplierListController(listSupplierView, storage);

            listSupplierView.Show();
        }
    }
}
