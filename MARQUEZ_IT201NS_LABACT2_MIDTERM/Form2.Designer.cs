namespace MARQUEZ_IT201NS_LABACT2_MIDTERM
{
    partial class PatientForm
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
            this.lblPatientName = new System.Windows.Forms.Label();
            this.lblPatientAge = new System.Windows.Forms.Label();
            this.lblPatientAdd = new System.Windows.Forms.Label();
            this.lblPatientDiag = new System.Windows.Forms.Label();
            this.txtPatientName = new System.Windows.Forms.TextBox();
            this.txtPatientAge = new System.Windows.Forms.TextBox();
            this.txtPatientAdd = new System.Windows.Forms.TextBox();
            this.txtPatientDiag = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnSavePatient = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblPatientName
            // 
            this.lblPatientName.AutoSize = true;
            this.lblPatientName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientName.Location = new System.Drawing.Point(12, 94);
            this.lblPatientName.Name = "lblPatientName";
            this.lblPatientName.Size = new System.Drawing.Size(123, 22);
            this.lblPatientName.TabIndex = 0;
            this.lblPatientName.Text = "Patient Name:";
            // 
            // lblPatientAge
            // 
            this.lblPatientAge.AutoSize = true;
            this.lblPatientAge.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientAge.Location = new System.Drawing.Point(12, 133);
            this.lblPatientAge.Name = "lblPatientAge";
            this.lblPatientAge.Size = new System.Drawing.Size(47, 22);
            this.lblPatientAge.TabIndex = 1;
            this.lblPatientAge.Text = "Age:";
            // 
            // lblPatientAdd
            // 
            this.lblPatientAdd.AutoSize = true;
            this.lblPatientAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientAdd.Location = new System.Drawing.Point(12, 169);
            this.lblPatientAdd.Name = "lblPatientAdd";
            this.lblPatientAdd.Size = new System.Drawing.Size(81, 22);
            this.lblPatientAdd.TabIndex = 2;
            this.lblPatientAdd.Text = "Address:";
            // 
            // lblPatientDiag
            // 
            this.lblPatientDiag.AutoSize = true;
            this.lblPatientDiag.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPatientDiag.Location = new System.Drawing.Point(12, 211);
            this.lblPatientDiag.Name = "lblPatientDiag";
            this.lblPatientDiag.Size = new System.Drawing.Size(94, 22);
            this.lblPatientDiag.TabIndex = 3;
            this.lblPatientDiag.Text = "Diagnosis:";
            // 
            // txtPatientName
            // 
            this.txtPatientName.Location = new System.Drawing.Point(141, 94);
            this.txtPatientName.Name = "txtPatientName";
            this.txtPatientName.Size = new System.Drawing.Size(167, 22);
            this.txtPatientName.TabIndex = 4;
            // 
            // txtPatientAge
            // 
            this.txtPatientAge.Location = new System.Drawing.Point(141, 133);
            this.txtPatientAge.Name = "txtPatientAge";
            this.txtPatientAge.Size = new System.Drawing.Size(167, 22);
            this.txtPatientAge.TabIndex = 5;
            // 
            // txtPatientAdd
            // 
            this.txtPatientAdd.Location = new System.Drawing.Point(141, 169);
            this.txtPatientAdd.Name = "txtPatientAdd";
            this.txtPatientAdd.Size = new System.Drawing.Size(167, 22);
            this.txtPatientAdd.TabIndex = 6;
            // 
            // txtPatientDiag
            // 
            this.txtPatientDiag.Location = new System.Drawing.Point(141, 211);
            this.txtPatientDiag.Multiline = true;
            this.txtPatientDiag.Name = "txtPatientDiag";
            this.txtPatientDiag.Size = new System.Drawing.Size(167, 22);
            this.txtPatientDiag.TabIndex = 7;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(88, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(183, 36);
            this.label1.TabIndex = 8;
            this.label1.Text = "Patient Form";
            // 
            // btnSavePatient
            // 
            this.btnSavePatient.Location = new System.Drawing.Point(188, 287);
            this.btnSavePatient.Name = "btnSavePatient";
            this.btnSavePatient.Size = new System.Drawing.Size(120, 46);
            this.btnSavePatient.TabIndex = 9;
            this.btnSavePatient.Text = "Save";
            this.btnSavePatient.UseVisualStyleBackColor = true;
            // 
            // PatientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(360, 365);
            this.Controls.Add(this.btnSavePatient);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.txtPatientDiag);
            this.Controls.Add(this.txtPatientAdd);
            this.Controls.Add(this.txtPatientAge);
            this.Controls.Add(this.txtPatientName);
            this.Controls.Add(this.lblPatientDiag);
            this.Controls.Add(this.lblPatientAdd);
            this.Controls.Add(this.lblPatientAge);
            this.Controls.Add(this.lblPatientName);
            this.Name = "PatientForm";
            this.Text = "PatientForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblPatientName;
        private System.Windows.Forms.Label lblPatientAge;
        private System.Windows.Forms.Label lblPatientAdd;
        private System.Windows.Forms.Label lblPatientDiag;
        private System.Windows.Forms.TextBox txtPatientName;
        private System.Windows.Forms.TextBox txtPatientAge;
        private System.Windows.Forms.TextBox txtPatientAdd;
        private System.Windows.Forms.TextBox txtPatientDiag;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSavePatient;
    }
}
