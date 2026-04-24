namespace MARQUEZ_IT201NS_LABACT2_MIDTERM
{
    partial class BillingForm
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
            this.lblPatientBillingName = new System.Windows.Forms.Label();
            this.lblBillAmount = new System.Windows.Forms.Label();
            this.cmbStatus = new System.Windows.Forms.ComboBox();
            this.txtPatientBillingName = new System.Windows.Forms.TextBox();
            this.txtBillAmount = new System.Windows.Forms.TextBox();
            this.lblBillStatus = new System.Windows.Forms.Label();
            this.btnSaveBill = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblPatientBillingName
            // 
            this.lblPatientBillingName.AutoSize = true;
            this.lblPatientBillingName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientBillingName.Location = new System.Drawing.Point(25, 85);
            this.lblPatientBillingName.Name = "lblPatientBillingName";
            this.lblPatientBillingName.Size = new System.Drawing.Size(135, 25);
            this.lblPatientBillingName.TabIndex = 0;
            this.lblPatientBillingName.Text = "Patient Name:";
            // 
            // lblBillAmount
            // 
            this.lblBillAmount.AutoSize = true;
            this.lblBillAmount.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBillAmount.Location = new System.Drawing.Point(25, 119);
            this.lblBillAmount.Name = "lblBillAmount";
            this.lblBillAmount.Size = new System.Drawing.Size(116, 25);
            this.lblBillAmount.TabIndex = 1;
            this.lblBillAmount.Text = "Bill Amount:";
            // 
            // cmbStatus
            // 
            this.cmbStatus.FormattingEnabled = true;
            this.cmbStatus.Items.AddRange(new object[] {
            "Paid",
            "Pending",
            "Insurance Claim"});
            this.cmbStatus.Location = new System.Drawing.Point(166, 176);
            this.cmbStatus.Name = "cmbStatus";
            this.cmbStatus.Size = new System.Drawing.Size(121, 24);
            this.cmbStatus.TabIndex = 2;
            // 
            // txtPatientBillingName
            // 
            this.txtPatientBillingName.Location = new System.Drawing.Point(166, 85);
            this.txtPatientBillingName.Name = "txtPatientBillingName";
            this.txtPatientBillingName.Size = new System.Drawing.Size(121, 22);
            this.txtPatientBillingName.TabIndex = 3;
            // 
            // txtBillAmount
            // 
            this.txtBillAmount.Location = new System.Drawing.Point(166, 119);
            this.txtBillAmount.Name = "txtBillAmount";
            this.txtBillAmount.Size = new System.Drawing.Size(121, 22);
            this.txtBillAmount.TabIndex = 4;
            // 
            // lblBillStatus
            // 
            this.lblBillStatus.AutoSize = true;
            this.lblBillStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBillStatus.Location = new System.Drawing.Point(25, 176);
            this.lblBillStatus.Name = "lblBillStatus";
            this.lblBillStatus.Size = new System.Drawing.Size(104, 25);
            this.lblBillStatus.TabIndex = 5;
            this.lblBillStatus.Text = "Bill Status:";
            // 
            // btnSaveBill
            // 
            this.btnSaveBill.Location = new System.Drawing.Point(152, 255);
            this.btnSaveBill.Name = "btnSaveBill";
            this.btnSaveBill.Size = new System.Drawing.Size(93, 47);
            this.btnSaveBill.TabIndex = 6;
            this.btnSaveBill.Text = "Save";
            this.btnSaveBill.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(76, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(181, 36);
            this.label1.TabIndex = 7;
            this.label1.Text = "Billing Form:";
            // 
            // BillingForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(325, 338);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSaveBill);
            this.Controls.Add(this.lblBillStatus);
            this.Controls.Add(this.txtBillAmount);
            this.Controls.Add(this.txtPatientBillingName);
            this.Controls.Add(this.cmbStatus);
            this.Controls.Add(this.lblBillAmount);
            this.Controls.Add(this.lblPatientBillingName);
            this.Name = "BillingForm";
            this.Text = "BillingForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPatientBillingName;
        private System.Windows.Forms.Label lblBillAmount;
        private System.Windows.Forms.ComboBox cmbStatus;
        private System.Windows.Forms.TextBox txtPatientBillingName;
        private System.Windows.Forms.TextBox txtBillAmount;
        private System.Windows.Forms.Label lblBillStatus;
        private System.Windows.Forms.Button btnSaveBill;
        private System.Windows.Forms.Label label1;
    }
}
