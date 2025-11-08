namespace _06PTASK01_Gervasio_NhylCyrus_BSIT503

{
    partial class View
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            productBtn = new Button();
            orderBtn = new Button();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // productBtn
            // 
            productBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            productBtn.Location = new Point(79, 203);
            productBtn.Name = "productBtn";
            productBtn.Size = new Size(172, 59);
            productBtn.TabIndex = 0;
            productBtn.Text = "View Product";
            productBtn.UseVisualStyleBackColor = true;
            productBtn.Click += productBtn_Click;
            // 
            // orderBtn
            // 
            orderBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            orderBtn.Location = new Point(79, 304);
            orderBtn.Name = "orderBtn";
            orderBtn.Size = new Size(172, 59);
            orderBtn.TabIndex = 1;
            orderBtn.Text = "Order";
            orderBtn.UseVisualStyleBackColor = true;
            orderBtn.Click += orderBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            label1.Location = new Point(70, 44);
            label1.Name = "label1";
            label1.Size = new Size(197, 59);
            label1.TabIndex = 2;
            label1.Text = "Product ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 21F);
            label2.Location = new Point(166, 93);
            label2.Name = "label2";
            label2.Size = new Size(76, 38);
            label2.TabIndex = 3;
            label2.Text = "View";
            // 
            // View
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(325, 416);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(orderBtn);
            Controls.Add(productBtn);
            Name = "View";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Product View";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button productBtn;
        private Button orderBtn;
        private Label label1;
        private Label label2;
    }
}
