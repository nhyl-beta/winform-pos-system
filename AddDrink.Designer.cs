namespace _06PTASK01_Gervasio_NhylCyrus_BSIT503

{
    partial class AddDrink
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
            addDrinkResult = new Label();
            addDrinkBtn = new Button();
            label3 = new Label();
            label2 = new Label();
            productPrice = new TextBox();
            productName = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // addDrinkResult
            // 
            addDrinkResult.Location = new Point(87, 174);
            addDrinkResult.Name = "addDrinkResult";
            addDrinkResult.Size = new Size(290, 15);
            addDrinkResult.TabIndex = 20;
            addDrinkResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // addDrinkBtn
            // 
            addDrinkBtn.Location = new Point(174, 240);
            addDrinkBtn.Name = "addDrinkBtn";
            addDrinkBtn.Size = new Size(104, 44);
            addDrinkBtn.TabIndex = 19;
            addDrinkBtn.Text = "Add Product";
            addDrinkBtn.UseVisualStyleBackColor = true;
            addDrinkBtn.Click += addDrinkBtn_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(245, 130);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 17;
            label3.Text = "Price";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(87, 130);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 18;
            label2.Text = "Product";
            // 
            // productPrice
            // 
            productPrice.Location = new Point(245, 148);
            productPrice.Name = "productPrice";
            productPrice.PlaceholderText = "Enter Price";
            productPrice.Size = new Size(132, 23);
            productPrice.TabIndex = 16;
            // 
            // productName
            // 
            productName.Location = new Point(87, 148);
            productName.Name = "productName";
            productName.PlaceholderText = "Enter Product Name";
            productName.Size = new Size(132, 23);
            productName.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            label1.Location = new Point(128, 17);
            label1.Name = "label1";
            label1.Size = new Size(232, 59);
            label1.TabIndex = 14;
            label1.Text = "Add Drink";
            // 
            // AddDrink
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 300);
            Controls.Add(addDrinkResult);
            Controls.Add(addDrinkBtn);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(productPrice);
            Controls.Add(productName);
            Controls.Add(label1);
            Name = "AddDrink";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddDrink";
            Load += AddDrink_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label addDrinkResult;
        private Button addDrinkBtn;
        private Label label3;
        private Label label2;
        private TextBox productPrice;
        private TextBox productName;
        private Label label1;
    }
}