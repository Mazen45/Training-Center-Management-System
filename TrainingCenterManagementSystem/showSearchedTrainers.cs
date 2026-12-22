using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TrainingCenterManagementSystem
{
    public partial class showSearchedTrainers : Form
    {
        public showSearchedTrainers(List<Trainer> trainers)
        {
            InitializeComponent();
            trainersDisplay.DataSource = trainers;
        }
    }
}
