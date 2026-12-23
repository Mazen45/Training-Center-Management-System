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
    public partial class showSearchedTrainees : Form
    {
        public showSearchedTrainees(List<Trainee> trainees)
        {
            InitializeComponent();
            traineesDisplay.DataSource = trainees;

        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
