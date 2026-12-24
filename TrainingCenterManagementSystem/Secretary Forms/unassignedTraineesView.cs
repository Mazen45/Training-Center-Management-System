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
    public partial class unassignedTraineesView : Form
    {
        public unassignedTraineesView(int cid)
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                var notAssigned = ctx.Trainees.Include(t => t.Registrations).Include(t => t.TrainingGroups)
                    .Where(t => t.Registrations.Any(r => r.CourseId == cid)
                    && !t.TrainingGroups.Any(tg => tg.CourseId == cid))
                    .Select(t => new
                    {
                        t.Id,
                        Trainee = t.Name,
                        t.Phone,
                        
                    }).ToList();

                traineeList.DataSource = notAssigned;
            }catch(Exception ex)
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
