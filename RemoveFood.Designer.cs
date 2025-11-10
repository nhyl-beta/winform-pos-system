namespace _06PTASK01_Gervasio_NhylCyrus_BSIT503

{
    partial class RemoveFood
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
            removeFoodBtn = new Button();
            label2 = new Label();
            rmFood_tb = new TextBox();
            label1 = new Label();
            rmFoodResult = new Label();
            SuspendLayout();
            // 
            // removeFoodBtn
            // 
            removeFoodBtn.Location = new Point(174, 240);
            removeFoodBtn.Name = "removeFoodBtn";
            removeFoodBtn.Size = new Size(104, 44);
            removeFoodBtn.TabIndex = 11;
            removeFoodBtn.Text = "Remove Product";
            removeFoodBtn.UseVisualStyleBackColor = true;
            removeFoodBtn.Click += removeFoodBtn_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(87, 130);
            label2.Name = "label2";
            label2.Size = new Size(49, 15);
            label2.TabIndex = 10;
            label2.Text = "Product";
            // 
            // rmFood_tb
            // 
            rmFood_tb.Location = new Point(87, 148);
            rmFood_tb.Name = "rmFood_tb";
            rmFood_tb.PlaceholderText = "Enter Product Name";
            rmFood_tb.Size = new Size(274, 23);
            rmFood_tb.TabIndex = 7;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            label1.Location = new Point(78, 27);
            label1.Name = "label1";
            label1.Size = new Size(299, 59);
            label1.TabIndex = 6;
            label1.Text = "Remove Food";
            // 
            // rmFoodResult
            // 
            rmFoodResult.Location = new Point(87, 174);
            rmFoodResult.Name = "rmFoodResult";
            rmFoodResult.Size = new Size(274, 15);
            rmFoodResult.TabIndex = 12;
            rmFoodResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RemoveFood
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 300);
            Controls.Add(rmFoodResult);
            Controls.Add(removeFoodBtn);
            Controls.Add(label2);
            Controls.Add(rmFood_tb);
            Controls.Add(label1);
            Name = "RemoveFood";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RemoveFood";
            Load += RemoveFood_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button removeFoodBtn;
        private Label label2;
        private TextBox rmFood_tb;
        private Label label1;
        private Label rmFoodResult;
    }
}