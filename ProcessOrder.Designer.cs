namespace _06PTASK01_Gervasio_NhylCyrus_BSIT503

{
    partial class ProcessOrder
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
            processOrder_tb = new TextBox();
            addOrderBtn = new Button();
            rmOrderBtn = new Button();
            processOrderListView = new ListView();
            label2 = new Label();
            label3 = new Label();
            payment_tb = new TextBox();
            payBtn = new Button();
            label4 = new Label();
            changeResult = new Label();
            totalResult = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            label1.Location = new Point(73, 9);
            label1.Name = "label1";
            label1.Size = new Size(324, 59);
            label1.TabIndex = 2;
            label1.Text = "Process Orders";
            // 
            // processOrder_tb
            // 
            processOrder_tb.Location = new Point(73, 71);
            processOrder_tb.Name = "processOrder_tb";
            processOrder_tb.Size = new Size(324, 23);
            processOrder_tb.TabIndex = 4;
            // 
            // addOrderBtn
            // 
            addOrderBtn.Location = new Point(240, 100);
            addOrderBtn.Name = "addOrderBtn";
            addOrderBtn.Size = new Size(75, 23);
            addOrderBtn.TabIndex = 5;
            addOrderBtn.Text = "Add";
            addOrderBtn.UseVisualStyleBackColor = true;
            addOrderBtn.Click += addOrderBtn_Click;
            // 
            // rmOrderBtn
            // 
            rmOrderBtn.Location = new Point(321, 100);
            rmOrderBtn.Name = "rmOrderBtn";
            rmOrderBtn.Size = new Size(75, 23);
            rmOrderBtn.TabIndex = 5;
            rmOrderBtn.Text = "Remove";
            rmOrderBtn.UseVisualStyleBackColor = true;
            rmOrderBtn.Click += rmOrderBtn_Click;
            // 
            // processOrderListView
            // 
            processOrderListView.Location = new Point(73, 147);
            processOrderListView.Name = "processOrderListView";
            processOrderListView.Size = new Size(323, 205);
            processOrderListView.TabIndex = 6;
            processOrderListView.UseCompatibleStateImageBehavior = false;
            processOrderListView.View = System.Windows.Forms.View.List;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(73, 355);
            label2.Name = "label2";
            label2.Size = new Size(42, 21);
            label2.TabIndex = 7;
            label2.Text = "Total";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(73, 387);
            label3.Name = "label3";
            label3.Size = new Size(77, 21);
            label3.TabIndex = 7;
            label3.Text = "Payment: ";
            // 
            // payment_tb
            // 
            payment_tb.Location = new Point(147, 387);
            payment_tb.Name = "payment_tb";
            payment_tb.Size = new Size(144, 23);
            payment_tb.TabIndex = 8;
            payment_tb.KeyPress += payment_tb_KeyPress;
            // 
            // payBtn
            // 
            payBtn.Location = new Point(321, 387);
            payBtn.Name = "payBtn";
            payBtn.Size = new Size(75, 25);
            payBtn.TabIndex = 5;
            payBtn.Text = "Pay";
            payBtn.UseVisualStyleBackColor = true;
            payBtn.Click += payBtn_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F);
            label4.Location = new Point(73, 413);
            label4.Name = "label4";
            label4.Size = new Size(66, 21);
            label4.TabIndex = 7;
            label4.Text = "Change:";
            // 
            // changeResult
            // 
            changeResult.Location = new Point(145, 419);
            changeResult.Name = "changeResult";
            changeResult.Size = new Size(146, 15);
            changeResult.TabIndex = 14;
            changeResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // totalResult
            // 
            totalResult.Font = new Font("Segoe UI", 12F);
            totalResult.Location = new Point(147, 355);
            totalResult.Name = "totalResult";
            totalResult.Size = new Size(144, 21);
            totalResult.TabIndex = 15;
            totalResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ProcessOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 472);
            Controls.Add(totalResult);
            Controls.Add(changeResult);
            Controls.Add(payment_tb);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(processOrderListView);
            Controls.Add(rmOrderBtn);
            Controls.Add(payBtn);
            Controls.Add(addOrderBtn);
            Controls.Add(processOrder_tb);
            Controls.Add(label1);
            Name = "ProcessOrder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ProcessOrder";
            Load += ProcessOrder_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox processOrder_tb;
        private Button addOrderBtn;
        private Button rmOrderBtn;
        private ListView processOrderListView;
        private Label label2;
        private Label label3;
        private TextBox payment_tb;
        private Button payBtn;
        private Label label4;
        private Label changeResult;
        private Label totalResult;
    }
}