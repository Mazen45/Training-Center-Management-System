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
    public partial class DeleteCourseForm : Form
    {
        public DeleteCourseForm()
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                //Show stored courses on the data grid:
                deleteCourseList.DataSource = ctx.Courses.Select(c => new
                {
                    c.CourseId, c.Title, c.Description, c.Fee, TrainerName =c.Trainer.Name
                }).ToList() ;

            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                //Fetch the selected course from the grid then delete it, and update the view.
                TCMSContext ctx = new TCMSContext();
                int courseId = (int)deleteCourseList.CurrentRow.Cells["CourseId"].Value!;
                Course course = ctx.Courses.Include(c => c.Registrations).Include(c=>c.TrainingGroups)
                    .Single(c => c.CourseId == courseId)!;
                if (course is not null)
                {
                    if(course.Registrations.Any() || course.TrainingGroups.Any())
                    {
                        MessageBox.Show("Course Cannot be deleted, either it is registered by students or has training groups.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    ctx.Courses.Remove(course!);
                    ctx.SaveChanges();
                    MessageBox.Show("Course Deleted Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    deleteCourseList.DataSource = ctx.Courses.Select(c => new
                    {
                        c.CourseId,
                        c.Title,
                        c.Description,
                        c.Fee,
                        c.Trainer.Name,
                        
                    });

                }
                else
                {

                    MessageBox.Show("Please Select a Course First.");

                }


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
