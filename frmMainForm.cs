using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApps
{
    public partial class frmMainForm : Form
    {
        public frmMainForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form MyForm = new frmTextBox();
            MyForm.Show();
        }

        private void btnPictureBoxExercise_Click(object sender, EventArgs e)
        {
            Form MyForm = new frmPictureBoxExercise();
            MyForm.Show();
        }

        private void btnMaskedTextBox_Click(object sender, EventArgs e)
        {
            Form MyForm = new frmMakedTextBox();
            MyForm.Show();
        }

        private void btnComboBox_Click(object sender, EventArgs e)
        {
            Form MyForm = new frmComboBox();
            MyForm.Show();
        }
    }
}
