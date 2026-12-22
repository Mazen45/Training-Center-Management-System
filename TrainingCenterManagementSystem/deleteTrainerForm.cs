using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TrainingCenterManagementSystem
{
    public partial class deleteTrainerForm : Form
    {
        public deleteTrainerForm()
        {
            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                var deleteList = ctx.Trainers.Select(t => t).ToList();
                deleteTrainerList.DataSource = deleteList;

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {
            try
            {
                Trainer? selectedTrainer = deleteTrainerList.CurrentRow?.DataBoundItem as Trainer;
                if (selectedTrainer is not null)
                {
                    TCMSContext ctx = new TCMSContext();
                    ctx.Trainers.Remove(selectedTrainer!);
                    ctx.SaveChanges();
                    MessageBox.Show("Trainer Deleted Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    deleteTrainerList.DataSource = ctx.Trainers.ToList();

                }
                else
                {

                    MessageBox.Show("Please Select a trainer before proceeding.");

                }


            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred.");
            }


        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
