using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApps.Properties;

namespace WindowsFormsApps
{
    public partial class frmPictureBoxExercise : Form
    {
        public frmPictureBoxExercise()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ChangeImage(RadioButton rbutton)
        {
            switch(rbutton.Tag)
            {
                case ("Boy"):
                    pbExercise.Image = Resources.Boy;
                    lblExercise.Text = "Boy";
                    break;
                case ("Girl"):
                    pbExercise.Image = Resources.Girl;
                    lblExercise.Text = "Girl";
                    break;
                case ("Book"):
                    pbExercise.Image = Resources.Book;
                    lblExercise.Text = "Book";
                    break;
                case ("Pen"):
                    pbExercise.Image = Resources.Pen;
                    lblExercise.Text = "Pen";
                    break;
            }
        }

        private void rbBoy_CheckedChanged(object sender, EventArgs e)
        {
            ChangeImage((RadioButton)sender);
        }

        private void rbGirl_CheckedChanged(object sender, EventArgs e)
        {
            ChangeImage((RadioButton)sender);
        }

        private void rbBook_CheckedChanged(object sender, EventArgs e)
        {
            ChangeImage((RadioButton)sender);
        }

        private void rbPen_CheckedChanged(object sender, EventArgs e)
        {
            ChangeImage((RadioButton)sender);
        }
    }
}
