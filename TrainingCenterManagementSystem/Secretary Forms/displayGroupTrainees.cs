using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using TrainingCenterManagementSystem.Models;

namespace TrainingCenterManagementSystem.Secretary_Forms
{
    public partial class displayGroupTrainees : Form
    {
        public displayGroupTrainees()
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                groupList.DisplayMember = "TrainingGroupId";
                groupList.ValueMember = "TrainingGroupId";
                groupList.DataSource = ctx.TrainingGroups.ToList();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void showTraineesBtn_Click(object sender, EventArgs e)
        {
            TrainingGroup? tg = groupList.SelectedItem as TrainingGroup;
            Helpers.openForm(this, new groupTraineesView(tg.TrainingGroupId));
        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
