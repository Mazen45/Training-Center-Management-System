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
    public partial class registerTraineeToCourse : Form
    {
        public registerTraineeToCourse()
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                courseList.DisplayMember = "Title";
                courseList.ValueMember = "CourseId";
                courseList.DataSource = ctx.Courses.ToList();
                traineeList.DisplayMember = "Name";
                traineeList.ValueMember = "Id";


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void registerBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TCMSContext ctx = new TCMSContext();


            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }


        }

        private void backBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
