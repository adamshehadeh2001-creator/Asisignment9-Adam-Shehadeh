namespace Asisignment9_Adam_Shehadeh
{
    partial class Form1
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
            this.btnCalculate = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtQuantity = new System.Windows.Forms.TextBox();
            this.chkTakeout = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.radCappuccino = new System.Windows.Forms.RadioButton();
            this.radEspresso = new System.Windows.Forms.RadioButton();
            this.radLatte = new System.Windows.Forms.RadioButton();
            this.radIcedLatte = new System.Windows.Forms.RadioButton();
            this.radIcedCappuccino = new System.Windows.Forms.RadioButton();
            this.Totals = new System.Windows.Forms.GroupBox();
            this.SubTotal = new System.Windows.Forms.Label();
            this.Tax = new System.Windows.Forms.Label();
            this.Total = new System.Windows.Forms.Label();
            this.Amount = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.Totals.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnCalculate
            // 
            this.btnCalculate.Location = new System.Drawing.Point(54, 158);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(147, 23);
            this.btnCalculate.TabIndex = 0;
            this.btnCalculate.Text = "Calculate Selection";
            this.btnCalculate.UseVisualStyleBackColor = true;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.Amount);
            this.groupBox1.Controls.Add(this.btnCalculate);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.chkTakeout);
            this.groupBox1.Controls.Add(this.txtQuantity);
            this.groupBox1.Location = new System.Drawing.Point(12, 52);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(223, 251);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Order Information";
            this.groupBox1.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(69, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(46, 13);
            this.label1.TabIndex = 2;
            this.label1.Text = "Quantity";
            // 
            // txtQuantity
            // 
            this.txtQuantity.Location = new System.Drawing.Point(54, 64);
            this.txtQuantity.Name = "txtQuantity";
            this.txtQuantity.Size = new System.Drawing.Size(87, 20);
            this.txtQuantity.TabIndex = 3;
            // 
            // chkTakeout
            // 
            this.chkTakeout.AutoSize = true;
            this.chkTakeout.Location = new System.Drawing.Point(69, 115);
            this.chkTakeout.Name = "chkTakeout";
            this.chkTakeout.Size = new System.Drawing.Size(72, 17);
            this.chkTakeout.TabIndex = 4;
            this.chkTakeout.Text = "Takeout?";
            this.chkTakeout.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.radIcedCappuccino);
            this.groupBox2.Controls.Add(this.radCappuccino);
            this.groupBox2.Controls.Add(this.radIcedLatte);
            this.groupBox2.Controls.Add(this.radEspresso);
            this.groupBox2.Controls.Add(this.radLatte);
            this.groupBox2.Location = new System.Drawing.Point(387, 52);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(184, 234);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Coffee Selections";
            // 
            // radCappuccino
            // 
            this.radCappuccino.AutoSize = true;
            this.radCappuccino.Location = new System.Drawing.Point(42, 30);
            this.radCappuccino.Name = "radCappuccino";
            this.radCappuccino.Size = new System.Drawing.Size(82, 17);
            this.radCappuccino.TabIndex = 3;
            this.radCappuccino.TabStop = true;
            this.radCappuccino.Text = "Cappuccino";
            this.radCappuccino.UseVisualStyleBackColor = true;
            // 
            // radEspresso
            // 
            this.radEspresso.AutoSize = true;
            this.radEspresso.Location = new System.Drawing.Point(42, 64);
            this.radEspresso.Name = "radEspresso";
            this.radEspresso.Size = new System.Drawing.Size(68, 17);
            this.radEspresso.TabIndex = 4;
            this.radEspresso.TabStop = true;
            this.radEspresso.Text = "Espresso";
            this.radEspresso.UseVisualStyleBackColor = true;
            // 
            // radLatte
            // 
            this.radLatte.AutoSize = true;
            this.radLatte.Location = new System.Drawing.Point(42, 105);
            this.radLatte.Name = "radLatte";
            this.radLatte.Size = new System.Drawing.Size(49, 17);
            this.radLatte.TabIndex = 5;
            this.radLatte.TabStop = true;
            this.radLatte.Text = "Latte";
            this.radLatte.UseVisualStyleBackColor = true;
            // 
            // radIcedLatte
            // 
            this.radIcedLatte.AutoSize = true;
            this.radIcedLatte.Location = new System.Drawing.Point(28, 143);
            this.radIcedLatte.Name = "radIcedLatte";
            this.radIcedLatte.Size = new System.Drawing.Size(73, 17);
            this.radIcedLatte.TabIndex = 6;
            this.radIcedLatte.TabStop = true;
            this.radIcedLatte.Text = "Iced Latte";
            this.radIcedLatte.UseVisualStyleBackColor = true;
            // 
            // radIcedCappuccino
            // 
            this.radIcedCappuccino.AutoSize = true;
            this.radIcedCappuccino.Location = new System.Drawing.Point(18, 180);
            this.radIcedCappuccino.Name = "radIcedCappuccino";
            this.radIcedCappuccino.Size = new System.Drawing.Size(106, 17);
            this.radIcedCappuccino.TabIndex = 7;
            this.radIcedCappuccino.TabStop = true;
            this.radIcedCappuccino.Text = "Iced Cappuccino";
            this.radIcedCappuccino.UseVisualStyleBackColor = true;
            // 
            // Totals
            // 
            this.Totals.Controls.Add(this.Total);
            this.Totals.Controls.Add(this.Tax);
            this.Totals.Controls.Add(this.SubTotal);
            this.Totals.Location = new System.Drawing.Point(277, 316);
            this.Totals.Name = "Totals";
            this.Totals.Size = new System.Drawing.Size(200, 100);
            this.Totals.TabIndex = 3;
            this.Totals.TabStop = false;
            this.Totals.Text = "groupBox3";
            // 
            // SubTotal
            // 
            this.SubTotal.AutoSize = true;
            this.SubTotal.Location = new System.Drawing.Point(46, 31);
            this.SubTotal.Name = "SubTotal";
            this.SubTotal.Size = new System.Drawing.Size(61, 13);
            this.SubTotal.TabIndex = 0;
            this.SubTotal.Text = "txtSubTotal";
            // 
            // Tax
            // 
            this.Tax.AutoSize = true;
            this.Tax.Location = new System.Drawing.Point(71, 64);
            this.Tax.Name = "Tax";
            this.Tax.Size = new System.Drawing.Size(36, 13);
            this.Tax.TabIndex = 4;
            this.Tax.Text = "txtTax";
            // 
            // Total
            // 
            this.Total.AutoSize = true;
            this.Total.Location = new System.Drawing.Point(135, 31);
            this.Total.Name = "Total";
            this.Total.Size = new System.Drawing.Size(42, 13);
            this.Total.TabIndex = 4;
            this.Total.Text = "txtTotal";
            // 
            // Amount
            // 
            this.Amount.AutoSize = true;
            this.Amount.Location = new System.Drawing.Point(81, 203);
            this.Amount.Name = "Amount";
            this.Amount.Size = new System.Drawing.Size(74, 13);
            this.Amount.TabIndex = 4;
            this.Amount.Text = "txtItemAmount";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.Totals);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.Totals.ResumeLayout(false);
            this.Totals.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtQuantity;
        private System.Windows.Forms.CheckBox chkTakeout;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.RadioButton radCappuccino;
        private System.Windows.Forms.RadioButton radEspresso;
        private System.Windows.Forms.RadioButton radLatte;
        private System.Windows.Forms.RadioButton radIcedLatte;
        private System.Windows.Forms.RadioButton radIcedCappuccino;
        private System.Windows.Forms.GroupBox Totals;
        private System.Windows.Forms.Label Tax;
        private System.Windows.Forms.Label SubTotal;
        private System.Windows.Forms.Label Total;
        private System.Windows.Forms.Label Amount;
    }
}

