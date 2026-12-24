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
    public partial class searchForTrainee : Form
    {
        public searchForTrainee()
        {
            InitializeComponent();
        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TCMSContext ctx = new TCMSContext();
                List<Trainee> traineesMatch = ctx.Trainees.Where(t => t.Name == nameBx.Text).ToList();
                if (!traineesMatch.Any())
                {
                    MessageBox.Show("No Trainees with the provided name.");
                }
                else
                {
                    Helpers.openForm(this, new showSearchedTrainees(traineesMatch));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
