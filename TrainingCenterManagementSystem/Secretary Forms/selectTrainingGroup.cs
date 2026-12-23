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
    public partial class selectTrainingGroup : Form
    {
        public selectTrainingGroup()
        {
            TCMSContext ctx = new TCMSContext();
            InitializeComponent();
            trainingGroupList.DisplayMember = "TrainingGroupId";
            trainingGroupList.ValueMember = "TrainingGroupId";
            trainingGroupList.DataSource = ctx.TrainingGroups.ToList();
        }

        private void updateGroupBtn_Click(object sender, EventArgs e)
        {
            var group = (trainingGroupList.SelectedItem as TrainingGroup);
            if (group is null)
            {
                MessageBox.Show("Please choose a training group first");
                return;
            }
            Helpers.openForm(this, new updateGroupInfo(group));
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
