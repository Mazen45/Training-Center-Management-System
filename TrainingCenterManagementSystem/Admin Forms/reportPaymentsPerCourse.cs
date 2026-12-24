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
                paymentPerCourseDisplay.DataSource = ctx.Courses
                    .Include(c => c.Registrations)
                    .ThenInclude(r => r.Payments)
                    .Select(c => new
                    {
                        Course = c.Title,
                        NumberOfPayments = c.Registrations.Select(r => r.Payments).Count()
                    }).ToList()
                    ;
            }catch(Exception ex)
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
