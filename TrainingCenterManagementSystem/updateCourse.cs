using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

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
                var courses = ctx.Courses.Select(s => s.Title).ToList();
                updateList.DataSource = courses;
            }
            catch (Exception ex)
            {
                MessageBox.Show("UpdateCourses: An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                //Get the selected Course username and pass the Course object to the update form 

                TCMSContext ctx = new TCMSContext();
                Course c = ctx.Courses.Where(sec => sec.Title == updateList.SelectedItem.ToString()).Single();
                updateCourseInfoForm cform = new updateCourseInfoForm(c);
                cform.FormClosed += (s, args) =>
                {
                    updateList.DataSource = ctx.Courses.Select(c => c.Title).ToList();

                };
                Helpers.openForm(this, cform);


                ;

            }
            catch (Exception ex)
            {
                MessageBox.Show("UpdateSecretary: An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
