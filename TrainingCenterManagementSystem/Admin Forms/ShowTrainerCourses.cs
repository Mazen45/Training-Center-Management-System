using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TrainingCenterManagementSystem.Models;

namespace TrainingCenterManagementSystem
{
    public partial class ShowTrainerCourses : Form
    {
        int tempId;
        public ShowTrainerCourses(int tId)
        {
            InitializeComponent();
             tempId = tId;

        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ShowTrainerCourses_Load(object sender, EventArgs e)
        {
            try
            {
                TCMSContext ctx = new TCMSContext();
                int trainerId = tempId;
                courseList.DataSource = ctx.Courses.Where(c => c.trainerId == trainerId).Select(c => new
                {
                    c.Title,
                    c.Description,
                    c.Fee,
                    Trainer=c.Trainer.Name
                }).ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
