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
    public partial class displayAllCourses : Form
    {
        public displayAllCourses()
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                //Show stored courses on the data grid:
                courseList.DataSource = ctx.Courses.Select(c => new
                {
                    c.CourseId,
                    c.Title,
                    c.Description,
                    c.Fee,
                    TrainerName = c.Trainer.Name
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
