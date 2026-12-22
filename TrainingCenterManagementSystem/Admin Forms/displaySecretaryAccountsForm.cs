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
    public partial class displaySecretaryAccountsForm : Form
    {
        public displaySecretaryAccountsForm()
        {

            InitializeComponent();
            try
            {
                TCMSContext ctx = new TCMSContext();
                var secretaryList = ctx.Secretaries.Select(s => s).ToList();
                secretariesDisplay.DataSource = secretaryList;
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void CloseBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
