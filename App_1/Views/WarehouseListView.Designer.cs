namespace App_1.Views
{
    partial class WarehouseListView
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
            numericPage = new NumericUpDown();
            numericPageSize = new NumericUpDown();
            dataGridViewWarehouse = new DataGridView();
            buttonAdd = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericPage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericPageSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWarehouse).BeginInit();
            SuspendLayout();
            // 
            // numericPage
            // 
            numericPage.Location = new Point(609, 63);
            numericPage.Name = "numericPage";
            numericPage.Size = new Size(35, 23);
            numericPage.TabIndex = 9;
            // 
            // numericPageSize
            // 
            numericPageSize.Location = new Point(662, 63);
            numericPageSize.Name = "numericPageSize";
            numericPageSize.Size = new Size(35, 23);
            numericPageSize.TabIndex = 8;
            // 
            // dataGridViewWarehouse
            // 
            dataGridViewWarehouse.BackgroundColor = Color.Snow;
            dataGridViewWarehouse.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewWarehouse.Location = new Point(22, 96);
            dataGridViewWarehouse.Name = "dataGridViewWarehouse";
            dataGridViewWarehouse.Size = new Size(675, 347);
            dataGridViewWarehouse.TabIndex = 7;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = SystemColors.ButtonFace;
            buttonAdd.Location = new Point(22, 61);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(100, 25);
            buttonAdd.TabIndex = 6;
            buttonAdd.Text = "Новый склад";
            buttonAdd.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(22, 21);
            label1.Name = "label1";
            label1.Size = new Size(76, 25);
            label1.TabIndex = 5;
            label1.Text = "Склады";
            // 
            // WarehouseListView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(738, 481);
            Controls.Add(numericPage);
            Controls.Add(numericPageSize);
            Controls.Add(dataGridViewWarehouse);
            Controls.Add(buttonAdd);
            Controls.Add(label1);
            Name = "WarehouseListView";
            Text = "WarehouseListView";
            ((System.ComponentModel.ISupportInitialize)numericPage).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericPageSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewWarehouse).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numericPage;
        private NumericUpDown numericPageSize;
        private DataGridView dataGridViewWarehouse;
        private Button buttonAdd;
        private Label label1;

        public DataGridView DataGridViewWarehouses => dataGridViewWarehouse;
        public NumericUpDown NumericPage => numericPage;
        public NumericUpDown NumericPageSize => numericPageSize;
        public Button ButtonAdd => buttonAdd;
    }
}