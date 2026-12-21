using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace TrainingCenterManagementSystem
{
    public partial class CreateSecretary : Form
    {
        public CreateSecretary()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            TCMSContext ctx = new TCMSContext();
            try
            {
                ctx.Secretaries.Add(new Secretary() {
                    Username = secretaryUsername.Text,
                    Password = secretaryPswd.Text,
                    Address=addressBx.Text,
                    Name=nameBx.Text
             });
                ctx.SaveChanges();
                MessageBox.Show("Account Added Successfully.", "Add New Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                CreateSecretary createSecretary = new CreateSecretary();
                this.Close();
            }
            catch(Exception ex)
            {
                MessageBox.Show("An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }


        }
    }
}
