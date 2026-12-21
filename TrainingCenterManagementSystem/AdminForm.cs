using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TrainingCenterManagementSystem
{
    public partial class adminForm : Form
    {
        public adminForm()
        {
            InitializeComponent();
        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void logoutBtn_Click(object sender, EventArgs e)
        {

        }

        private void adminDashBoardLabel_Click(object sender, EventArgs e)
        {

        }

        private void logoutBtn_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }

        private void createSecretaryBtn_Click(object sender, EventArgs e)
        {
            CreateSecretary secretaryForm = new CreateSecretary();
            secretaryForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            secretaryForm.Show();
        }

        private void updateSecretaryBtn_Click(object sender, EventArgs e)
        {
            UpdateSecretary updateForm = new UpdateSecretary();
            updateForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            updateForm.Show();
        }

        private void displaySecretaryAccountsBtn_Click(object sender, EventArgs e)
        {
            displaySecretaryAccountsForm displayForm = new displaySecretaryAccountsForm();
            displayForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            displayForm.Show();

        }
    }
}
