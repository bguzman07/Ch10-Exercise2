namespace LunchOrder
{
    partial class Form1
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
            gbxMainCourse = new GroupBox();
            rbSalad = new RadioButton();
            rbPizza = new RadioButton();
            rbHamburger = new RadioButton();
            groupBox3 = new GroupBox();
            txtOrderTotal = new TextBox();
            label3 = new Label();
            txtSalesTax = new TextBox();
            label2 = new Label();
            txtSubTotal = new TextBox();
            label1 = new Label();
            btnPlaceOrder = new Button();
            btnExit = new Button();
            gbAddOns = new GroupBox();
            cbThree = new CheckBox();
            cbTwo = new CheckBox();
            cbOne = new CheckBox();
            gbxMainCourse.SuspendLayout();
            groupBox3.SuspendLayout();
            gbAddOns.SuspendLayout();
            SuspendLayout();
            // 
            // gbxMainCourse
            // 
            gbxMainCourse.Controls.Add(rbSalad);
            gbxMainCourse.Controls.Add(rbPizza);
            gbxMainCourse.Controls.Add(rbHamburger);
            gbxMainCourse.Location = new Point(37, 28);
            gbxMainCourse.Margin = new Padding(2, 3, 2, 3);
            gbxMainCourse.Name = "gbxMainCourse";
            gbxMainCourse.Padding = new Padding(2, 3, 2, 3);
            gbxMainCourse.Size = new Size(190, 120);
            gbxMainCourse.TabIndex = 0;
            gbxMainCourse.TabStop = false;
            gbxMainCourse.Text = "Main Course";
            gbxMainCourse.Enter += gbxMainCourse_Enter;
            // 
            // rbSalad
            // 
            rbSalad.AutoSize = true;
            rbSalad.Location = new Point(5, 86);
            rbSalad.Name = "rbSalad";
            rbSalad.Size = new Size(116, 24);
            rbSalad.TabIndex = 2;
            rbSalad.TabStop = true;
            rbSalad.Text = "Salad - $6.75";
            rbSalad.UseVisualStyleBackColor = true;
            rbSalad.CheckedChanged += rbSalad_CheckedChanged;
            // 
            // rbPizza
            // 
            rbPizza.AutoSize = true;
            rbPizza.Location = new Point(5, 56);
            rbPizza.Name = "rbPizza";
            rbPizza.Size = new Size(113, 24);
            rbPizza.TabIndex = 1;
            rbPizza.TabStop = true;
            rbPizza.Text = "Pizza - $6.95";
            rbPizza.UseVisualStyleBackColor = true;
            rbPizza.CheckedChanged += rbPizza_CheckedChanged;
            // 
            // rbHamburger
            // 
            rbHamburger.AutoSize = true;
            rbHamburger.Location = new Point(5, 26);
            rbHamburger.Name = "rbHamburger";
            rbHamburger.Size = new Size(155, 24);
            rbHamburger.TabIndex = 0;
            rbHamburger.TabStop = true;
            rbHamburger.Text = "Hamburger - $7.95";
            rbHamburger.UseVisualStyleBackColor = true;
            rbHamburger.CheckedChanged += rbHamburger_CheckedChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtOrderTotal);
            groupBox3.Controls.Add(label3);
            groupBox3.Controls.Add(txtSalesTax);
            groupBox3.Controls.Add(label2);
            groupBox3.Controls.Add(txtSubTotal);
            groupBox3.Controls.Add(label1);
            groupBox3.Location = new Point(37, 185);
            groupBox3.Margin = new Padding(2, 3, 2, 3);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(2, 3, 2, 3);
            groupBox3.Size = new Size(286, 143);
            groupBox3.TabIndex = 1;
            groupBox3.TabStop = false;
            groupBox3.Text = "Order Total";
            // 
            // txtOrderTotal
            // 
            txtOrderTotal.Location = new Point(120, 96);
            txtOrderTotal.Margin = new Padding(2, 3, 2, 3);
            txtOrderTotal.Name = "txtOrderTotal";
            txtOrderTotal.ReadOnly = true;
            txtOrderTotal.Size = new Size(121, 27);
            txtOrderTotal.TabIndex = 5;
            txtOrderTotal.TabStop = false;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(32, 99);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(87, 20);
            label3.TabIndex = 4;
            label3.Text = "Order Total:";
            label3.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSalesTax
            // 
            txtSalesTax.Location = new Point(120, 61);
            txtSalesTax.Margin = new Padding(2, 3, 2, 3);
            txtSalesTax.Name = "txtSalesTax";
            txtSalesTax.ReadOnly = true;
            txtSalesTax.Size = new Size(121, 27);
            txtSalesTax.TabIndex = 3;
            txtSalesTax.TabStop = false;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(32, 64);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(86, 20);
            label2.TabIndex = 2;
            label2.Text = "Tax (7.75%):";
            label2.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // txtSubTotal
            // 
            txtSubTotal.Location = new Point(120, 27);
            txtSubTotal.Margin = new Padding(2, 3, 2, 3);
            txtSubTotal.Name = "txtSubTotal";
            txtSubTotal.ReadOnly = true;
            txtSubTotal.Size = new Size(121, 27);
            txtSubTotal.TabIndex = 1;
            txtSubTotal.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(49, 29);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(68, 20);
            label1.TabIndex = 0;
            label1.Text = "Subtotal:";
            label1.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // btnPlaceOrder
            // 
            btnPlaceOrder.Location = new Point(363, 195);
            btnPlaceOrder.Margin = new Padding(2, 3, 2, 3);
            btnPlaceOrder.Name = "btnPlaceOrder";
            btnPlaceOrder.Size = new Size(89, 31);
            btnPlaceOrder.TabIndex = 2;
            btnPlaceOrder.Text = "Place &Order";
            btnPlaceOrder.UseVisualStyleBackColor = true;
            btnPlaceOrder.Click += btnPlaceOrder_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(363, 297);
            btnExit.Margin = new Padding(2, 3, 2, 3);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(89, 31);
            btnExit.TabIndex = 3;
            btnExit.Text = "E&xit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // gbAddOns
            // 
            gbAddOns.Controls.Add(cbThree);
            gbAddOns.Controls.Add(cbTwo);
            gbAddOns.Controls.Add(cbOne);
            gbAddOns.Location = new Point(245, 28);
            gbAddOns.Name = "gbAddOns";
            gbAddOns.Size = new Size(238, 120);
            gbAddOns.TabIndex = 4;
            gbAddOns.TabStop = false;
            gbAddOns.Text = "Add-on items ($1.25/each)";
            // 
            // cbThree
            // 
            cbThree.AutoSize = true;
            cbThree.Location = new Point(18, 86);
            cbThree.Name = "cbThree";
            cbThree.Size = new Size(106, 24);
            cbThree.TabIndex = 2;
            cbThree.Text = "French fries";
            cbThree.UseVisualStyleBackColor = true;
            cbThree.CheckedChanged += cbThree_CheckedChanged;
            // 
            // cbTwo
            // 
            cbTwo.AutoSize = true;
            cbTwo.Location = new Point(18, 56);
            cbTwo.Name = "cbTwo";
            cbTwo.Size = new Size(219, 24);
            cbTwo.TabIndex = 1;
            cbTwo.Text = "Ketchup, mustard, and mayo";
            cbTwo.UseVisualStyleBackColor = true;
            cbTwo.CheckedChanged += cbTwo_CheckedChanged;
            // 
            // cbOne
            // 
            cbOne.AutoSize = true;
            cbOne.Location = new Point(18, 27);
            cbOne.Name = "cbOne";
            cbOne.Size = new Size(215, 24);
            cbOne.TabIndex = 0;
            cbOne.Text = "Lettuce, tomato, and onions";
            cbOne.UseVisualStyleBackColor = true;
            cbOne.CheckedChanged += cbOne_CheckedChanged;
            // 
            // Form1
            // 
            AcceptButton = btnPlaceOrder;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = btnExit;
            ClientSize = new Size(517, 360);
            Controls.Add(gbAddOns);
            Controls.Add(btnExit);
            Controls.Add(btnPlaceOrder);
            Controls.Add(groupBox3);
            Controls.Add(gbxMainCourse);
            Margin = new Padding(2, 3, 2, 3);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lunch Order";
            Load += Form1_Load;
            gbxMainCourse.ResumeLayout(false);
            gbxMainCourse.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            gbAddOns.ResumeLayout(false);
            gbAddOns.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox gbxMainCourse;
        private GroupBox groupBox3;
        private TextBox txtOrderTotal;
        private Label label3;
        private TextBox txtSalesTax;
        private Label label2;
        private TextBox txtSubTotal;
        private Label label1;
        private Button btnPlaceOrder;
        private Button btnExit;
        private RadioButton rbSalad;
        private RadioButton rbPizza;
        private RadioButton rbHamburger;
        private GroupBox gbAddOns;
        private CheckBox cbOne;
        private CheckBox cbThree;
        private CheckBox cbTwo;
    }
}