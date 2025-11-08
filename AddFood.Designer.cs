namespace _06PTASK01_Gervasio_NhylCyrus_BSIT503

{
    partial class AddFood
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
            productName = new TextBox();
            price = new TextBox();
            label2 = new Label();
            label3 = new Label();
            addFoodBtn = new Button();
            addFoodResult = new Label();
            Title = new Label();
            SuspendLayout();
            // 
            // productName
            // 
            productName.Location = new Point(85, 140);
            productName.Name = "productName";
            productName.PlaceholderText = "Enter Product Name";
            productName.Size = new Size(132, 23);
            productName.TabIndex = 2;
            // 
            // price
            // 
            price.Location = new Point(243, 140);
            price.Name = "price";
            price.PlaceholderText = "Enter Price";
            price.Size = new Size(132, 23);
            price.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(85, 122);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 4;
            label2.Text = "Product";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(243, 122);
            label3.Name = "label3";
            label3.Size = new Size(33, 15);
            label3.TabIndex = 4;
            label3.Text = "Price";
            // 
            // addFoodBtn
            // 
            addFoodBtn.Location = new Point(172, 232);
            addFoodBtn.Name = "addFoodBtn";
            addFoodBtn.Size = new Size(104, 44);
            addFoodBtn.TabIndex = 5;
            addFoodBtn.Text = "Add Product";
            addFoodBtn.UseVisualStyleBackColor = true;
            addFoodBtn.Click += addFoodBtn_Click;
            // 
            // addFoodResult
            // 
            addFoodResult.Location = new Point(85, 166);
            addFoodResult.Name = "addFoodResult";
            addFoodResult.Size = new Size(290, 15);
            addFoodResult.TabIndex = 13;
            addFoodResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Title
            // 
            Title.AutoSize = true;
            Title.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            Title.Location = new Point(126, 9);
            Title.Name = "Title";
            Title.Size = new Size(222, 59);
            Title.TabIndex = 1;
            Title.Text = "Add Food";
            // 
            // AddFood
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 300);
            Controls.Add(addFoodResult);
            Controls.Add(addFoodBtn);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(price);
            Controls.Add(productName);
            Controls.Add(Title);
            Name = "AddFood";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddFood";
            Load += AddFood_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox productName;
        private TextBox price;
        private Label label2;
        private Label label3;
        private Button addFoodBtn;
        private Label addFoodResult;
        private Label Title;
    }
}