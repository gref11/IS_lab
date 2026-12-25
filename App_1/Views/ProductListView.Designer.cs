namespace App_1.Views
{
    partial class ProductListView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            buttonAdd = new Button();
            dataGridViewProduct = new DataGridView();
            numericPageSize = new NumericUpDown();
            numericPage = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProduct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericPageSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericPage).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(30, 25);
            label1.Name = "label1";
            label1.Size = new Size(77, 25);
            label1.TabIndex = 0;
            label1.Text = "Товары";
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = SystemColors.ButtonFace;
            buttonAdd.Location = new Point(30, 65);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(100, 25);
            buttonAdd.TabIndex = 1;
            buttonAdd.Text = "Новый товар";
            buttonAdd.UseVisualStyleBackColor = false;
            // 
            // dataGridViewProduct
            // 
            dataGridViewProduct.BackgroundColor = Color.Snow;
            dataGridViewProduct.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewProduct.Location = new Point(30, 100);
            dataGridViewProduct.Name = "dataGridViewProduct";
            dataGridViewProduct.Size = new Size(675, 347);
            dataGridViewProduct.TabIndex = 2;
            // 
            // numericPageSize
            // 
            numericPageSize.Location = new Point(670, 67);
            numericPageSize.Name = "numericPageSize";
            numericPageSize.Size = new Size(35, 23);
            numericPageSize.TabIndex = 3;
            // 
            // numericPage
            // 
            numericPage.Location = new Point(617, 67);
            numericPage.Name = "numericPage";
            numericPage.Size = new Size(35, 23);
            numericPage.TabIndex = 4;
            // 
            // ProductListView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(734, 491);
            Controls.Add(numericPage);
            Controls.Add(numericPageSize);
            Controls.Add(dataGridViewProduct);
            Controls.Add(buttonAdd);
            Controls.Add(label1);
            Name = "ProductListView";
            Text = "ProductListView";
            ((System.ComponentModel.ISupportInitialize)dataGridViewProduct).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericPageSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericPage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button buttonAdd;
        private DataGridView dataGridViewProduct;
        private NumericUpDown numericPageSize;
        private NumericUpDown numericPage;

        public DataGridView DataGridViewProducts => dataGridViewProduct;
        public NumericUpDown NumericPage => numericPage;
        public NumericUpDown NumericPageSize => numericPageSize;
        public Button ButtonAdd => buttonAdd;
    }
}