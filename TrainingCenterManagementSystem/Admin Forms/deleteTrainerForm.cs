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
    public partial class deleteTrainerForm : Form
    {
        TCMSContext ctx = new TCMSContext();

        public deleteTrainerForm()
        {

            InitializeComponent();
            try
            {
                deleteTrainerList.DataSource = ctx.Trainers.Include(t => t.Courses).ToList();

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
                var trainer = ctx.Trainers.Include(t => t.Courses).Single(t => t.Id == selectedTrainer.Id);
                if (trainer is not null)
                {
                    if (!trainer.Courses.Any())
                    {
                        TCMSContext ctx = new TCMSContext();
                        ctx.Trainers.Remove(selectedTrainer!);
                        ctx.SaveChanges();
                        MessageBox.Show("Trainer Deleted Successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        deleteTrainerList.DataSource = ctx.Trainers.ToList();

                    }
                    else
                    {

                        MessageBox.Show("Trainer Assigned to course cannot be removed.");
                        return;

                    }
                }
                else
                {
                    MessageBox.Show("Please Select a trainer before proceeding.");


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
