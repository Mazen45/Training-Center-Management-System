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
    public partial class SearchForCourse : Form
    {
        public SearchForCourse()
        {
            InitializeComponent();
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TCMSContext ctx = new TCMSContext();
                List<Course> courseMatch = ctx.Courses.Where(c => c.Title == nameBx.Text).ToList();
                if (!courseMatch.Any())
                {
                    MessageBox.Show("No Courses with the provided Title.");
                }
                else
                {
                    Helpers.openForm(this, new ShowSearchedCourse(courseMatch));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SearchForTrainer: An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
