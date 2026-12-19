namespace App_1.Views
{
    partial class SupplierEditView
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
            label2 = new Label();
            textBoxId = new TextBox();
            textBoxName = new TextBox();
            label1 = new Label();
            textBoxInn = new TextBox();
            label3 = new Label();
            textBoxPhone = new TextBox();
            label4 = new Label();
            textBoxEmail = new TextBox();
            label5 = new Label();
            textBoxAddress = new TextBox();
            label6 = new Label();
            buttonSave = new Button();
            buttonCancel = new Button();
            labelTitle = new Label();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(50, 130);
            label2.Name = "label2";
            label2.Size = new Size(36, 30);
            label2.TabIndex = 1;
            label2.Text = "Id:";
            // 
            // textBoxId
            // 
            textBoxId.BackColor = Color.Snow;
            textBoxId.Location = new Point(165, 127);
            textBoxId.Name = "textBoxId";
            textBoxId.ReadOnly = true;
            textBoxId.Size = new Size(380, 35);
            textBoxId.TabIndex = 2;
            // 
            // textBoxName
            // 
            textBoxName.BackColor = Color.Snow;
            textBoxName.Location = new Point(165, 227);
            textBoxName.Name = "textBoxName";
            textBoxName.Size = new Size(380, 35);
            textBoxName.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(50, 180);
            label1.Name = "label1";
            label1.Size = new Size(64, 30);
            label1.TabIndex = 3;
            label1.Text = "ИНН:";
            // 
            // textBoxInn
            // 
            textBoxInn.BackColor = Color.Snow;
            textBoxInn.Location = new Point(165, 177);
            textBoxInn.Name = "textBoxInn";
            textBoxInn.Size = new Size(380, 35);
            textBoxInn.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 230);
            label3.Name = "label3";
            label3.Size = new Size(110, 30);
            label3.TabIndex = 5;
            label3.Text = "Название:";
            // 
            // textBoxPhone
            // 
            textBoxPhone.BackColor = Color.Snow;
            textBoxPhone.Location = new Point(165, 377);
            textBoxPhone.Name = "textBoxPhone";
            textBoxPhone.Size = new Size(380, 35);
            textBoxPhone.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(50, 280);
            label4.Name = "label4";
            label4.Size = new Size(76, 30);
            label4.TabIndex = 7;
            label4.Text = "Адрес:";
            // 
            // textBoxEmail
            // 
            textBoxEmail.BackColor = Color.Snow;
            textBoxEmail.Location = new Point(165, 327);
            textBoxEmail.Name = "textBoxEmail";
            textBoxEmail.Size = new Size(380, 35);
            textBoxEmail.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(50, 330);
            label5.Name = "label5";
            label5.Size = new Size(77, 30);
            label5.TabIndex = 9;
            label5.Text = "Почта:";
            // 
            // textBoxAddress
            // 
            textBoxAddress.BackColor = Color.Snow;
            textBoxAddress.Location = new Point(165, 277);
            textBoxAddress.Name = "textBoxAddress";
            textBoxAddress.Size = new Size(380, 35);
            textBoxAddress.TabIndex = 12;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(50, 380);
            label6.Name = "label6";
            label6.Size = new Size(100, 30);
            label6.TabIndex = 11;
            label6.Text = "Телефон:";
            // 
            // buttonSave
            // 
            buttonSave.BackColor = SystemColors.ButtonFace;
            buttonSave.Location = new Point(50, 469);
            buttonSave.Name = "buttonSave";
            buttonSave.Size = new Size(215, 50);
            buttonSave.TabIndex = 13;
            buttonSave.Text = "Сохранить";
            buttonSave.UseVisualStyleBackColor = false;
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = SystemColors.ButtonFace;
            buttonCancel.Location = new Point(330, 469);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(215, 50);
            buttonCancel.TabIndex = 14;
            buttonCancel.Text = "Отменить";
            buttonCancel.UseVisualStyleBackColor = false;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 14F);
            labelTitle.ForeColor = SystemColors.ControlText;
            labelTitle.Location = new Point(50, 50);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(188, 45);
            labelTitle.TabIndex = 15;
            labelTitle.Text = "Поставщик";
            // 
            // SupplierEditView
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(600, 574);
            Controls.Add(labelTitle);
            Controls.Add(buttonCancel);
            Controls.Add(buttonSave);
            Controls.Add(textBoxAddress);
            Controls.Add(label6);
            Controls.Add(textBoxEmail);
            Controls.Add(label5);
            Controls.Add(textBoxPhone);
            Controls.Add(label4);
            Controls.Add(textBoxInn);
            Controls.Add(label3);
            Controls.Add(textBoxName);
            Controls.Add(label1);
            Controls.Add(textBoxId);
            Controls.Add(label2);
            Name = "SupplierEditView";
            Text = "SupplierEditView";
            ResumeLayout(false);
            PerformLayout();

            this.Shown += (s, e) =>
            {
                this.ActiveControl = null;
            };
        }

        #endregion
        private Label label2;
        private TextBox textBoxId;
        private TextBox textBoxName;
        private Label label1;
        private TextBox textBoxInn;
        private Label label3;
        private TextBox textBoxPhone;
        private Label label4;
        private TextBox textBoxEmail;
        private Label label5;
        private TextBox textBoxAddress;
        private Label label6;
        private Button buttonSave;
        private Button buttonCancel;
        private Label labelTitle;

        public TextBox TextBoxId => textBoxId;
        public TextBox TextBoxInn => textBoxInn;
        public TextBox TextBoxName => textBoxName;
        public TextBox TextBoxPhone => textBoxPhone;
        public TextBox TextBoxEmail => textBoxEmail;
        public TextBox TextBoxAddress => textBoxAddress;
        public Button ButtonSave => buttonSave;
        public Button ButtonCancel => buttonCancel;
        public Label LabelTitle => labelTitle;
    }
}