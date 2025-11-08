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
            addFoodResult = new Label();
            button1 = new Button();
            label3 = new Label();
            label2 = new Label();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // addFoodResult
            // 
            addFoodResult.Location = new Point(87, 174);
            addFoodResult.Name = "addFoodResult";
            addFoodResult.Size = new Size(290, 15);
            addFoodResult.TabIndex = 20;
            addFoodResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.Location = new Point(174, 240);
            button1.Name = "button1";
            button1.Size = new Size(104, 44);
            button1.TabIndex = 19;
            button1.Text = "Add Product";
            button1.UseVisualStyleBackColor = true;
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
            // textBox2
            // 
            textBox2.Location = new Point(245, 148);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "Enter Price";
            textBox2.Size = new Size(132, 23);
            textBox2.TabIndex = 16;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(87, 148);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Enter Product Name";
            textBox1.Size = new Size(132, 23);
            textBox1.TabIndex = 15;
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
            Controls.Add(addFoodResult);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "AddDrink";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AddDrink";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label addFoodResult;
        private Button button1;
        private Label label3;
        private Label label2;
        private TextBox textBox2;
        private TextBox textBox1;
        private Label label1;
    }
}