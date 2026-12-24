using Microsoft.EntityFrameworkCore;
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
    public partial class showRemainingBalance : Form
    {
        public showRemainingBalance(int rid)
        {
            InitializeComponent();
           // try
           // {
                TCMSContext ctx = new TCMSContext();

                var reg = ctx.Registrations.Include(r => r.Course).First(r => r.Id == rid);
                ctx.Entry(reg).Collection(r => r.Payments).Load();
                decimal totalPayments = reg.Payments.Select(p => p.Amount).Sum();
                balanceList.DataSource = new[]
                {
                    new
                    {
                        Course = reg.Course.Title,
                        reg.Course.Fee,
                        Paid = totalPayments,
                        Remaining = reg.Course.Fee - totalPayments

                    }

                };

            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.Message);
            //}
        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
