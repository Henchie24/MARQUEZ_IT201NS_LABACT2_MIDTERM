namespace MARQUEZ_IT201NS_LABACT2_MIDTERM
{
    partial class DoctorForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.lblDoctorName = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btnSaveDoctor = new System.Windows.Forms.Button();
            this.txtDoctorName = new System.Windows.Forms.TextBox();
            this.txtDoctorSpec = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(65, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(179, 36);
            this.label1.TabIndex = 0;
            this.label1.Text = "Doctor Form";
            // 
            // lblDoctorName
            // 
            this.lblDoctorName.AutoSize = true;
            this.lblDoctorName.Location = new System.Drawing.Point(12, 112);
            this.lblDoctorName.Name = "lblDoctorName";
            this.lblDoctorName.Size = new System.Drawing.Size(90, 16);
            this.lblDoctorName.TabIndex = 1;
            this.lblDoctorName.Text = "Doctor Name:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 147);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(91, 16);
            this.label2.TabIndex = 2;
            this.label2.Text = "Specialization";
            // 
            // btnSaveDoctor
            // 
            this.btnSaveDoctor.Location = new System.Drawing.Point(107, 275);
            this.btnSaveDoctor.Name = "btnSaveDoctor";
            this.btnSaveDoctor.Size = new System.Drawing.Size(123, 60);
            this.btnSaveDoctor.TabIndex = 3;
            this.btnSaveDoctor.Text = "Save";
            this.btnSaveDoctor.UseVisualStyleBackColor = true;
            // 
            // txtDoctorName
            // 
            this.txtDoctorName.Location = new System.Drawing.Point(116, 106);
            this.txtDoctorName.Name = "txtDoctorName";
            this.txtDoctorName.Size = new System.Drawing.Size(188, 22);
            this.txtDoctorName.TabIndex = 4;
            // 
            // txtDoctorSpec
            // 
            this.txtDoctorSpec.Location = new System.Drawing.Point(116, 141);
            this.txtDoctorSpec.Name = "txtDoctorSpec";
            this.txtDoctorSpec.Size = new System.Drawing.Size(188, 22);
            this.txtDoctorSpec.TabIndex = 5;
            // 
            // DoctorForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(336, 356);
            this.Controls.Add(this.txtDoctorSpec);
            this.Controls.Add(this.txtDoctorName);
            this.Controls.Add(this.btnSaveDoctor);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.lblDoctorName);
            this.Controls.Add(this.label1);
            this.Name = "DoctorForm";
            this.Text = "DoctorForm";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDoctorName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btnSaveDoctor;
        private System.Windows.Forms.TextBox txtDoctorName;
        private System.Windows.Forms.TextBox txtDoctorSpec;
    }
}
