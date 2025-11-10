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
            rmDrinkResult = new Label();
            removeProductBtn = new Button();
            label2 = new Label();
            removeDrink_tb = new TextBox();
            label1 = new Label();
            SuspendLayout();
            // 
            // rmDrinkResult
            // 
            rmDrinkResult.Location = new Point(92, 169);
            rmDrinkResult.Name = "rmDrinkResult";
            rmDrinkResult.Size = new Size(274, 15);
            rmDrinkResult.TabIndex = 17;
            rmDrinkResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // removeProductBtn
            // 
            removeProductBtn.Location = new Point(179, 235);
            removeProductBtn.Name = "removeProductBtn";
            removeProductBtn.Size = new Size(104, 44);
            removeProductBtn.TabIndex = 16;
            removeProductBtn.Text = "Remove Product";
            removeProductBtn.UseVisualStyleBackColor = true;
            removeProductBtn.Click += removeProductBtn_Click;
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
            // removeDrink_tb
            // 
            removeDrink_tb.Location = new Point(92, 143);
            removeDrink_tb.Name = "removeDrink_tb";
            removeDrink_tb.PlaceholderText = "Enter Product Name";
            removeDrink_tb.Size = new Size(274, 23);
            removeDrink_tb.TabIndex = 14;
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
            Controls.Add(rmDrinkResult);
            Controls.Add(removeProductBtn);
            Controls.Add(label2);
            Controls.Add(removeDrink_tb);
            Controls.Add(label1);
            Name = "RemoveDrink";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RemoveDrink";
            Load += RemoveDrink_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label rmDrinkResult;
        private Button removeProductBtn;
        private Label label2;
        private TextBox removeDrink_tb;
        private Label label1;
    }
}