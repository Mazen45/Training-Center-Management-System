using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static Azure.Core.HttpHeader;

namespace TrainingCenterManagementSystem
{
    public partial class addCourseForm : Form
    {
        public addCourseForm()
        {
            InitializeComponent();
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
                    Fee = Decimal.Parse(feeBx.Text)
                };
                bool courseExists = ctx.Courses.Select(c => c.Title).Contains(newCourse.Title);
                if (courseExists)
                {
                    MessageBox.Show("This Course Already Exists",
                        "Invalid Username", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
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
