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
    public partial class displayUnassignedTrainees : Form
    {
        public displayUnassignedTrainees()
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                courseList.DisplayMember = "Title";
                courseList.ValueMember = "CourseId";
                courseList.DataSource = ctx.Courses.ToList();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showBtn_Click(object sender, EventArgs e)
        {
            int id = (int)courseList.SelectedValue!;
            Helpers.openForm(this, new unassignedTraineesView(id));
        }
    }
}
