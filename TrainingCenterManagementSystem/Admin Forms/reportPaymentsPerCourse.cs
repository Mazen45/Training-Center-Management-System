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
    public partial class reportPaymentsPerCourse : Form
    {
        public reportPaymentsPerCourse()
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                ctx.Courses.Include(c => c.Registrations)
                           .ThenInclude(r => r.Payments);

                //Calculate the sum of payemnts of each course.
                paymentPerCourseDisplay.DataSource = ctx.Courses
                    .Select(c => new
                    {
                        Course = c.CourseId,
                        TotalPayments = c.Registrations
                        .SelectMany(r => r.Payments)
                        .Select(p => p.Amount).Sum()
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
