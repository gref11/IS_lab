using App_1.Models.Product;
using App_1.Models.Product.Storage;
using App_1.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace App_1.Controllers
{
    internal class ProductEditController
    {
        private readonly ProductEditView _view;
        private readonly ObservableProductStorage _storage;
        private readonly Product? _product;

        public ProductEditController(ProductEditView view, ObservableProductStorage storage, string id)
        {
            _view = view;
            _storage = storage;
            _product = storage.GetById(id);

            InitView();

            _view.ButtonSave.Click += (s, e) => SaveProduct();
            _view.ButtonCancel.Click += (s, e) => _view.Close();
        }

        public ProductEditController(ProductEditView view, ObservableProductStorage storage)
        {
            _view = view;
            _storage = storage;
            _product = null;

            InitView();

            _view.ButtonSave.Click += (s, e) => SaveProduct();
            _view.ButtonCancel.Click += (s, e) => _view.Close();
        }

        private void InitView()
        {
            _view.TextBoxId.ReadOnly = true;

            if (_product is null)
            {
                _view.LabelTitle.Text = "Новый поставщик";
                return;
            }

            _view.LabelTitle.Text += " #" + _product.Id;
            _view.TextBoxId.Text = _product.Id;
            _view.TextBoxSku.Text = _product.Sku;
            _view.TextBoxName.Text = _product.Name;
            _view.TextBoxPrice.Text = Convert.ToString(_product.Price);
        }

        private void SaveProduct()
        {
            ClearFieldErrors();

            Product product = new Product();

            bool isValid = true;

            if (!TrySetField(() => product.Sku = _view.TextBoxSku.Text, _view.TextBoxSku))
                isValid = false;

            if (!TrySetField(() => product.Name = _view.TextBoxName.Text, _view.TextBoxName))
                isValid = false;

            if (!TrySetField(() => product.Price = Convert.ToDouble(_view.TextBoxPrice.Text), _view.TextBoxPrice))
                isValid = false;


            if (!isValid)
                return;

            try
            {
                if (_product is null)
                    _storage.Add(product);
                else
                    _storage.Update(_product.Id, product);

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
            _view.TextBoxSku.BackColor = SystemColors.Window;
            _view.TextBoxName.BackColor = SystemColors.Window;
            _view.TextBoxPrice.BackColor = SystemColors.Window;
        }
    }
}
