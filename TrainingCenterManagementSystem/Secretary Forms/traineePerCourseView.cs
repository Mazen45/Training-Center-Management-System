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
    public partial class traineePerCourseView : Form
    {
        public traineePerCourseView(int id)
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                
                int courseId = id;
                
                var registeredTrainees = ctx.Registrations.Where(r => r.CourseId == id).Select(t => new
                {
                    TraineeId = t.Trainee.Id,
                    Trainee = t.Trainee.Name,
                    RegistrationDate = t.RegistrationDate.ToString("yyyy-MM-dd")
                }).ToList();


                traineeList.DataSource = registeredTrainees;
            }
            catch(Exception ex)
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
