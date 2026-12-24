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
    public partial class removeTraineeFromGroup : Form
    {
        TCMSContext ctx = new TCMSContext();
        public removeTraineeFromGroup()
        {
            InitializeComponent();
            try
            {
                traineeList.DisplayMember = "Name";
                traineeList.ValueMember = "Id";
                traineeList.DataSource = ctx.Trainees.ToList();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void removeBtn_Click(object sender, EventArgs e)
        {
            try
            {
                int traineeId = (traineeList.SelectedItem as Trainee).Id;
                TrainingGroup? tg = groupList.SelectedItem as TrainingGroup;
                if (tg is null)
                {
                    MessageBox.Show("No Training Group is Chosen");
                    return;
                }
                ctx.Trainees.Include(t => t.TrainingGroups).Single(t => t.Id == traineeId)
                    .TrainingGroups.Remove(tg!);
                ctx.SaveChanges();

                MessageBox.Show("Training group removed successfully");
                loadGroups();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }

        private void traineeList_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {

                //Display the groups of the selected trainee
                loadGroups();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
        private void loadGroups()
        {
            int traineeId = (traineeList.SelectedItem as Trainee).Id;

            groupList.DisplayMember = "TrainingGroupId";
            groupList.ValueMember = "TrainingGroupId";
            groupList.DataSource = ctx.Trainees.Include(t => t.TrainingGroups)
                .Single(t => t.Id == traineeId)
                .TrainingGroups.ToList();
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
