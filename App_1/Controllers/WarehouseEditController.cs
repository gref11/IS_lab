using App_1.Models.Warehouse;
using App_1.Models.Warehouse.Storage;
using App_1.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Controllers
{
    internal class WarehouseEditController
    {
        private readonly WarehouseEditView _view;
        private readonly ObservableWarehouseStorage _storage;
        private readonly Warehouse? _warehouse;

        public WarehouseEditController(WarehouseEditView view, ObservableWarehouseStorage storage, string id)
        {
            _view = view;
            _storage = storage;
            _warehouse = storage.GetById(id);

            InitView();

            _view.ButtonSave.Click += (s, e) => SaveWarehouse();
            _view.ButtonCancel.Click += (s, e) => _view.Close();
        }

        public WarehouseEditController(WarehouseEditView view, ObservableWarehouseStorage storage)
        {
            _view = view;
            _storage = storage;
            _warehouse = null;

            InitView();

            _view.ButtonSave.Click += (s, e) => SaveWarehouse();
            _view.ButtonCancel.Click += (s, e) => _view.Close();
        }

        private void InitView()
        {
            _view.TextBoxId.ReadOnly = true;

            if (_warehouse is null)
            {
                _view.LabelTitle.Text = "Новый склад";
                return;
            }

            _view.LabelTitle.Text += " #" + _warehouse.Id;
            _view.TextBoxId.Text = _warehouse.Id;
            _view.TextBoxName.Text = _warehouse.Name;
            _view.TextBoxAddress.Text = _warehouse.Address;
        }

        private void SaveWarehouse()
        {
            ClearFieldErrors();

            Warehouse warehouse = new Warehouse();

            bool isValid = true;

            if (!TrySetField(() => warehouse.Name = _view.TextBoxName.Text, _view.TextBoxName))
                isValid = false;

            if (!TrySetField(() => warehouse.Address = _view.TextBoxAddress.Text, _view.TextBoxAddress))
                isValid = false;


            if (!isValid)
                return;

            try
            {
                if (_warehouse is null)
                    _storage.Add(warehouse);
                else
                    _storage.Update(_warehouse.Id, warehouse);

                _view.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Ошибка сохранения",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private bool TrySetField(Action action, Control control)
        {
            try
            {
                action();
                return true;
            }
            catch (ArgumentException)
            {
                control.BackColor = Color.LightCoral;
                return false;
            }
        }

        private void ClearFieldErrors()
        {
            _view.TextBoxName.BackColor = SystemColors.Window;
            _view.TextBoxAddress.BackColor = SystemColors.Window;
        }
    }
}
