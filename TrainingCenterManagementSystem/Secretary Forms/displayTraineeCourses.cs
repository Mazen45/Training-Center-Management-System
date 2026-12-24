using Microsoft.EntityFrameworkCore;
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
    public partial class displayTraineeCourses : Form
    {
        public displayTraineeCourses(int traineeId)
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                //Show stored courses on the data grid:
                //Courses registered by a trainee
                courseList.DataSource = ctx.Trainees
                    .Include(t => t.Registrations)
                    .ThenInclude(r => r.Course)
                    .ThenInclude(c => c.Trainer)
                    .Where(t => t.Id == traineeId)
                    .SelectMany(c => c.Registrations).Select(c => new
                    {
                        c.Course.CourseId,
                        c.Course.Title,
                        c.Course.Description,
                        c.Course.Fee,
                        TrainerName = c.Course.Trainer.Name
                    }).ToList();
                    
                //courseList.DataSource = ctx.Courses.Include(c=>c.Registrations).Where(c => c.Trainees.Any(t => t.Id == traineeId)).Select(c => new
                //{
                //    c.CourseId,
                //    c.Title,
                //    c.Description,
                //    c.Fee,
                //    TrainerName = c.Trainer.Name
                //}).ToList();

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
