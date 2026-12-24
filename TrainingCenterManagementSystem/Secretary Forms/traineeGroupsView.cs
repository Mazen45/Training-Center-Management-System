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
    public partial class traineeGroupsView : Form
    {
        public traineeGroupsView(int tid)
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                Trainee? trainee = ctx.Trainees.Single(t => t.Id == tid);
                ctx.Entry(trainee).Collection(t => t.TrainingGroups).Load();
                groupList.DataSource = trainee.TrainingGroups.Select(t => new
                {
                    Course = ctx.Courses.Where(c => c.CourseId == t.CourseId).Select(c=>c.Title).First(),
                    t.Time,
                    t.Room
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
