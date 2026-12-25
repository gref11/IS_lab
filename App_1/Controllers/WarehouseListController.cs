using App_1.Models.Warehouse;
using App_1.Models.Warehouse.Storage;
using App_1.Models.Warehouse.Storage.Decorators;
using App_1.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Controllers
{
    internal class WarehouseListController
    {
        private readonly WarehouseListView _view;
        private readonly ObservableWarehouseStorage _storage;
        private int _page = 0;
        private int _pageSize = 10;
        private string _orderBy = "id";
        private bool _reverse = false;

        private readonly ContextMenuStrip _contextMenu = new ContextMenuStrip();
        private readonly ToolStripMenuItem _openItem = new ToolStripMenuItem("Открыть");
        private readonly ToolStripMenuItem _deleteItem = new ToolStripMenuItem("Удалить");

        public WarehouseListController(WarehouseListView view, ObservableWarehouseStorage storage)
        {
            _view = view;
            _storage = storage;

            _storage.DataChanged += UpdateDataGridView;
            _view.DataGridViewWarehouses.ColumnHeaderMouseClick += DataGridView_ColumnHeaderMouseClick;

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
            _view.DataGridViewWarehouses.Rows.Clear();
            _view.DataGridViewWarehouses.Columns.Clear();
            _view.DataGridViewWarehouses.RowHeadersVisible = false;

            _view.DataGridViewWarehouses.Columns.Add("Id", "ID");
            _view.DataGridViewWarehouses.Columns.Add("Name", "Название");
            _view.DataGridViewWarehouses.Columns.Add("Address", "Адрес");

            _view.DataGridViewWarehouses.ReadOnly = true;
            _view.DataGridViewWarehouses.AllowUserToAddRows = false;
            _view.DataGridViewWarehouses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _view.DataGridViewWarehouses.MultiSelect = false;

            _view.DataGridViewWarehouses.CellMouseDown += DataGridView_CellMouseDown;
            _view.DataGridViewWarehouses.CellDoubleClick += DataGridView_CellDoubleClick;
        }

        private void InitContextMenu()
        {
            _contextMenu.Items.Add(_openItem);
            _contextMenu.Items.Add(_deleteItem);

            _view.DataGridViewWarehouses.ContextMenuStrip = _contextMenu;

            _openItem.Click += (s, e) => OpenWarehouse();
            _deleteItem.Click += (s, e) => DeleteWarehouse();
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
            _view.ButtonAdd.Click += (s, e) => AddWarehouse();
        }

        private void DataGridView_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                _view.DataGridViewWarehouses.ClearSelection();
                _view.DataGridViewWarehouses.Rows[e.RowIndex].Selected = true;

                _view.DataGridViewWarehouses.CurrentCell =
                    _view.DataGridViewWarehouses.Rows[e.RowIndex].Cells[0];
            }
        }

        private void DataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenWarehouse();
        }

        private void DataGridView_ColumnHeaderMouseClick(
    object sender,
    DataGridViewCellMouseEventArgs e)
        {
            string field = _view.DataGridViewWarehouses.Columns[e.ColumnIndex].Name;

            if (_orderBy == field)
                _reverse = !_reverse;
            else
            {
                _orderBy = field;
                _reverse = false;
            }

            UpdateDataGridView();
        }

        private string? GetSelectedWarehouseId()
        {
            if (_view.DataGridViewWarehouses.SelectedRows.Count == 0)
                return null;

            return Convert.ToString(_view.DataGridViewWarehouses.SelectedRows[0].Cells["Id"].Value);
        }

        private void OpenWarehouse()
        {
            string? id = GetSelectedWarehouseId();

            if (id is null)
                return;

            WarehouseEditView editView = new WarehouseEditView();

            WarehouseEditController editController = new WarehouseEditController(editView, _storage, id);

            editView.Show();
        }

        private void DeleteWarehouse()
        {
            string? id = GetSelectedWarehouseId();

            if (id is null)
                return;

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите удалить склад?",
                "Удаление склада",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            _storage.Delete(id);
        }

        public void UpdateDataGridView()
        {
            IWarehouseStorage filter =
                new WarehouseStorageDecoratorFilter(_storage)
                {
                    OrderBy = _orderBy,
                    Reverse = _reverse
                };

            var warehouses = filter.GetN(_page, _pageSize);

            _view.DataGridViewWarehouses.Rows.Clear();

            foreach (Warehouse warehouse in warehouses)
            {
                _view.DataGridViewWarehouses.Rows.Add(
                    warehouse.Id,
                    warehouse.Name,
                    warehouse.Address
                );
            }
        }

        private void AddWarehouse()
        {
            WarehouseEditView editView = new WarehouseEditView();

            WarehouseEditController editController =
                new WarehouseEditController(editView, _storage);

            editView.Show();
        }
    }
}
