using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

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
                var trainerList = ctx.Trainers.Select(t => t.Name);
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

        }
    }
}
