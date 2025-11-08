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
            textBox1 = new TextBox();
            button1 = new Button();
            button2 = new Button();
            listView1 = new ListView();
            label2 = new Label();
            label3 = new Label();
            textBox2 = new TextBox();
            button3 = new Button();
            label4 = new Label();
            addFoodResult = new Label();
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
            // textBox1
            // 
            textBox1.Location = new Point(73, 71);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(324, 23);
            textBox1.TabIndex = 4;
            // 
            // button1
            // 
            button1.Location = new Point(240, 100);
            button1.Name = "button1";
            button1.Size = new Size(75, 23);
            button1.TabIndex = 5;
            button1.Text = "Add";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Location = new Point(321, 100);
            button2.Name = "button2";
            button2.Size = new Size(75, 23);
            button2.TabIndex = 5;
            button2.Text = "Remove";
            button2.UseVisualStyleBackColor = true;
            // 
            // listView1
            // 
            listView1.Location = new Point(73, 147);
            listView1.Name = "listView1";
            listView1.Size = new Size(323, 205);
            listView1.TabIndex = 6;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = System.Windows.Forms.View.List;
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
            // textBox2
            // 
            textBox2.Location = new Point(147, 387);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(144, 23);
            textBox2.TabIndex = 8;
            // 
            // button3
            // 
            button3.Location = new Point(321, 387);
            button3.Name = "button3";
            button3.Size = new Size(75, 25);
            button3.TabIndex = 5;
            button3.Text = "Pay";
            button3.UseVisualStyleBackColor = true;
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
            // addFoodResult
            // 
            addFoodResult.Location = new Point(145, 419);
            addFoodResult.Name = "addFoodResult";
            addFoodResult.Size = new Size(146, 15);
            addFoodResult.TabIndex = 14;
            addFoodResult.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ProcessOrder
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(464, 472);
            Controls.Add(addFoodResult);
            Controls.Add(textBox2);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(listView1);
            Controls.Add(button2);
            Controls.Add(button3);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(label1);
            Name = "ProcessOrder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ProcessOrder";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox textBox1;
        private Button button1;
        private Button button2;
        private ListView listView1;
        private Label label2;
        private Label label3;
        private TextBox textBox2;
        private Button button3;
        private Label label4;
        private Label addFoodResult;
    }
}