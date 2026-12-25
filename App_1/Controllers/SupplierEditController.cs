using App_1.Models.Supplier;
using App_1.Models.Supplier.Storage;
using App_1.Views;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace App_1
{
    internal class SupplierEditController
    {
        private readonly SupplierEditView _view;
        private readonly IObservableSupplierStorage _storage;
        private readonly Supplier? _supplier;

        public SupplierEditController(SupplierEditView view, IObservableSupplierStorage storage, string id)
        {
            _view = view;
            _storage = storage;
            _supplier = storage.GetById(id);

            InitView();

            _view.ButtonSave.Click += (s, e) => SaveSupplier();
            _view.ButtonCancel.Click += (s, e) => _view.Close();
        }

        public SupplierEditController(SupplierEditView view, IObservableSupplierStorage storage)
        {
            _view = view;
            _storage = storage;
            _supplier = null;

            InitView();

            _view.ButtonSave.Click += (s, e) => SaveSupplier();
            _view.ButtonCancel.Click += (s, e) => _view.Close();
        }

        private void InitView()
        {
            _view.TextBoxId.ReadOnly = true;

            if (_supplier is null)
            {
                _view.LabelTitle.Text = "Новый поставщик";
                return;
            }

            _view.LabelTitle.Text += " #" + _supplier.Id;
            _view.TextBoxId.Text = _supplier.Id;
            _view.TextBoxInn.Text = _supplier.Inn;
            _view.TextBoxName.Text = _supplier.Name;
            _view.TextBoxAddress.Text = _supplier.Address;
            _view.TextBoxEmail.Text = _supplier.Email;
            _view.TextBoxPhone.Text = _supplier.Phone;
        }

        private void SaveSupplier()
        {
            ClearFieldErrors();

            Supplier supplier = new Supplier();

            bool isValid = true;

            if (!TrySetField(() => supplier.Inn = _view.TextBoxInn.Text, _view.TextBoxInn))
                isValid = false;

            if (!TrySetField(() => supplier.Name = _view.TextBoxName.Text, _view.TextBoxName))
                isValid = false;

            if (!TrySetField(() => supplier.Address = _view.TextBoxAddress.Text, _view.TextBoxAddress))
                isValid = false;

            if (!TrySetField(() => supplier.Email = _view.TextBoxEmail.Text, _view.TextBoxEmail))
                isValid = false;

            if (!TrySetField(() => supplier.Phone = _view.TextBoxPhone.Text, _view.TextBoxPhone))
                isValid = false;

            if (!isValid)
                return;

            try
            {
                if (_supplier is null)
                    _storage.Add(supplier);
                else
                    _storage.Update(_supplier.Id, supplier);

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
            _view.TextBoxInn.BackColor = SystemColors.Window;
            _view.TextBoxName.BackColor = SystemColors.Window;
            _view.TextBoxAddress.BackColor = SystemColors.Window;
            _view.TextBoxEmail.BackColor = SystemColors.Window;
            _view.TextBoxPhone.BackColor = SystemColors.Window;
        }
    }
}
