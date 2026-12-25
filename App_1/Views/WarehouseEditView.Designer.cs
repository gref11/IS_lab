namespace App_1.Views
{
    partial class WarehouseEditView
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
            textBoxAddress = new TextBox();
            label3 = new Label();
            textBoxName = new TextBox();
            textBoxId = new TextBox();
            label2 = new Label();
            label1 = new Label();
            labelTitle = new Label();
            SuspendLayout();
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = SystemColors.ButtonFace;
            buttonCancel.Location = new Point(208, 167);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(120, 23);
            buttonCancel.TabIndex = 21;
            buttonCancel.Text = "Отменить";
            buttonCancel.UseVisualStyleBackColor = false;
            // 
            // buttonSave
            // 
            buttonSave.BackColor = SystemColors.ButtonFace;
            buttonSave.Location = new Point(30, 167);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(120, 23);
            buttonSave.TabIndex = 20;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = false;
            // 
            // textBoxAddress
            // 
            textBoxAddress.BackColor = Color.Snow;
            textBoxAddress.Location = new Point(98, 122);
            textBoxAddress.Name = "textBoxAddress";
            textBoxAddress.Size = new Size(230, 23);
            textBoxAddress.TabIndex = 17;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(30, 125);
            label3.Name = "label3";
            label3.Size = new Size(43, 15);
            label3.TabIndex = 16;
            label3.Text = "Адрес:";
            // 
            // textBoxName
            // 
            textBoxName.BackColor = Color.Snow;
            textBoxName.Location = new Point(98, 93);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(230, 23);
            textBoxName.TabIndex = 15;
            // 
            // textBoxId
            // 
            textBoxId.BackColor = Color.Snow;
            textBoxId.Location = new Point(98, 64);
            textBoxId.Name = "textBoxId";
            textBoxId.Size = new Size(230, 23);
            textBoxId.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(30, 96);
            label2.Name = "label2";
            label2.Size = new Size(62, 15);
            label2.TabIndex = 13;
            label2.Text = "Название:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 67);
            label1.Name = "label1";
            label1.Size = new Size(20, 15);
            label1.TabIndex = 12;
            label1.Text = "Id:";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 14F);
            labelTitle.Location = new Point(30, 27);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(63, 25);
            labelTitle.TabIndex = 11;
            labelTitle.Text = "Склад";
            // 
            // WarehouseEditView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(366, 225);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(textBoxAddress);
            Controls.Add(label3);
            Controls.Add(textBoxName);
            Controls.Add(textBoxId);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(labelTitle);
            Name = "WarehouseEditView";
            Text = "WarehouseEditView";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button buttonCancel;
        private Button buttonSave;
        private TextBox textBoxAddress;
        private Label label3;
        private TextBox textBoxName;
        private TextBox textBoxId;
        private Label label2;
        private Label label1;
        private Label labelTitle;

        public TextBox TextBoxId => textBoxId;
        public TextBox TextBoxName => textBoxName;
        public TextBox TextBoxAddress => textBoxAddress;
        public Button ButtonSave => buttonSave;
        public Button ButtonCancel => buttonCancel;
        public Label LabelTitle => labelTitle;
    }
}