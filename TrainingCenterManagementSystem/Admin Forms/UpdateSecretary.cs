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
    public partial class UpdateSecretary : Form
    {
        public UpdateSecretary()
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                var secretaries = ctx.Secretaries.Select(s => s.Username).ToList();
                updateList.DataSource = secretaries;
            }
            catch (Exception ex)
            {
                MessageBox.Show("UpdateSecretary: An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void updateBtn_Click_1(object sender, EventArgs e)
        {
            try
            {
                //Get the selected Secretary username and pass the secretary object to the update form 
                TCMSContext ctx = new TCMSContext();
                Secretary s = ctx.Secretaries.Where(sec => sec.Username == updateList.SelectedItem.ToString()).Single();

                updateSecretaryInfo Sform = new updateSecretaryInfo(s);
                Sform.FormClosed += (s, args) =>
                {
                    updateList.DataSource = ctx.Secretaries.Select(s => s.Username).ToList();

                };
                Helpers.openForm(this, Sform);


            }
            catch (Exception ex)
            {
                MessageBox.Show("UpdateSecretary: An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }



        }

        private void cancelBtn_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
