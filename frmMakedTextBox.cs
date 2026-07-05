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
    public partial class frmMakedTextBox : Form
    {
        public frmMakedTextBox()
        {
            InitializeComponent();
        }

        private void mtbExercise_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {
            mtbExercise.BeepOnError = true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            mtbExercise.Enabled = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnConfirmEntry_Click(object sender, EventArgs e)
        {
            if (!mtbExercise.MaskFull)
            {
                mtbExercise.Enabled = false;
                MessageBox.Show("Full entry is required!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else if (mtbExercise.MaskFull)
                MessageBox.Show("Accepted entry!", "Accepted", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
