using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TrainingCenterManagementSystem.Models;

namespace TrainingCenterManagementSystem.Secretary_Forms
{
    public partial class assignTraineeToGroup : Form
    {
        TCMSContext ctx = new TCMSContext();

        public assignTraineeToGroup()
        {
            InitializeComponent();
            try
            {
                traineeList.DataSource = ctx.Trainees.ToList();
                traineeList.DisplayMember = "Name";
                traineeList.ValueMember = "Id";



            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void showGroupsBtn_Click(object sender, EventArgs e)
        {
            var selectedTrainee = traineeList.SelectedItem as Trainee;
            var selectedCourse = courseList.SelectedItem as Course;
            bool hasGroups = ctx.TrainingGroups.Any(t => t.CourseId == selectedCourse.CourseId);
            if (!hasGroups)
            {
                MessageBox.Show("No Training Groups Available.");
                return;
            }
            Helpers.openForm(this, new selectGroup(selectedTrainee.Id, selectedCourse.CourseId, selectedTrainee.Name, selectedCourse.Title));
        }

        private void traineeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                TCMSContext ctx = new TCMSContext();
                var selectedTrainee = traineeList.SelectedItem as Trainee;
                courseList.DisplayMember = "Title";
                courseList.ValueMember = "CourseId";
                var courses = ctx.Registrations.Where(r => r.TraineeId == selectedTrainee.Id)
                    .Select(t => t.Course)
                    .ToList();

                courseList.DataSource = courses;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void courseList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
