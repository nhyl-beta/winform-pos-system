namespace _06PTASK01_Gervasio_NhylCyrus_BSIT503 
{ 

    partial class RemoveDrink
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
            rmFoodResult = new Label();
            button1 = new Button();
            label2 = new Label();
            textBox1 = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // rmFoodResult
            // 
            rmFoodResult.Location = new Point(92, 169);
            rmFoodResult.Name = "rmFoodResult";
            rmFoodResult.Size = new Size(274, 15);
            rmFoodResult.TabIndex = 17;
            rmFoodResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.Location = new Point(179, 235);
            button1.Name = "button1";
            button1.Size = new Size(104, 44);
            button1.TabIndex = 16;
            button1.Text = "Remove Product";
            button1.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(92, 125);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 15;
            label2.Text = "Product";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(92, 143);
            textBox1.Name = "textBox1";
            textBox1.PlaceholderText = "Enter Product Name";
            textBox1.Size = new Size(274, 23);
            textBox1.TabIndex = 14;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            label1.Location = new Point(83, 22);
            label1.Name = "label1";
            label1.Size = new Size(309, 59);
            label1.TabIndex = 13;
            label1.Text = "Remove Drink";
            // 
            // RemoveDrink
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 300);
            Controls.Add(rmFoodResult);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "RemoveDrink";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RemoveDrink";
            Load += RemoveDrink_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label rmFoodResult;
        private Button button1;
        private Label label2;
        private TextBox textBox1;
        private Label label1;
    }
}