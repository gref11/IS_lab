namespace App_1.Views
{
    partial class SupplierListView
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
            dataGridViewSuppliers = new DataGridView();
            buttonAdd = new Button();
            label1 = new Label();
            numericPage = new NumericUpDown();
            numericPageSize = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)dataGridViewSuppliers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericPage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericPageSize).BeginInit();
            SuspendLayout();
            // 
            // dataGridViewSuppliers
            // 
            dataGridViewSuppliers.AllowUserToAddRows = false;
            dataGridViewSuppliers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewSuppliers.BackgroundColor = Color.Snow;
            dataGridViewSuppliers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewSuppliers.Location = new Point(50, 200);
            dataGridViewSuppliers.MultiSelect = false;
            dataGridViewSuppliers.Name = "dataGridViewSuppliers";
            dataGridViewSuppliers.ReadOnly = true;
            dataGridViewSuppliers.RowHeadersWidth = 72;
            dataGridViewSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewSuppliers.Size = new Size(991, 519);
            dataGridViewSuppliers.TabIndex = 0;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = SystemColors.ButtonFace;
            buttonAdd.BackgroundImageLayout = ImageLayout.None;
            buttonAdd.FlatStyle = FlatStyle.Flat;
            buttonAdd.Location = new Point(50, 130);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(215, 50);
            buttonAdd.TabIndex = 1;
            buttonAdd.Text = "Новый поставщик";
            buttonAdd.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.ForeColor = SystemColors.ControlText;
            label1.Location = new Point(50, 50);
            label1.Name = "label1";
            label1.Size = new Size(207, 45);
            label1.TabIndex = 2;
            label1.Text = "Поставщики";
            // 
            // numericPage
            // 
            numericPage.Location = new Point(872, 145);
            numericPage.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericPage.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericPage.Name = "numericPage";
            numericPage.Size = new Size(73, 35);
            numericPage.TabIndex = 3;
            numericPage.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numericPageSize
            // 
            numericPageSize.Location = new Point(968, 145);
            numericPageSize.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            numericPageSize.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericPageSize.Name = "numericPageSize";
            numericPageSize.Size = new Size(73, 35);
            numericPageSize.TabIndex = 4;
            numericPageSize.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // ListSupplierView
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1097, 783);
            Controls.Add(numericPageSize);
            Controls.Add(numericPage);
            Controls.Add(label1);
            Controls.Add(buttonAdd);
            Controls.Add(dataGridViewSuppliers);
            Name = "ListSupplierView";
            Text = "Поставщики";
            ((System.ComponentModel.ISupportInitialize)dataGridViewSuppliers).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericPage).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericPageSize).EndInit();
            ResumeLayout(false);
            PerformLayout();

            this.Shown += (s, e) =>
            {
                this.ActiveControl = null;
            };
        }

        #endregion

        private DataGridView dataGridViewSuppliers;
        private Button buttonAdd;
        private Label label1;
        private NumericUpDown numericPage;
        private NumericUpDown numericPageSize;

        public DataGridView DataGridViewSuppliers => dataGridViewSuppliers;
        public NumericUpDown NumericPage => numericPage;
        public NumericUpDown NumericPageSize => numericPageSize;
        public Button ButtonAdd => buttonAdd;
    }
}