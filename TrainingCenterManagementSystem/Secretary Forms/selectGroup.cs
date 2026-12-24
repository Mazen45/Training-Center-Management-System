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
    public partial class selectGroup : Form
    {
        int traineeId, courseId;
        string tname, title;
        TCMSContext ctx = new TCMSContext();

        public selectGroup(int tId, int cId, string name, string ctitle)
        {
            InitializeComponent();
            traineeId = tId;
            courseId = cId;
            tname = name;
            title = ctitle;
            
            try
            {
                groupList.DisplayMember = "TrainingGroupId";
                groupList.ValueMember = "TrainingGroupId";
                var groups = ctx.TrainingGroups.Where(c => c.CourseId == cId)
                    .ToList();

                groupList.DataSource = groups;
                    
                    
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            infoLbl.Text = $"Select A training Group for Trainee {tname} for Course {title}";




        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void assignTraineeToGroupBtn_Click(object sender, EventArgs e)
        {
            try
            {

                Trainee trainee = ctx.Trainees.Include(t => t.TrainingGroups).Single(t => t.Id == traineeId);
                TrainingGroup? tg = groupList.SelectedItem as TrainingGroup;
                if (trainee.TrainingGroups.Any(t => t == tg))
                {
                    MessageBox.Show("Selected Trainee Is Already Assigned To This Group.");
                    return;
                }
                trainee.TrainingGroups.Add(tg!) ;
                ctx.SaveChanges();
                MessageBox.Show("Trainee Assigned Successfully");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
