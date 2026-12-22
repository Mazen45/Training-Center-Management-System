using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TrainingCenterManagementSystem.Models;
using static Azure.Core.HttpHeader;

namespace TrainingCenterManagementSystem
{
    public partial class addCourseForm : Form
    {
        public addCourseForm()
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
                MessageBox.Show("AddCourse: An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void addCourseBtn_Click(object sender, EventArgs e)
        {
            try
            {
                //Course title cannot be redundant.
                TCMSContext ctx = new TCMSContext();
                Course newCourse = new Course()
                {
                    Title = titleBx.Text,
                    Description = descriptionBx.Text,
                    Fee = Decimal.Parse(feeBx.Text),
                    trainerId = (int)trainerList.SelectedValue!

                };
                bool courseExists = ctx.Courses.Select(c => c.Title).Contains(newCourse.Title);
                if (courseExists)
                {
                    MessageBox.Show("This Course Already Exists",
                        "", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                else
                {
                    ctx.Courses.Add(newCourse);
                    ctx.SaveChanges();
                    MessageBox.Show("Course Added Successfully.", "Add New Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred.");
            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
