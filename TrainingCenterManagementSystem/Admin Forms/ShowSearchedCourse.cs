using Microsoft.EntityFrameworkCore;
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
            Course targetCourse = courses.First();
            var coursesList = ctx.Courses.Include(c => c.Trainer)
                .Where(c => c.CourseId == targetCourse.CourseId).Select(c => new
                {
                    c.CourseId,
                    c.Title,
                    c.Description,
                    c.Fee,
                    TrainerName = c.Trainer.Name
                }).ToList();
            courseDisplay.DataSource = coursesList;
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
