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
    public partial class selectTraineeCourse : Form
    {
        public selectTraineeCourse()
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                courseList.DisplayMember = "Title";
                courseList.ValueMember = "CourseId";
                courseList.DataSource = ctx.Courses.ToList();
                traineeList.DisplayMember = "Name";
                traineeList.ValueMember = "Id";
                traineeList.DataSource = ctx.Trainees.ToList();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ShowPaymentsBtn_Click(object sender, EventArgs e)
        {
            int tid = (int)(traineeList.SelectedItem as Trainee).Id;
            int cid = (int)(courseList.SelectedItem as Course).CourseId;
            Helpers.openForm(this, new displayPaymentOnTraineeCourse(cid,tid));
        }

        private void traineeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                //Courses of each trainee are updated dynamically based on the selected trainee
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
    }
}
