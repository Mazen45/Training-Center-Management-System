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
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                //Get the selected Course username and pass the Course object to the update form 

                TCMSContext ctx = new TCMSContext();
                Course c = ctx.Courses.Where(sec => sec.Title == updateList.SelectedItem.ToString()).Single();
                Helpers.openForm(this, new updateCourseInfoForm(c));


            }
            catch (Exception ex)
            {
                MessageBox.Show("UpdateSecretary: An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
