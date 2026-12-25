
using App_1.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using App_1.Models.Supplier;
using App_1.Models.Supplier.Storage;
using App_1.Models.Supplier.Storage.Decorators;

namespace App_1
{
    internal class SupplierListController
    {
        private readonly SupplierListView _view;
        private readonly IObservableSupplierStorage _storage;
        private int _page = 0;
        private int _pageSize = 10;
        private string _orderBy = "id";
        private bool _reverse = false;

        private readonly ContextMenuStrip _contextMenu = new ContextMenuStrip();
        private readonly ToolStripMenuItem _openItem = new ToolStripMenuItem("Открыть");
        private readonly ToolStripMenuItem _deleteItem = new ToolStripMenuItem("Удалить");

        public SupplierListController(SupplierListView view, IObservableSupplierStorage storage)
        {
            _view = view;
            _storage = storage;

            _storage.DataChanged += UpdateDataGridView;
            _view.DataGridViewSuppliers.ColumnHeaderMouseClick += DataGridView_ColumnHeaderMouseClick;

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
            _view.DataGridViewSuppliers.Rows.Clear();
            _view.DataGridViewSuppliers.Columns.Clear();
            _view.DataGridViewSuppliers.RowHeadersVisible = false;

            _view.DataGridViewSuppliers.Columns.Add("Id", "ID");
            _view.DataGridViewSuppliers.Columns.Add("Inn", "ИНН");
            _view.DataGridViewSuppliers.Columns.Add("Name", "Название");

            _view.DataGridViewSuppliers.ReadOnly = true;
            _view.DataGridViewSuppliers.AllowUserToAddRows = false;
            _view.DataGridViewSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _view.DataGridViewSuppliers.MultiSelect = false;

            _view.DataGridViewSuppliers.CellMouseDown += DataGridView_CellMouseDown;
            _view.DataGridViewSuppliers.CellDoubleClick += DataGridView_CellDoubleClick;
        }

        private void InitContextMenu()
        {
            _contextMenu.Items.Add(_openItem);
            _contextMenu.Items.Add(_deleteItem);

            _view.DataGridViewSuppliers.ContextMenuStrip = _contextMenu;

            _openItem.Click += (s, e) => OpenSupplier();
            _deleteItem.Click += (s, e) => DeleteSupplier();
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
            _view.ButtonAdd.Click += (s, e) => AddSupplier();
        }

        private void DataGridView_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                _view.DataGridViewSuppliers.ClearSelection();
                _view.DataGridViewSuppliers.Rows[e.RowIndex].Selected = true;

                _view.DataGridViewSuppliers.CurrentCell =
                    _view.DataGridViewSuppliers.Rows[e.RowIndex].Cells[0];
            }
        }

        private void DataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenSupplier();
        }

        private void DataGridView_ColumnHeaderMouseClick(
    object sender,
    DataGridViewCellMouseEventArgs e)
        {
            string field = _view.DataGridViewSuppliers.Columns[e.ColumnIndex].Name;

            if (_orderBy == field)
                _reverse = !_reverse;
            else
            {
                _orderBy = field;
                _reverse = false;
            }

            UpdateDataGridView();
        }

        private string? GetSelectedSupplierId()
        {
            if (_view.DataGridViewSuppliers.SelectedRows.Count == 0)
                return null;

            return Convert.ToString(_view.DataGridViewSuppliers.SelectedRows[0].Cells["Id"].Value);
        }

        private void OpenSupplier()
        {
            string? id = GetSelectedSupplierId();

            if (id is null)
                return;

            SupplierEditView editView = new SupplierEditView();

            SupplierEditController editController = new SupplierEditController(editView, _storage, id);

            editView.Show();
        }

        private void DeleteSupplier()
        {
            string? id = GetSelectedSupplierId();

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
            ISupplierStorage filter =
                new SupplierStorageDecoratorFilterFile(_storage)
                {
                    OrderBy = _orderBy,
                    Reverse = _reverse
                };

            var suppliers = SupplierMapper.ToShortSuppliers(
                filter.GetN(_page, _pageSize)
            );

            _view.DataGridViewSuppliers.Rows.Clear();

            foreach (ShortSupplier supplier in suppliers)
            {
                _view.DataGridViewSuppliers.Rows.Add(
                    supplier.Id,
                    supplier.Inn,
                    supplier.Name
                );
            }
        }

        private void AddSupplier()
        {
            SupplierEditView editView = new SupplierEditView();

            SupplierEditController editController =
                new SupplierEditController(editView, _storage);

            editView.Show();
        }
    }
}
