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
    public partial class displayCourseGroupsSelection : Form
    {
        Course? c;
        public displayCourseGroupsSelection()
        {
            TCMSContext ctx = new TCMSContext();
            InitializeComponent();
            try
            {
                courseList.DisplayMember = "Title";
                courseList.ValueMember = "CourseId";
                courseList.DataSource = ctx.Courses.ToList();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void showGroupsBtn_Click(object sender, EventArgs e)
        {
            c = courseList.SelectedItem as Course;
            Helpers.openForm(this, new showCourseGroups(c.CourseId));
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
