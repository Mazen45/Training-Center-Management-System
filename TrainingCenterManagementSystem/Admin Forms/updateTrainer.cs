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
    public partial class updateTrainer : Form
    {
        public updateTrainer()
        {
            InitializeComponent();
            TCMSContext ctx = new TCMSContext();

            try
            {
                var trainerList = ctx.Trainers.Select(t => t).ToList();
                updateList.DataSource = trainerList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("UpdateTrainer: An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void updateList_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void updateBtn_Click(object sender, EventArgs e)
        {

            try
            {
                //Get the selected Trainer username and pass the secretary object to the update form 
                TCMSContext ctx = new TCMSContext();
                Trainer? selectedTrainer = updateList.SelectedItem as Trainer;
                if (selectedTrainer is null)
                {
                    MessageBox.Show("Please Select a Trainer before preceeding", "Select a Trainer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;

                }
                Trainer? tr = ctx.Trainers.Find(selectedTrainer.Id);
                Helpers.openForm(this, new updateTrainerInfo(tr));
                //else
                //{
                //    Trainer tr = ctx.Trainers.Where(t => t.Id == selectedTrainer.Id).Single();

                //    Helpers.openForm(this, new updateTrainerInfo(tr));

                //}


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
    }
}
