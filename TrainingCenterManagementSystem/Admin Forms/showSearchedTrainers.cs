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
    public partial class showSearchedTrainers : Form
    {
        public showSearchedTrainers(List<Trainer> trainers)
        {
            InitializeComponent();
            try
            {
                trainersDisplay.DataSource = trainers.Select(t => new
                {
                    t.Id,
                    t.Name,
                    t.Address,
                    t.Salary,


                }).ToList();
            }catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            
        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
