using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TrainingCenterManagementSystem
{
    public partial class updateCourseInfoForm : Form
    {
        Course updatedCourse;
        public updateCourseInfoForm(Course c)
        {
            InitializeComponent();
            updatedCourse = c;

            //Show current data of the selected Course
            titleBx.Text = c.Title;
            addressBx.Text = c.Description;
            FeeBx.Text = c.Fee;
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            try
            {

                //Update the selected secretary
                TCMSContext ctx = new TCMSContext();
                Secretary updatedSec = ctx.Secretaries.Single(s => s.Username == secretary.Username);

                updatedSec.Name = titleBx.Text;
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
    }
}
