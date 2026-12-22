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
            TCMSContext ctx = new TCMSContext();
            try
            {
                ctx.Courses.Add(new Course()
                {
                    Title = titleBx.Text,
                    Description = descriptionBx.Text,
                    Fee = Decimal.Parse(feeBx.Text)
                });
                ctx.SaveChanges();
                MessageBox.Show("Course Added Successfully.", "Add New Course", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message,"An unexpected error occurred.");
            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
