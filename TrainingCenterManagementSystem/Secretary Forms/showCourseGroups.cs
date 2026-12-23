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
    public partial class showCourseGroups : Form
    {
        public showCourseGroups(int cid)
        {
            TCMSContext ctx = new TCMSContext();
            InitializeComponent();
            try
            {
                courseGroupList.DataSource = ctx.TrainingGroups.Where(t => t.CourseId == cid).Select(g => new
                {
                    Course = g.Course.Title,
                    TrainingGroup = g.TrainingGroupId, 
                    Duration = g.Time,
                    Room = g.Room

                }).ToList();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
