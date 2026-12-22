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
    public partial class updateCourse : Form
    {
        public updateCourse()
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                updateList.DisplayMember = "Title";
                updateList.ValueMember = "CourseId";
                updateList.DataSource= ctx.Courses.ToList();
            }
            catch (Exception ex)
            {
                //"UpdateCourse: An Unexpected Error Occurred, Please Try Again"
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                //Get the selected Course username and pass the Course object to the update form 

                TCMSContext ctx = new TCMSContext();
                Course? course = updateList.SelectedItem as Course;
                Course c = ctx.Courses.Where(cs => cs.CourseId == course.CourseId).Single();
                updateCourseInfoForm cform = new updateCourseInfoForm(c);
                cform.FormClosed += (s, args) =>
                {
                    updateList.DataSource = ctx.Courses.ToList();

                };
                Helpers.openForm(this, cform);


                

            }
            catch (Exception ex)
            {
                MessageBox.Show("UpdateCourse: An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
