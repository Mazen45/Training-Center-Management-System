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
    public partial class ShowSearchedCourse : Form
    {
        public ShowSearchedCourse(List<Course> courses)
        {
            TCMSContext ctx = new TCMSContext();
            InitializeComponent();
            courseDisplay.DataSource = ctx.Courses.Select(c => new
            {
                c.CourseId,
                c.Title,
                c.Description,
                c.Fee,
                TrainerName = c.Trainer.Name
            }).ToList(); ;
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
