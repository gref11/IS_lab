using App_1.Models.ProductMovement;
using App_1.Models.ProductMovement.Storage;
using App_1.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Controllers
{
    internal class ProductMovementEditController
    {
        private readonly ProductMovementEditView _view;
        private readonly ObservableProductMovementStorage _storage;
        private readonly ProductMovement? _productMovement;

        public ProductMovementEditController(ProductMovementEditView view, ObservableProductMovementStorage storage, string id)
        {
            _view = view;
            _storage = storage;
            _productMovement = storage.GetById(id);

            InitView();

            _view.ButtonSave.Click += (s, e) => SaveProductMovement();
            _view.ButtonCancel.Click += (s, e) => _view.Close();
        }

        public ProductMovementEditController(ProductMovementEditView view, ObservableProductMovementStorage storage)
        {
            _view = view;
            _storage = storage;
            _productMovement = null;

            InitView();

            _view.ButtonSave.Click += (s, e) => SaveProductMovement();
            _view.ButtonCancel.Click += (s, e) => _view.Close();
        }

        private void InitView()
        {
            _view.TextBoxId.ReadOnly = true;

            if (_productMovement is null)
            {
                _view.LabelTitle.Text = "Новое движение товара";
                return;
            }

            _view.LabelTitle.Text += " #" + _productMovement.Id;
            _view.TextBoxId.Text = _productMovement.Id;
            _view.TextBoxProductId.Text = _productMovement.ProductId;
            _view.TextBoxSupplierId.Text = _productMovement.SupplierId;
            _view.TextBoxWarehouseId.Text = _productMovement.WarehouseId;
            _view.TextBoxAmount.Text = Convert.ToString(_productMovement.Amount);
            _view.DateTimePickerMovementDate.Value = _productMovement.MovementDate;
        }

        private void SaveProductMovement()
        {
            ClearFieldErrors();

            ProductMovement productMovement = new ProductMovement();

            bool isValid = true;

            if (!TrySetField(() => productMovement.ProductId = _view.TextBoxProductId.Text, _view.TextBoxProductId))
                isValid = false;

            if (!TrySetField(() => productMovement.SupplierId = _view.TextBoxSupplierId.Text, _view.TextBoxSupplierId))
                isValid = false;

            if (!TrySetField(() => productMovement.WarehouseId = _view.TextBoxWarehouseId.Text, _view.TextBoxWarehouseId))
                isValid = false;

            if (!TrySetField(() => productMovement.MovementDate = _view.DateTimePickerMovementDate.Value, _view.DateTimePickerMovementDate))
                isValid = false;

            if (!TrySetField(() => productMovement.Amount = Convert.ToDouble(_view.TextBoxAmount.Text), _view.TextBoxAmount))
                isValid = false;


            if (!isValid)
                return;

            try
            {
                if (_productMovement is null)
                    _storage.Add(productMovement);
                else
                    _storage.Update(_productMovement.Id, productMovement);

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
            _view.TextBoxProductId.BackColor = SystemColors.Window;
            _view.TextBoxSupplierId.BackColor = SystemColors.Window;
            _view.TextBoxAmount.BackColor = SystemColors.Window;
        }
    }
}
