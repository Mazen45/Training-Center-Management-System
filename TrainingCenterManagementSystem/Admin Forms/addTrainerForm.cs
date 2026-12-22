using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using TrainingCenterManagementSystem.Models;
using static Azure.Core.HttpHeader;

namespace TrainingCenterManagementSystem
{
    public partial class addTrainerForm : Form
    {
        public addTrainerForm()
        {
            InitializeComponent();
        }

        private void addTrainerBtn_Click(object sender, EventArgs e)
        {
            TCMSContext ctx = new TCMSContext();
            try
            {
                ctx.Trainers.Add(new Trainer()
                {
                    Name = nameBx.Text,
                    Address = addressBx.Text,
                    Salary = Convert.ToDecimal(salaryBx.Text)
                });
                ctx.SaveChanges();
                MessageBox.Show("Trainer Added Successfully.", "Add New Trainer", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("An unexpected error occurred.");
            }
        }
    }
}
