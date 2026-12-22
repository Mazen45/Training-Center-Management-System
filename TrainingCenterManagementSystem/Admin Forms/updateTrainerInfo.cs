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
    public partial class updateTrainerInfo : Form
    {
        Trainer tempTrainer;
        public updateTrainerInfo(Trainer trainer)
        {
            InitializeComponent();
            tempTrainer = trainer;
            nameBx.Text = trainer.Name;
            addressBx.Text = trainer.Address;
            salaryBx.Text = trainer.Salary.ToString();


        }



        private void updateTrainerBtn_Click_1(object sender, EventArgs e)
        {

            try
            {

                //Update the selected Trainer
                TCMSContext ctx = new TCMSContext();
                Trainer? updatedTrainer = ctx.Trainers.Find(tempTrainer.Id);
                updatedTrainer.Name = nameBx.Text;
                updatedTrainer.Address = addressBx.Text;
                updatedTrainer.Salary = Convert.ToDecimal(salaryBx.Text);
                ctx.SaveChanges();
                MessageBox.Show("Trainer Account Updated Successfully.", "Update Trainer Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();


            }
            catch (Exception ex)
            {

                MessageBox.Show("UpdateTrainerInfo: An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
