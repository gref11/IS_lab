using System.Windows.Forms;

namespace App_1.Views
{
    partial class ProductEditView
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
            labelTitle = new Label();
            label1 = new Label();
            label2 = new Label();
            textBoxId = new TextBox();
            textBoxSku = new TextBox();
            textBoxName = new TextBox();
            label3 = new Label();
            textBoxPrice = new TextBox();
            label4 = new Label();
            buttonSave = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 14F);
            labelTitle.Location = new Point(30, 25);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(64, 25);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Товар";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 65);
            label1.Name = "label1";
            label1.Size = new Size(20, 15);
            label1.TabIndex = 1;
            label1.Text = "Id:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 94);
            label2.Name = "label2";
            label2.Size = new Size(56, 15);
            label2.TabIndex = 2;
            label2.Text = "Артикул:";
            // 
            // textBoxId
            // 
            textBoxId.BackColor = Color.Snow;
            textBoxId.Location = new Point(98, 62);
            textBoxId.Name = "textBoxId";
            textBoxId.Size = new Size(230, 23);
            textBoxId.TabIndex = 3;
            // 
            // textBoxSku
            // 
            textBoxSku.BackColor = Color.Snow;
            textBoxSku.Location = new Point(98, 91);
            textBoxSku.Name = "textBoxSku";
            textBoxSku.Size = new Size(230, 23);
            textBoxSku.TabIndex = 4;
            // 
            // textBoxName
            // 
            textBoxName.BackColor = Color.Snow;
            textBoxName.Location = new Point(98, 120);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(230, 23);
            textBoxName.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 123);
            label3.Name = "label3";
            label3.Size = new Size(62, 15);
            label3.TabIndex = 5;
            label3.Text = "Название:";
            // 
            // textBoxPrice
            // 
            textBoxPrice.BackColor = Color.Snow;
            textBoxPrice.Location = new Point(98, 149);
            textBoxPrice.Name = "textBoxPrice";
            textBoxPrice.Size = new Size(230, 23);
            textBoxPrice.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(30, 152);
            label4.Name = "label4";
            label4.Size = new Size(38, 15);
            label4.TabIndex = 7;
            label4.Text = "Цена:";
            // 
            // buttonSave
            // 
            buttonSave.BackColor = SystemColors.ButtonFace;
            buttonSave.Location = new Point(30, 194);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(120, 23);
            buttonSave.TabIndex = 9;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = false;
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = SystemColors.ButtonFace;
            buttonCancel.Location = new Point(208, 194);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(120, 23);
            buttonCancel.TabIndex = 10;
            buttonCancel.Text = "Отменить";
            buttonCancel.UseVisualStyleBackColor = false;
            // 
            // ProductEditView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(362, 247);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(textBoxPrice);
            Controls.Add(label4);
            Controls.Add(textBoxName);
            Controls.Add(label3);
            Controls.Add(textBoxSku);
            Controls.Add(textBoxId);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(labelTitle);
            Name = "ProductEditView";
            Text = "ProductEditView";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTitle;
        private Label label1;
        private Label label2;
        private TextBox textBoxId;
        private TextBox textBoxSku;
        private TextBox textBoxName;
        private Label label3;
        private TextBox textBoxPrice;
        private Label label4;
        private Button buttonSave;
        private Button buttonCancel;

        public TextBox TextBoxId => textBoxId;
        public TextBox TextBoxSku => textBoxSku;
        public TextBox TextBoxName => textBoxName;
        public TextBox TextBoxPrice => textBoxPrice;
        public Button ButtonSave => buttonSave;
        public Button ButtonCancel => buttonCancel;
        public Label LabelTitle => labelTitle;
    }
}