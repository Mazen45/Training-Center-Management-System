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
    public partial class groupTraineesView : Form
    {
        public groupTraineesView(int tgId)
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                //Display Trainees assigned to a selected group
                traineeList.DataSource = ctx.TrainingGroups.Include(t => t.Trainees)
                    .Single(t => t.TrainingGroupId == tgId)
                    .Trainees.Select(t => new {
                        t.Id,
                        t.Name,
                        t.Address,
                        t.Phone
                        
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
