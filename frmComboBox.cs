using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApps.Properties;

namespace WindowsFormsApps
{
    public partial class frmComboBox : Form
    {
        public frmComboBox()
        {
            InitializeComponent();
        }

        private void frmComboBox_Load(object sender, EventArgs e)
        {
            cbChoices.SelectedIndex = 0;
        }

        private void ChangeImage(ComboBox cBox)
        {
            switch (cBox.SelectedIndex) 
            {
                case (0):
                    pbComboBoxExercise.Image = Resources.Boy;
                    lblText.Text = "Boy";
                    break;
                case (1):
                    pbComboBoxExercise.Image = Resources.Girl;
                    lblText.Text = "Girl";
                    break;
                case (2):
                    pbComboBoxExercise.Image = Resources.Book;
                    lblText.Text = "Book";
                    break;
                case (3):
                    pbComboBoxExercise.Image = Resources.Pen;
                    lblText.Text = "Pen";
                    break;
                default:
                    lblText.Text = "Item";
                    pbComboBoxExercise.Image = Resources.Tent;
                    break;
            }
        }

        private void cbChoices_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChangeImage((ComboBox)sender);
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            cbChoices.Items.Add("Items");
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
