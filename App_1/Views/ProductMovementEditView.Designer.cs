using System.Windows.Forms;

namespace App_1.Views
{
    partial class ProductMovementEditView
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
            buttonCancel = new Button();
            buttonSave = new Button();
            textBoxWarehouseId = new TextBox();
            label4 = new Label();
            textBoxSupplierId = new TextBox();
            label3 = new Label();
            textBoxProductId = new TextBox();
            textBoxId = new TextBox();
            label2 = new Label();
            label1 = new Label();
            labelTitle = new Label();
            textBoxAmount = new TextBox();
            label5 = new Label();
            dateTimePickerMovementDate = new DateTimePicker();
            label6 = new Label();
            SuspendLayout();
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = SystemColors.ButtonFace;
            buttonCancel.Location = new Point(376, 502);
            buttonCancel.Margin = new Padding(5, 6, 5, 6);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(206, 46);
            buttonCancel.TabIndex = 21;
            buttonCancel.Text = "Отменить";
            buttonCancel.UseVisualStyleBackColor = false;
            // 
            // buttonSave
            // 
            buttonSave.BackColor = SystemColors.ButtonFace;
            buttonSave.Location = new Point(54, 502);
            buttonSave.Margin = new Padding(5, 6, 5, 6);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(206, 46);
            buttonSave.TabIndex = 20;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = false;
            // 
            // textBoxWarehouseId
            // 
            textBoxWarehouseId.BackColor = Color.Snow;
            textBoxWarehouseId.Location = new Point(191, 297);
            textBoxWarehouseId.Margin = new Padding(5, 6, 5, 6);
            textBoxWarehouseId.Name = "textBoxWarehouseId";
            textBoxWarehouseId.Size = new Size(391, 35);
            textBoxWarehouseId.TabIndex = 19;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(55, 300);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(74, 30);
            label4.TabIndex = 18;
            label4.Text = "Склад:";
            // 
            // textBoxSupplierId
            // 
            textBoxSupplierId.BackColor = Color.Snow;
            textBoxSupplierId.Location = new Point(191, 239);
            textBoxSupplierId.Margin = new Padding(5, 6, 5, 6);
            textBoxSupplierId.Name = "textBoxSupplierId";
            textBoxSupplierId.Size = new Size(391, 35);
            textBoxSupplierId.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(55, 242);
            label3.Margin = new Padding(5, 0, 5, 0);
            label3.Name = "label3";
            label3.Size = new Size(125, 30);
            label3.TabIndex = 16;
            label3.Text = "Поставщик:";
            // 
            // textBoxProductId
            // 
            textBoxProductId.BackColor = Color.Snow;
            textBoxProductId.Location = new Point(191, 181);
            textBoxProductId.Margin = new Padding(5, 6, 5, 6);
            textBoxProductId.Name = "textBoxProductId";
            textBoxProductId.Size = new Size(391, 35);
            textBoxProductId.TabIndex = 15;
            // 
            // textBoxId
            // 
            textBoxId.BackColor = Color.Snow;
            textBoxId.Location = new Point(191, 123);
            textBoxId.Margin = new Padding(5, 6, 5, 6);
            textBoxId.Name = "textBoxId";
            textBoxId.Size = new Size(391, 35);
            textBoxId.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(55, 184);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(75, 30);
            label2.TabIndex = 13;
            label2.Text = "Товар:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(55, 126);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(36, 30);
            label1.TabIndex = 12;
            label1.Text = "Id:";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 14F);
            labelTitle.Location = new Point(55, 46);
            labelTitle.Margin = new Padding(5, 0, 5, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(288, 45);
            labelTitle.TabIndex = 11;
            labelTitle.Text = "Движение товара";
            // 
            // textBoxAmount
            // 
            textBoxAmount.BackColor = Color.Snow;
            textBoxAmount.Location = new Point(191, 358);
            textBoxAmount.Margin = new Padding(5, 6, 5, 6);
            textBoxAmount.Name = "textBoxAmount";
            textBoxAmount.Size = new Size(391, 35);
            textBoxAmount.TabIndex = 23;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(55, 361);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(130, 30);
            label5.TabIndex = 22;
            label5.Text = "Количество:";
            // 
            // dateTimePickerMovementDate
            // 
            dateTimePickerMovementDate.Location = new Point(248, 426);
            dateTimePickerMovementDate.Name = "dateTimePickerMovementDate";
            dateTimePickerMovementDate.Size = new Size(334, 35);
            dateTimePickerMovementDate.TabIndex = 24;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(55, 430);
            label6.Margin = new Padding(5, 0, 5, 0);
            label6.Name = "label6";
            label6.RightToLeft = RightToLeft.No;
            label6.Size = new Size(166, 30);
            label6.TabIndex = 25;
            label6.Text = "Дата движения:";
            // 
            // ProductMovementEditView
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(641, 597);
            Controls.Add(label6);
            Controls.Add(dateTimePickerMovementDate);
            Controls.Add(textBoxAmount);
            Controls.Add(label5);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(textBoxWarehouseId);
            Controls.Add(label4);
            Controls.Add(textBoxSupplierId);
            Controls.Add(label3);
            Controls.Add(textBoxProductId);
            Controls.Add(textBoxId);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(labelTitle);
            Name = "ProductMovementEditView";
            Text = "ProductMovementEditView";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCancel;
        private Button buttonSave;
        private TextBox textBoxWarehouseId;
        private Label label4;
        private TextBox textBoxSupplierId;
        private Label label3;
        private TextBox textBoxProductId;
        private TextBox textBoxId;
        private Label label2;
        private Label label1;
        private Label labelTitle;
        private TextBox textBoxAmount;
        private Label label5;
        private DateTimePicker dateTimePickerMovementDate;
        private Label label6;

        public TextBox TextBoxId => textBoxId;
        public TextBox TextBoxProductId => textBoxProductId;
        public TextBox TextBoxSupplierId => textBoxSupplierId;
        public TextBox TextBoxWarehouseId => textBoxWarehouseId;
        public DateTimePicker DateTimePickerMovementDate => dateTimePickerMovementDate;
        public TextBox TextBoxAmount => textBoxAmount;
        public Button ButtonSave => buttonSave;
        public Button ButtonCancel => buttonCancel;
        public Label LabelTitle => labelTitle;
    }
}