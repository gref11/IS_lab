using App_1.Models.Product;
using App_1.Models.Product.Storage;
using App_1.Models.Product.Storage.Decorators;
using App_1.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Controllers
{
    internal class ProductListController
    {
        private readonly ProductListView _view;
        private readonly ObservableProductStorage _storage;
        private int _page = 0;
        private int _pageSize = 10;
        private string _orderBy = "id";
        private bool _reverse = false;

        private readonly ContextMenuStrip _contextMenu = new ContextMenuStrip();
        private readonly ToolStripMenuItem _openItem = new ToolStripMenuItem("Открыть");
        private readonly ToolStripMenuItem _deleteItem = new ToolStripMenuItem("Удалить");

        public ProductListController(ProductListView view, ObservableProductStorage storage)
        {
            _view = view;
            _storage = storage;

            _storage.DataChanged += UpdateDataGridView;
            _view.DataGridViewProducts.ColumnHeaderMouseClick += DataGridView_ColumnHeaderMouseClick;

            InitDataGridView();
            InitContextMenu();
            InitPagination();
            InitButtons();

            UpdateDataGridView();

            _view.FormClosed += (s, e) =>
            {
                _storage.DataChanged -= UpdateDataGridView;
            };
        }

        public void InitDataGridView()
        {
            _view.DataGridViewProducts.Rows.Clear();
            _view.DataGridViewProducts.Columns.Clear();
            _view.DataGridViewProducts.RowHeadersVisible = false;

            _view.DataGridViewProducts.Columns.Add("Id", "ID");
            _view.DataGridViewProducts.Columns.Add("Sku", "Артикул");
            _view.DataGridViewProducts.Columns.Add("Name", "Название");
            _view.DataGridViewProducts.Columns.Add("Price", "Цена");

            _view.DataGridViewProducts.ReadOnly = true;
            _view.DataGridViewProducts.AllowUserToAddRows = false;
            _view.DataGridViewProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _view.DataGridViewProducts.MultiSelect = false;

            _view.DataGridViewProducts.CellMouseDown += DataGridView_CellMouseDown;
            _view.DataGridViewProducts.CellDoubleClick += DataGridView_CellDoubleClick;
        }

        private void InitContextMenu()
        {
            _contextMenu.Items.Add(_openItem);
            _contextMenu.Items.Add(_deleteItem);

            _view.DataGridViewProducts.ContextMenuStrip = _contextMenu;

            _openItem.Click += (s, e) => OpenProduct();
            _deleteItem.Click += (s, e) => DeleteProduct();
        }

        private void InitPagination()
        {
            _view.NumericPageSize.Value = _pageSize;
            _view.NumericPage.Value = _page + 1;

            _view.NumericPageSize.ValueChanged += (s, e) =>
            {
                _pageSize = (int)_view.NumericPageSize.Value;
                _page = 0;
                _view.NumericPage.Value = 1;
                UpdateDataGridView();
            };

            _view.NumericPage.ValueChanged += (s, e) =>
            {
                _page = (int)_view.NumericPage.Value - 1;
                UpdateDataGridView();
            };
        }

        private void InitButtons()
        {
            _view.ButtonAdd.Click += (s, e) => AddProduct();
        }

        private void DataGridView_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                _view.DataGridViewProducts.ClearSelection();
                _view.DataGridViewProducts.Rows[e.RowIndex].Selected = true;

                _view.DataGridViewProducts.CurrentCell =
                    _view.DataGridViewProducts.Rows[e.RowIndex].Cells[0];
            }
        }

        private void DataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenProduct();
        }

        private void DataGridView_ColumnHeaderMouseClick(
    object sender,
    DataGridViewCellMouseEventArgs e)
        {
            string field = _view.DataGridViewProducts.Columns[e.ColumnIndex].Name;

            if (_orderBy == field)
                _reverse = !_reverse;
            else
            {
                _orderBy = field;
                _reverse = false;
            }

            UpdateDataGridView();
        }

        private string? GetSelectedProductId()
        {
            if (_view.DataGridViewProducts.SelectedRows.Count == 0)
                return null;

            return Convert.ToString(_view.DataGridViewProducts.SelectedRows[0].Cells["Id"].Value);
        }

        private void OpenProduct()
        {
            string? id = GetSelectedProductId();

            if (id is null)
                return;

            ProductEditView editView = new ProductEditView();

            ProductEditController editController = new ProductEditController(editView, _storage, id);

            editView.Show();
        }

        private void DeleteProduct()
        {
            string? id = GetSelectedProductId();

            if (id is null)
                return;

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите удалить поставщика?",
                "Удаление поставщика",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            _storage.Delete(id);
        }

        public void UpdateDataGridView()
        {
            IProductStorage filter =
                new ProductStorageDecoratorFilter(_storage)
                {
                    OrderBy = _orderBy,
                    Reverse = _reverse
                };

            var products = filter.GetN(_page, _pageSize);

            _view.DataGridViewProducts.Rows.Clear();

            foreach (Product product in products)
            {
                _view.DataGridViewProducts.Rows.Add(
                    product.Id,
                    product.Sku,
                    product.Name,
                    product.Price
                );
            }
        }

        private void AddProduct()
        {
            ProductEditView editView = new ProductEditView();

            ProductEditController editController =
                new ProductEditController(editView, _storage);

            editView.Show();
        }
    }
}
