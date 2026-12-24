using Microsoft.EntityFrameworkCore;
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
    public partial class displayPaymentOnTraineeCourse : Form
    {
        public displayPaymentOnTraineeCourse(int cid, int tid)
        {
            InitializeComponent();
            TCMSContext ctx = new TCMSContext();

            var regs = ctx.Registrations.Include(r => r.Payments)
                .Where(r => r.CourseId == cid && r.TraineeId == tid)
                .ToList();
            var payments = regs.SelectMany(r => r.Payments);
            paymentList.DataSource = payments.Select(p => new
            {
                p.PaymentId,
                Date = p.PaymentDate,
                p.Amount

            }).ToList();
            

        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
