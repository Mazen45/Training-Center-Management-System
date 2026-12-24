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
    public partial class displayTraineeGroups : Form
    {
        public displayTraineeGroups()
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                traineeList.DisplayMember = "Name";
                traineeList.ValueMember = "Id";
                traineeList.DataSource = ctx.Trainees.ToList();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void showGroupsBtn_Click(object sender, EventArgs e)
        {
            Trainee? trainee = traineeList.SelectedItem as Trainee;
            Helpers.openForm(this, new traineeGroupsView(trainee.Id));
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
