using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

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
        }



        private void updateBtn_Click_1(object sender, EventArgs e)
        {
            try
            {

                //Update the selected secretary
                TCMSContext ctx = new TCMSContext();
                Course updatedCourse = ctx.Courses.Single(c => c.Title == course.Title);

                updatedCourse.Title = titleBx.Text;
                updatedCourse.Description = descriptionBx.Text;
                updatedCourse.Fee = Decimal.Parse(feeBx.Text);
                
                ctx.SaveChanges();
                MessageBox.Show("Course Updated Successfully.", "Update Course Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();



            }
            catch (Exception ex)
            {

                MessageBox.Show("UpdateSecretaryInfo: An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
