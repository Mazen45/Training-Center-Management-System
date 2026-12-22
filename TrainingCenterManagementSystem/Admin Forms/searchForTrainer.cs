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
    public partial class Search : Form
    {
        public Search()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void searchBtn_Click(object sender, EventArgs e)
        {
            try
            {
                TCMSContext ctx = new TCMSContext();
                List<Trainer> trainersMatch = ctx.Trainers.Where(t => t.Name == nameBx.Text).ToList();
                if (!trainersMatch.Any())
                {
                    MessageBox.Show("No Trainers with the provided name.");
                }
                else
                {
                    Helpers.openForm(this, new showSearchedTrainers(trainersMatch));
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("SearchForTrainer: An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
