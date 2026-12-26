namespace App_1.Views
{
    partial class MainView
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
            label2 = new Label();
            linkLabelSuppliers = new LinkLabel();
            linkLabelProducts = new LinkLabel();
            linkLabelWarehouses = new LinkLabel();
            linkLabelSupply = new LinkLabel();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14F);
            label1.Location = new Point(51, 50);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(332, 45);
            label1.TabIndex = 0;
            label1.Text = "Начальная страница";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(51, 130);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(130, 38);
            label2.TabIndex = 1;
            label2.Text = "Таблицы";
            // 
            // linkLabelSuppliers
            // 
            linkLabelSuppliers.AutoSize = true;
            linkLabelSuppliers.Location = new Point(51, 200);
            linkLabelSuppliers.Margin = new Padding(5, 0, 5, 0);
            linkLabelSuppliers.Name = "linkLabelSuppliers";
            linkLabelSuppliers.Size = new Size(132, 30);
            linkLabelSuppliers.TabIndex = 2;
            linkLabelSuppliers.TabStop = true;
            linkLabelSuppliers.Text = "Поставщики";
            linkLabelSuppliers.LinkClicked += OpenSupplierListView;
            // 
            // linkLabelProducts
            // 
            linkLabelProducts.AutoSize = true;
            linkLabelProducts.Location = new Point(51, 250);
            linkLabelProducts.Margin = new Padding(5, 0, 5, 0);
            linkLabelProducts.Name = "linkLabelProducts";
            linkLabelProducts.Size = new Size(85, 30);
            linkLabelProducts.TabIndex = 3;
            linkLabelProducts.TabStop = true;
            linkLabelProducts.Text = "Товары";
            linkLabelProducts.LinkClicked += OpenProductListView;
            // 
            // linkLabelWarehouses
            // 
            linkLabelWarehouses.AutoSize = true;
            linkLabelWarehouses.Location = new Point(51, 300);
            linkLabelWarehouses.Margin = new Padding(5, 0, 5, 0);
            linkLabelWarehouses.Name = "linkLabelWarehouses";
            linkLabelWarehouses.Size = new Size(84, 30);
            linkLabelWarehouses.TabIndex = 4;
            linkLabelWarehouses.TabStop = true;
            linkLabelWarehouses.Text = "Склады";
            linkLabelWarehouses.LinkClicked += OpenWarehouseListView;
            // 
            // linkLabelSupply
            // 
            linkLabelSupply.AutoSize = true;
            linkLabelSupply.Location = new Point(51, 350);
            linkLabelSupply.Margin = new Padding(5, 0, 5, 0);
            linkLabelSupply.Name = "linkLabelSupply";
            linkLabelSupply.Size = new Size(185, 30);
            linkLabelSupply.TabIndex = 5;
            linkLabelSupply.TabStop = true;
            linkLabelSupply.Text = "Движения товара";
            linkLabelSupply.LinkClicked += OpenSupplyListView;
            // 
            // MainView
            // 
            AutoScaleDimensions = new SizeF(12F, 30F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(759, 630);
            Controls.Add(linkLabelSupply);
            Controls.Add(linkLabelWarehouses);
            Controls.Add(linkLabelProducts);
            Controls.Add(linkLabelSuppliers);
            Controls.Add(label2);
            Controls.Add(label1);
            Margin = new Padding(5, 6, 5, 6);
            Name = "MainView";
            Text = "MainView";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private LinkLabel linkLabelSuppliers;
        private LinkLabel linkLabelProducts;
        private LinkLabel linkLabelWarehouses;
        private LinkLabel linkLabelSupply;
    }
}