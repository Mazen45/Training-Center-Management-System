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
    public partial class updateSecretaryInfo : Form
    {
        Secretary secretary;
        public updateSecretaryInfo(Secretary s)
        {
            InitializeComponent();
            secretary = s;
            
            //Show current data of the selected secretary
            nameBx.Text = s.Name;
            addressBx.Text = s.Address;
            secretaryUsername.Text = s.Username;
            secretaryPswd.Text = s.Password;
        }

        private void updateSecretaryBtn_Click(object sender, EventArgs e)
        {
            try
            {

                //Update the selected secretary
                TCMSContext ctx = new TCMSContext();
                Secretary updatedSec = ctx.Secretaries.Single(s => s.Username == secretary.Username);

                updatedSec.Name = nameBx.Text;
                updatedSec.Address = addressBx.Text;
                updatedSec.Username = secretaryUsername.Text;
                updatedSec.Password = secretaryPswd.Text;
                ctx.SaveChanges();
                MessageBox.Show("Account Updated Successfully.", "Update Secretary Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();



            }
            catch (Exception ex)
            {
                
                MessageBox.Show("UpdateSecretaryInfo: An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }




        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
