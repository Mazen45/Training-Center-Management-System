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
    public partial class updateCourseInfoForm : Form
    {
        Course course;
        public updateCourseInfoForm(Course c)
        {
            InitializeComponent();
            course = c;

            //Show current data of the selected Course
            titleBx.Text = c.Title;
            descriptionBx.Text = c.Description;
            feeBx.Text = c.Fee.ToString();
            trainerList.DataSource = new TCMSContext().Trainers.ToList(); ;
        }



        private void updateBtn_Click_1(object sender, EventArgs e)
        {
            try
            {

                //Update the selected Course
                TCMSContext ctx = new TCMSContext();
                Course updatedCourse = ctx.Courses.Single(c => c.CourseId == course.CourseId);

                updatedCourse.Title = titleBx.Text;
                updatedCourse.Description = descriptionBx.Text;
                updatedCourse.Fee = Decimal.Parse(feeBx.Text);
                updatedCourse.trainerId = (trainerList.SelectedItem as Trainer).Id;

                ctx.SaveChanges();
                MessageBox.Show("Course Updated Successfully.", "Update Course Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();



            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
