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
    public partial class createTrainingGroup : Form
    {
        public createTrainingGroup()
        {
            InitializeComponent();
            TCMSContext ctx = new TCMSContext();
            courseList.DisplayMember = "Title";
            courseList.ValueMember = "CourseId";
            courseList.DataSource = ctx.Courses.ToList();

        }

        private void addTrainingGroupBtn_Click(object sender, EventArgs e)
        {
            try
            {
                Course? gCourse = courseList.SelectedItem as Course;
                if (gCourse is null)
                {
                    MessageBox.Show("Please select a course first.");
                    return;
                }
                TCMSContext ctx = new TCMSContext();
                ctx.TrainingGroups.Add(new TrainingGroup()
                {
                    Time = timeBx.Text,
                    Room = roomBx.Text,
                    CourseId = gCourse.CourseId

                });
                ctx.SaveChanges();
                MessageBox.Show("Training Group Added Successfully.");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message);
            }

        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
