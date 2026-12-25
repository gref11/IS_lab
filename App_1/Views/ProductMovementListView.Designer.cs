namespace App_1.Views
{
    partial class ProductMovementListView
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
            dataGridViewProductMovement = new DataGridView();
            buttonAdd = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)numericPage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numericPageSize).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProductMovement).BeginInit();
            SuspendLayout();
            // 
            // numericPage
            // 
            numericPage.Location = new Point(1059, 137);
            numericPage.Margin = new Padding(5, 6, 5, 6);
            numericPage.Name = "numericPage";
            numericPage.Size = new Size(60, 35);
            numericPage.TabIndex = 9;
            // 
            // numericPageSize
            // 
            numericPageSize.Location = new Point(1150, 137);
            numericPageSize.Margin = new Padding(5, 6, 5, 6);
            numericPageSize.Name = "numericPageSize";
            numericPageSize.Size = new Size(60, 35);
            numericPageSize.TabIndex = 8;
            // 
            // dataGridViewProductMovement
            // 
            dataGridViewProductMovement.BackgroundColor = Color.Snow;
            dataGridViewProductMovement.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewProductMovement.Location = new Point(52, 203);
            dataGridViewProductMovement.Margin = new Padding(5, 6, 5, 6);
            dataGridViewProductMovement.Name = "dataGridViewProductMovement";
            dataGridViewProductMovement.RowHeadersWidth = 72;
            dataGridViewProductMovement.Size = new Size(1157, 694);
            dataGridViewProductMovement.TabIndex = 7;
            // 
            // buttonAdd
            // 
            buttonAdd.BackColor = SystemColors.ButtonFace;
            buttonAdd.Location = new Point(52, 133);
            buttonAdd.Margin = new Padding(5, 6, 5, 6);
            buttonAdd.Name = "buttonAdd";
            buttonAdd.Size = new Size(242, 50);
            buttonAdd.TabIndex = 6;
            buttonAdd.Text = "Новое движение";
            buttonAdd.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(52, 53);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(307, 45);
            label1.TabIndex = 5;
            label1.Text = "Движения товаров";
            // 
            // ProductMovementListView
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1273, 956);
            Controls.Add(numericPage);
            Controls.Add(numericPageSize);
            Controls.Add(dataGridViewProductMovement);
            Controls.Add(buttonAdd);
            Controls.Add(label1);
            Name = "ProductMovementListView";
            Text = "ProductMovementListView";
            ((System.ComponentModel.ISupportInitialize)numericPage).EndInit();
            ((System.ComponentModel.ISupportInitialize)numericPageSize).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridViewProductMovement).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown numericPage;
        private NumericUpDown numericPageSize;
        private DataGridView dataGridViewProductMovement;
        private Button buttonAdd;
        private Label label1;

        public DataGridView DataGridViewProductMovements => dataGridViewProductMovement;
        public NumericUpDown NumericPage => numericPage;
        public NumericUpDown NumericPageSize => numericPageSize;
        public Button ButtonAdd => buttonAdd;
    }
}