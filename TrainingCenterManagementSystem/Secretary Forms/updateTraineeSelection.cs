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
    public partial class updateTraineeSelection : Form
    {
        public updateTraineeSelection()
        {
            InitializeComponent();
            TCMSContext ctx = new TCMSContext();

            try
            {
                updateList.DataSource = ctx.Trainees.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            try
            {
                //Get the selected Trainee username and pass the trainee object to the update form 
                TCMSContext ctx = new TCMSContext();
                Trainee? selectedTrainee = updateList.SelectedItem as Trainee;
                if (selectedTrainee is null)
                {
                    MessageBox.Show("Please Select a Trainee first", "Select a Trainee", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;

                }
                Trainee? tr = ctx.Trainees.Find(selectedTrainee.Id);
                Helpers.openForm(this, new updateTraineeInfo(tr));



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
