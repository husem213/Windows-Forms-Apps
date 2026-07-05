namespace WindowsFormsApps
{
    partial class frmMakedTextBox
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
            this.mtbExercise = new System.Windows.Forms.MaskedTextBox();
            this.lblFullTextRequired = new System.Windows.Forms.Label();
            this.btnEnablemtb = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnConfirmEntry = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // mtbExercise
            // 
            this.mtbExercise.BeepOnError = true;
            this.mtbExercise.Location = new System.Drawing.Point(259, 219);
            this.mtbExercise.Mask = "00/00/0000 90:00";
            this.mtbExercise.Name = "mtbExercise";
            this.mtbExercise.Size = new System.Drawing.Size(198, 26);
            this.mtbExercise.TabIndex = 0;
            this.mtbExercise.ValidatingType = typeof(System.DateTime);
            this.mtbExercise.MaskInputRejected += new System.Windows.Forms.MaskInputRejectedEventHandler(this.mtbExercise_MaskInputRejected);
            // 
            // lblFullTextRequired
            // 
            this.lblFullTextRequired.AutoSize = true;
            this.lblFullTextRequired.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFullTextRequired.Location = new System.Drawing.Point(286, 166);
            this.lblFullTextRequired.Name = "lblFullTextRequired";
            this.lblFullTextRequired.Size = new System.Drawing.Size(138, 25);
            this.lblFullTextRequired.TabIndex = 1;
            this.lblFullTextRequired.Text = "Enter full text";
            // 
            // btnEnablemtb
            // 
            this.btnEnablemtb.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEnablemtb.Location = new System.Drawing.Point(375, 298);
            this.btnEnablemtb.Name = "btnEnablemtb";
            this.btnEnablemtb.Size = new System.Drawing.Size(165, 91);
            this.btnEnablemtb.TabIndex = 2;
            this.btnEnablemtb.Text = "Enable masked text box";
            this.btnEnablemtb.UseVisualStyleBackColor = true;
            this.btnEnablemtb.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(291, 457);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(147, 67);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnConfirmEntry
            // 
            this.btnConfirmEntry.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirmEntry.Location = new System.Drawing.Point(176, 298);
            this.btnConfirmEntry.Name = "btnConfirmEntry";
            this.btnConfirmEntry.Size = new System.Drawing.Size(165, 91);
            this.btnConfirmEntry.TabIndex = 4;
            this.btnConfirmEntry.Text = "Confirm entry";
            this.btnConfirmEntry.UseVisualStyleBackColor = true;
            this.btnConfirmEntry.Click += new System.EventHandler(this.btnConfirmEntry_Click);
            // 
            // frmMakedTextBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1251, 654);
            this.Controls.Add(this.btnConfirmEntry);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnEnablemtb);
            this.Controls.Add(this.lblFullTextRequired);
            this.Controls.Add(this.mtbExercise);
            this.Name = "frmMakedTextBox";
            this.Text = "Maked Text Box";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MaskedTextBox mtbExercise;
        private System.Windows.Forms.Label lblFullTextRequired;
        private System.Windows.Forms.Button btnEnablemtb;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnConfirmEntry;
    }
}