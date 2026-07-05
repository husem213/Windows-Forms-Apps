namespace WindowsFormsApps
{
    partial class frmComboBox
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
            this.pbComboBoxExercise = new System.Windows.Forms.PictureBox();
            this.lblText = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cbChoices = new System.Windows.Forms.ComboBox();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pbComboBoxExercise)).BeginInit();
            this.SuspendLayout();
            // 
            // pbComboBoxExercise
            // 
            this.pbComboBoxExercise.Image = global::WindowsFormsApps.Properties.Resources.Tent;
            this.pbComboBoxExercise.Location = new System.Drawing.Point(314, 116);
            this.pbComboBoxExercise.Name = "pbComboBoxExercise";
            this.pbComboBoxExercise.Size = new System.Drawing.Size(589, 369);
            this.pbComboBoxExercise.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pbComboBoxExercise.TabIndex = 0;
            this.pbComboBoxExercise.TabStop = false;
            // 
            // lblText
            // 
            this.lblText.AutoSize = true;
            this.lblText.Font = new System.Drawing.Font("Sansita One", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblText.Location = new System.Drawing.Point(565, 68);
            this.lblText.Name = "lblText";
            this.lblText.Size = new System.Drawing.Size(69, 32);
            this.lblText.TabIndex = 1;
            this.lblText.Text = "Boy";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Sansita One", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(308, 510);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(246, 32);
            this.label1.TabIndex = 2;
            this.label1.Text = "Change picture:";
            // 
            // cbChoices
            // 
            this.cbChoices.FormattingEnabled = true;
            this.cbChoices.Items.AddRange(new object[] {
            "Boy",
            "Girl",
            "Book",
            "Pen"});
            this.cbChoices.Location = new System.Drawing.Point(560, 510);
            this.cbChoices.Name = "cbChoices";
            this.cbChoices.Size = new System.Drawing.Size(121, 28);
            this.cbChoices.TabIndex = 3;
            this.cbChoices.SelectedIndexChanged += new System.EventHandler(this.cbChoices_SelectedIndexChanged);
            // 
            // btnAddItem
            // 
            this.btnAddItem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddItem.Location = new System.Drawing.Point(395, 577);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(159, 63);
            this.btnAddItem.TabIndex = 4;
            this.btnAddItem.Text = "Add Item";
            this.btnAddItem.UseVisualStyleBackColor = true;
            this.btnAddItem.Click += new System.EventHandler(this.btnAddItem_Click);
            // 
            // btnClose
            // 
            this.btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClose.Location = new System.Drawing.Point(630, 577);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(159, 63);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // frmComboBox
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1248, 675);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnAddItem);
            this.Controls.Add(this.cbChoices);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblText);
            this.Controls.Add(this.pbComboBoxExercise);
            this.Name = "frmComboBox";
            this.Text = "Combo box exercise";
            this.Load += new System.EventHandler(this.frmComboBox_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pbComboBoxExercise)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pbComboBoxExercise;
        private System.Windows.Forms.Label lblText;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cbChoices;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnClose;
    }
}