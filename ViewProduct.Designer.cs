namespace _06PTASK01_Gervasio_NhylCyrus_BSIT503

{
    partial class ViewProduct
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
            label3 = new Label();
            foodListView = new ListView();
            drinksListView = new ListView();
            addFoodBtn = new Button();
            removeFoodBtn = new Button();
            removeDrinksBtn = new Button();
            addDrinksBtn = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 32F, FontStyle.Bold);
            label1.Location = new Point(126, 9);
            label1.Name = "label1";
            label1.Size = new Size(204, 59);
            label1.TabIndex = 0;
            label1.Text = "Products";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label2.Location = new Point(48, 115);
            label2.Name = "label2";
            label2.Size = new Size(48, 21);
            label2.TabIndex = 0;
            label2.Text = "Food";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            label3.Location = new Point(261, 115);
            label3.Name = "label3";
            label3.Size = new Size(59, 21);
            label3.TabIndex = 1;
            label3.Text = "Drinks";
            // 
            // foodListView
            // 
            foodListView.Location = new Point(48, 139);
            foodListView.Name = "foodListView";
            foodListView.Size = new Size(153, 225);
            foodListView.TabIndex = 2;
            foodListView.UseCompatibleStateImageBehavior = false;
            foodListView.View = System.Windows.Forms.View.List;
            // 
            // drinksListView
            // 
            drinksListView.Location = new Point(261, 139);
            drinksListView.Name = "drinksListView";
            drinksListView.Size = new Size(153, 225);
            drinksListView.TabIndex = 2;
            drinksListView.UseCompatibleStateImageBehavior = false;
            drinksListView.View = System.Windows.Forms.View.List;
            // 
            // addFoodBtn
            // 
            addFoodBtn.Font = new Font("Segoe UI", 11F);
            addFoodBtn.Location = new Point(48, 379);
            addFoodBtn.Name = "addFoodBtn";
            addFoodBtn.Size = new Size(72, 34);
            addFoodBtn.TabIndex = 4;
            addFoodBtn.Text = "Add";
            addFoodBtn.UseVisualStyleBackColor = true;
            addFoodBtn.Click += addFoodBtn_Click;
            // 
            // removeFoodBtn
            // 
            removeFoodBtn.Font = new Font("Segoe UI", 11F);
            removeFoodBtn.Location = new Point(126, 379);
            removeFoodBtn.Name = "removeFoodBtn";
            removeFoodBtn.Size = new Size(75, 34);
            removeFoodBtn.TabIndex = 4;
            removeFoodBtn.Text = "Delete";
            removeFoodBtn.UseVisualStyleBackColor = true;
            removeFoodBtn.Click += removeFoodBtn_Click;
            // 
            // removeDrinksBtn
            // 
            removeDrinksBtn.Font = new Font("Segoe UI", 11F);
            removeDrinksBtn.Location = new Point(339, 379);
            removeDrinksBtn.Name = "removeDrinksBtn";
            removeDrinksBtn.Size = new Size(75, 34);
            removeDrinksBtn.TabIndex = 5;
            removeDrinksBtn.Text = "Delete";
            removeDrinksBtn.UseVisualStyleBackColor = true;
            removeDrinksBtn.Click += removeDrinksBtn_Click;
            // 
            // addDrinksBtn
            // 
            addDrinksBtn.Font = new Font("Segoe UI", 11F);
            addDrinksBtn.Location = new Point(261, 379);
            addDrinksBtn.Name = "addDrinksBtn";
            addDrinksBtn.Size = new Size(72, 34);
            addDrinksBtn.TabIndex = 6;
            addDrinksBtn.Text = "Add";
            addDrinksBtn.UseVisualStyleBackColor = true;
            addDrinksBtn.Click += addDrinksBtn_Click;
            // 
            // ViewProduct
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 472);
            Controls.Add(removeDrinksBtn);
            Controls.Add(addDrinksBtn);
            Controls.Add(removeFoodBtn);
            Controls.Add(addFoodBtn);
            Controls.Add(drinksListView);
            Controls.Add(foodListView);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ViewProduct";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Product View";
            Load += ViewProduct_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private ListView foodListView;
        private ListView drinksListView;
        private Button addFoodBtn;
        private Button removeFoodBtn;
        private Button removeDrinksBtn;
        private Button addDrinksBtn;
    }
}