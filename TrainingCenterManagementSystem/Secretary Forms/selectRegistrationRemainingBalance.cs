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
    public partial class selectRegistrationRemainingBalance : Form
    {
        public selectRegistrationRemainingBalance()
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();

                registrationList.DisplayMember = "Registration";
                registrationList.ValueMember = "Id";
                registrationList.DataSource = ctx.Registrations.Select(r => new
                {
                    r.Id,
                    Registration = r.Trainee.Name + " - " + r.Course.Title
                }).ToList();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void showBalanceBtn_Click(object sender, EventArgs e)
        {
            int r = (int)registrationList.SelectedValue!;
            Helpers.openForm(this, new showRemainingBalance(r));
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
