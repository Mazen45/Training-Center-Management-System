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
    public partial class updateTraineeInfo : Form
    {
        Trainee tempTrainee;

        public updateTraineeInfo(Trainee trainee)
        {
            InitializeComponent();
            tempTrainee = trainee;
            nameBx.Text = trainee.Name;
            addressBx.Text = trainee.Address;
            phoneBx.Text = trainee.Phone.ToString();
        }

        private void updateTraineeBtn_Click(object sender, EventArgs e)
        {
            try
            {

                //Update the selected Trainer
                TCMSContext ctx = new TCMSContext();
                Trainee? updatedTrainee = ctx.Trainees.Find(tempTrainee.Id);
                updatedTrainee.Name = nameBx.Text;
                updatedTrainee.Address = addressBx.Text;
                updatedTrainee.Phone = phoneBx.Text;
                ctx.SaveChanges();
                MessageBox.Show("Trainee Account Updated Successfully.", "Update Trainee Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();


            }
            catch (Exception ex)
            {

                MessageBox.Show("UpdateTraineeInfo: An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
