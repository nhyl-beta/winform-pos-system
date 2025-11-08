namespace _06PTASK01_Gervasio_NhylCyrus_BSIT503

{
    partial class ViewOrder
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
            drinksListView = new ListView();
            foodListView = new ListView();
            label3 = new Label();
            label2 = new Label();
            orderBtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            label1.Location = new Point(149, 9);
            label1.Name = "label1";
            label1.Size = new Size(161, 59);
            label1.TabIndex = 1;
            label1.Text = "Orders";
            // 
            // drinksListView
            // 
            drinksListView.Location = new Point(262, 136);
            drinksListView.Name = "drinksListView";
            drinksListView.Size = new Size(153, 225);
            drinksListView.TabIndex = 5;
            drinksListView.UseCompatibleStateImageBehavior = false;
            drinksListView.View = System.Windows.Forms.View.List;
            // 
            // foodListView
            // 
            foodListView.Location = new Point(49, 136);
            foodListView.Name = "foodListView";
            foodListView.Size = new Size(153, 225);
            foodListView.TabIndex = 6;
            foodListView.UseCompatibleStateImageBehavior = false;
            foodListView.View = System.Windows.Forms.View.List;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(262, 112);
            label3.Name = "label3";
            label3.Size = new Size(59, 21);
            label3.TabIndex = 4;
            label3.Text = "Drinks";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(49, 112);
            label2.Name = "label2";
            label2.Size = new Size(48, 21);
            label2.TabIndex = 3;
            label2.Text = "Food";
            // 
            // orderBtn
            // 
            orderBtn.Font = new Font("Segoe UI", 11F);
            orderBtn.Location = new Point(195, 402);
            orderBtn.Name = "orderBtn";
            orderBtn.Size = new Size(72, 34);
            orderBtn.TabIndex = 7;
            orderBtn.Text = "Order";
            orderBtn.UseVisualStyleBackColor = true;
            orderBtn.Click += orderBtn_Click;
            // 
            // ViewOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 472);
            Controls.Add(orderBtn);
            Controls.Add(drinksListView);
            Controls.Add(foodListView);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ViewOrder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Product View";
            Load += ViewOrder_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ListView drinksListView;
        private ListView foodListView;
        private Label label3;
        private Label label2;
        private Button orderBtn;
    }
}