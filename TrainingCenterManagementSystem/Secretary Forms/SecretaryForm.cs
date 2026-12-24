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

        private void searchTraineeBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new searchForTrainee());
        }

        private void displayTraineeCoursesBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new selectTrainee());
        }

        private void createTrainingGroupBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new createTrainingGroup());
        }

        private void updateTrainingGroupBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new selectTrainingGroup());
        }

        private void displayCourseGroupsBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new displayCourseGroupsSelection());
        }

        private void registerTraineeBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new registerTraineeToCourse());
        }

        private void secTraineesPerCourseBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new displayTraineePerCourse());
        }

        private void displayUnassignedTraineesBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new displayUnassignedTrainees());
        }

        private void assignTraineeToGroupBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new assignTraineeToGroup());

        }

        private void removeTraineeFromGroupBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new removeTraineeFromGroup());
        }

        private void displayGroupTraineesBtn_Click(object sender, EventArgs e)
        {


        }

        private void displayTraineeGroupsBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new displayTraineeGroups());

        }

        private void displayGroupTraineesBtn_Click_1(object sender, EventArgs e)
        {
            Helpers.openForm(this, new displayGroupTrainees());
        }

        private void addNewPaymentBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new addPaymentSelection());
        }

        private void displayTraineePaymentsBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new selectTraineeCourse());
        }

        private void displayPaymentBalanceBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new selectRegistrationRemainingBalance());
        }
    }
}
