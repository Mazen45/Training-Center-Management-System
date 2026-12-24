using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TrainingCenterManagementSystem.Admin_Forms;
using TrainingCenterManagementSystem.Models;
using static Azure.Core.HttpHeader;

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

        private void addTrainerBtn_Click(object sender, EventArgs e)
        {
            addTrainerForm addTrainerForm = new addTrainerForm();
            addTrainerForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            addTrainerForm.Show();

        }

        private void updateTrainerBtn_Click(object sender, EventArgs e)
        {
            updateTrainer updateTrainerForm = new updateTrainer();
            updateTrainerForm.FormClosed += (s, args) => this.Show();
            this.Hide();
            updateTrainerForm.Show();
        }

        private void deleteTrainerBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new deleteTrainerForm());
        }

        private void searchForATrainerBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new Search());
        }

        private void addCourseBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new addCourseForm());
        }

        private void updateCourseBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new updateCourse());
        }

        private void deleteCourseBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new DeleteCourseForm());
        }

        private void searchCourseBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new SearchForCourse());
        }

        private void displayCourses_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new displayAllCourses());

        }

        private void displayTrainerCoursesBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new selectTrainer());
        }

        private void traineesPerCourseBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new reportTraineesPerCourse());
        }

        private void paymentsPerCourseBtn_Click(object sender, EventArgs e)
        {
            Helpers.openForm(this, new reportPaymentsPerCourse());
        }

        private void mostPopularCourseBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TCMSContext ctx = new TCMSContext();
                Course mostPopular = ctx.Courses.Include(c => c.Registrations)
                    .OrderByDescending(c => c.Registrations.Count()).First(); ;

                
                MessageBox.Show($"Most popular course: {mostPopular.Title}");
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
