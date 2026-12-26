using App_1.Models.ProductMovement;
using App_1.Models.ProductMovement.Storage;
using App_1.Models.ProductMovement.Storage.Decorators;
using App_1.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Controllers
{
    internal class ProductMovementListController
    {
        private readonly ProductMovementListView _view;
        private readonly ObservableProductMovementStorage _storage;
        private int _page = 0;
        private int _pageSize = 10;
        private string _orderBy = "id";
        private bool _reverse = false;

        private readonly ContextMenuStrip _contextMenu = new ContextMenuStrip();
        private readonly ToolStripMenuItem _openItem = new ToolStripMenuItem("Открыть");
        private readonly ToolStripMenuItem _deleteItem = new ToolStripMenuItem("Удалить");

        public ProductMovementListController(ProductMovementListView view, ObservableProductMovementStorage storage)
        {
            _view = view;
            _storage = storage;

            _storage.DataChanged += UpdateDataGridView;
            _view.DataGridViewProductMovements.ColumnHeaderMouseClick += DataGridView_ColumnHeaderMouseClick;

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
            _view.DataGridViewProductMovements.Rows.Clear();
            _view.DataGridViewProductMovements.Columns.Clear();
            _view.DataGridViewProductMovements.RowHeadersVisible = false;

            _view.DataGridViewProductMovements.Columns.Add("Id", "ID");
            _view.DataGridViewProductMovements.Columns.Add("ProductId", "Товар");
            _view.DataGridViewProductMovements.Columns.Add("SupplierId", "Контрагент");
            _view.DataGridViewProductMovements.Columns.Add("WarehouseId", "Склад");
            _view.DataGridViewProductMovements.Columns.Add("MovementDate", "Дата движения");
            _view.DataGridViewProductMovements.Columns.Add("Amount", "Количество");

            _view.DataGridViewProductMovements.ReadOnly = true;
            _view.DataGridViewProductMovements.AllowUserToAddRows = false;
            _view.DataGridViewProductMovements.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            _view.DataGridViewProductMovements.MultiSelect = false;

            _view.DataGridViewProductMovements.CellMouseDown += DataGridView_CellMouseDown;
            _view.DataGridViewProductMovements.CellDoubleClick += DataGridView_CellDoubleClick;
        }

        private void InitContextMenu()
        {
            _contextMenu.Items.Add(_openItem);
            _contextMenu.Items.Add(_deleteItem);

            _view.DataGridViewProductMovements.ContextMenuStrip = _contextMenu;

            _openItem.Click += (s, e) => OpenProductMovement();
            _deleteItem.Click += (s, e) => DeleteProductMovement();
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
            _view.ButtonAdd.Click += (s, e) => AddProductMovement();
        }

        private void DataGridView_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right && e.RowIndex >= 0)
            {
                _view.DataGridViewProductMovements.ClearSelection();
                _view.DataGridViewProductMovements.Rows[e.RowIndex].Selected = true;

                _view.DataGridViewProductMovements.CurrentCell =
                    _view.DataGridViewProductMovements.Rows[e.RowIndex].Cells[0];
            }
        }

        private void DataGridView_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                OpenProductMovement();
        }

        private void DataGridView_ColumnHeaderMouseClick(
    object sender,
    DataGridViewCellMouseEventArgs e)
        {
            string field = _view.DataGridViewProductMovements.Columns[e.ColumnIndex].Name;

            if (_orderBy == field)
                _reverse = !_reverse;
            else
            {
                _orderBy = field;
                _reverse = false;
            }

            UpdateDataGridView();
        }

        private string? GetSelectedProductMovementId()
        {
            if (_view.DataGridViewProductMovements.SelectedRows.Count == 0)
                return null;

            return Convert.ToString(_view.DataGridViewProductMovements.SelectedRows[0].Cells["Id"].Value);
        }

        private void OpenProductMovement()
        {
            string? id = GetSelectedProductMovementId();

            if (id is null)
                return;

            ProductMovementEditView editView = new ProductMovementEditView();

            ProductMovementEditController editController = new ProductMovementEditController(editView, _storage, id);

            editView.Show();
        }

        private void DeleteProductMovement()
        {
            string? id = GetSelectedProductMovementId();

            if (id is null)
                return;

            DialogResult result = MessageBox.Show(
                "Вы действительно хотите удалить движение товара?",
                "Удаление движения товара",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            _storage.Delete(id);
        }

        public void UpdateDataGridView()
        {
            IProductMovementStorage filter =
                new ProductMovementStorageDecoratorFilter(_storage)
                {
                    OrderBy = _orderBy,
                    Reverse = _reverse
                };

            var productMovements = filter.GetN(_page, _pageSize);

            _view.DataGridViewProductMovements.Rows.Clear();

            foreach (ProductMovement productMovement in productMovements)
            {
                _view.DataGridViewProductMovements.Rows.Add(
                    productMovement.Id,
                    productMovement.ProductId,
                    productMovement.SupplierId,
                    productMovement.WarehouseId,
                    productMovement.MovementDate,
                    productMovement.Amount
                );
            }
        }

        private void AddProductMovement()
        {
            ProductMovementEditView editView = new ProductMovementEditView();

            ProductMovementEditController editController =
                new ProductMovementEditController(editView, _storage);

            editView.Show();
        }
    }
}
