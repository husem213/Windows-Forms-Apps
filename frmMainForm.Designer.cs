namespace WindowsFormsApps
{
    partial class frmMainForm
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
            this.btnTextBox = new System.Windows.Forms.Button();
            this.btnPictureBoxExercise = new System.Windows.Forms.Button();
            this.btnMaskedTextBox = new System.Windows.Forms.Button();
            this.btnComboBox = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnTextBox
            // 
            this.btnTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnTextBox.Location = new System.Drawing.Point(107, 109);
            this.btnTextBox.Name = "btnTextBox";
            this.btnTextBox.Size = new System.Drawing.Size(171, 81);
            this.btnTextBox.TabIndex = 0;
            this.btnTextBox.Text = "Textbox";
            this.btnTextBox.UseVisualStyleBackColor = true;
            this.btnTextBox.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnPictureBoxExercise
            // 
            this.btnPictureBoxExercise.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnPictureBoxExercise.Location = new System.Drawing.Point(345, 109);
            this.btnPictureBoxExercise.Name = "btnPictureBoxExercise";
            this.btnPictureBoxExercise.Size = new System.Drawing.Size(161, 81);
            this.btnPictureBoxExercise.TabIndex = 1;
            this.btnPictureBoxExercise.Text = "Picture box exercise";
            this.btnPictureBoxExercise.UseVisualStyleBackColor = true;
            this.btnPictureBoxExercise.Click += new System.EventHandler(this.btnPictureBoxExercise_Click);
            // 
            // btnMaskedTextBox
            // 
            this.btnMaskedTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnMaskedTextBox.Location = new System.Drawing.Point(581, 109);
            this.btnMaskedTextBox.Name = "btnMaskedTextBox";
            this.btnMaskedTextBox.Size = new System.Drawing.Size(161, 81);
            this.btnMaskedTextBox.TabIndex = 2;
            this.btnMaskedTextBox.Text = "Masked text box";
            this.btnMaskedTextBox.UseVisualStyleBackColor = true;
            this.btnMaskedTextBox.Click += new System.EventHandler(this.btnMaskedTextBox_Click);
            // 
            // btnComboBox
            // 
            this.btnComboBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.btnComboBox.Location = new System.Drawing.Point(819, 109);
            this.btnComboBox.Name = "btnComboBox";
            this.btnComboBox.Size = new System.Drawing.Size(161, 81);
            this.btnComboBox.TabIndex = 3;
            this.btnComboBox.Text = "Combo box";
            this.btnComboBox.UseVisualStyleBackColor = true;
            this.btnComboBox.Click += new System.EventHandler(this.btnComboBox_Click);
            // 
            // frmMainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1208, 595);
            this.Controls.Add(this.btnComboBox);
            this.Controls.Add(this.btnMaskedTextBox);
            this.Controls.Add(this.btnPictureBoxExercise);
            this.Controls.Add(this.btnTextBox);
            this.Name = "frmMainForm";
            this.Text = "Windows Forms Apps";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btnTextBox;
        private System.Windows.Forms.Button btnPictureBoxExercise;
        private System.Windows.Forms.Button btnMaskedTextBox;
        private System.Windows.Forms.Button btnComboBox;
    }
}

