using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TrainingCenterManagementSystem.Models;

namespace TrainingCenterManagementSystem.Admin_Forms
{
    public partial class reportTraineesPerCourse : Form
    {
        public reportTraineesPerCourse()
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                //Display the number of registrations of each course
                traineePerCourseDisplay.DataSource = ctx.Courses.Include(c=>c.Registrations).Select(c => new
                {
                    Course = c.Title,
                    NumberOfTrainees = c.Registrations.Count()
                }).ToList();
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
