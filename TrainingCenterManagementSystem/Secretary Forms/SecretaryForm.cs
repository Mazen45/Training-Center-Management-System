using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TrainingCenterManagementSystem.Secretary_Forms;

namespace TrainingCenterManagementSystem
{
    public partial class SecretaryForm : Form
    {
        public SecretaryForm()
        {
            InitializeComponent();
        }

        private void tableLayoutPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void addNewTraineeBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new addTraineeForm());
        }

        private void updateTraineeInfoBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new updateTraineeSelection());
        }
    }
}
