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
    public partial class addPaymentInfo : Form
    {
        int registrationId;
        public addPaymentInfo(int regId)
        {
            InitializeComponent();
            registrationId = regId;
        }

        private void addPaymentBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TCMSContext ctx = new TCMSContext();
                Payment newPayment = new Payment()
                {
                    PaymentDate = dateTimePicker1.Value.Date,
                    Amount = Decimal.Parse(amountBx.Text)
                };
                var registration = ctx.Registrations.Include(r => r.Payments)
                    .Single(r => r.Id == registrationId);
                registration.Payments.Add(newPayment);
                ctx.SaveChanges();
                MessageBox.Show("Payment Added successfully");

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
