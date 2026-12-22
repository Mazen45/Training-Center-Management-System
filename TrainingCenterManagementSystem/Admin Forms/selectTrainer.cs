using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TrainingCenterManagementSystem.Models;

namespace TrainingCenterManagementSystem
{
    public partial class selectTrainer : Form
    {
        Trainer? trainer;
        public selectTrainer()
        {
            InitializeComponent();

            try
            {

                TCMSContext ctx = new TCMSContext();
                trainerList.DisplayMember = "Name";
                trainerList.ValueMember = "Id";

                trainerList.DataSource = ctx.Trainers.ToList();



            }
            catch (Exception ex)
            {
                //"UpdateCourse: An Unexpected Error Occurred, Please Try Again"
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void showCoursesBtn_Click(object sender, EventArgs e)
        {
            trainer = trainerList.SelectedItem as Trainer;
            Helpers.openForm(this, new ShowTrainerCourses(trainer.Id));
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
