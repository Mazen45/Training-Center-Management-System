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
    public partial class selectTrainee : Form
    {
        Trainee? trainee;

        public selectTrainee()
        {
            InitializeComponent();
            try
            {

                TCMSContext ctx = new TCMSContext();
                traineeList.DisplayMember = "Name";
                traineeList.ValueMember = "Id";

                traineeList.DataSource = ctx.Trainees.ToList();



            }
            catch (Exception ex)
            {
                //"UpdateCourse: An Unexpected Error Occurred, Please Try Again"
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void showCoursesBtn_Click(object sender, EventArgs e)
        {
            trainee = traineeList.SelectedItem as Trainee;
            Helpers.openForm(this, new displayTraineeCourses(trainee.Id));
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
