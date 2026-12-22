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
    public partial class addTraineeForm : Form
    {
        public addTraineeForm()
        {
            InitializeComponent();
        }

        private void addTraineeBtn_Click(object sender, EventArgs e)
        {
            TCMSContext ctx = new TCMSContext();
            try
            {
                ctx.Trainees.Add(new Trainee()
                {
                    Name = nameBx.Text,
                    Address = addressBx.Text,
                    Phone = phoneBx.Text
                });
                ctx.SaveChanges();
                MessageBox.Show("Trainee Added Successfully.", "Add New Trainee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
