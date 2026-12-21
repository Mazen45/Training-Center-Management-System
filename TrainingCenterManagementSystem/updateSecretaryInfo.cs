using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TrainingCenterManagementSystem
{
    public partial class updateSecretaryInfo : Form
    {
        public updateSecretaryInfo(Secretary s)
        {
            InitializeComponent();
            nameBx.Text = s.Name;
            addressBx.Text = s.Address;
            secretaryUsername.Text = s.Username;
            secretaryPswd.Text = s.Password;
        }
    }
}
