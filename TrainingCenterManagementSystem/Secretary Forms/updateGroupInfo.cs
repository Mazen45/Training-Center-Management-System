using Microsoft.VisualBasic.Devices;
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
    public partial class updateGroupInfo : Form
    {
        TrainingGroup? tempGid;
        public updateGroupInfo(TrainingGroup g)
        {
            InitializeComponent();
            tempGid = g;

            //Show current data of the selected Training group
            timeBx.Text = g.Time;
            roomBx.Text = g.Room;
            courseList.DisplayMember = "Title";
            courseList.ValueMember = "CourseId";
            courseList.DataSource = new TCMSContext().Courses.ToList(); ;
        }

        private void updateGroupInfo_Load(object sender, EventArgs e)
        {

        }

        private void updateTrainingGroupBtn_Click(object sender, EventArgs e)
        {
            try
            {

                //Update the selected Group
                TCMSContext ctx = new TCMSContext();
                TrainingGroup  updatedGroup = ctx.TrainingGroups.Single(g => g.TrainingGroupId == tempGid.TrainingGroupId);

                updatedGroup.Time = timeBx.Text;
                updatedGroup.Room = roomBx.Text;
                updatedGroup.CourseId = (courseList.SelectedItem as Course).CourseId;

                ctx.SaveChanges();
                MessageBox.Show("Group Updated Successfully.", "Update Group Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();



            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
