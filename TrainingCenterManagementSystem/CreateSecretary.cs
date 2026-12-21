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
            //Create A new secretary Object
            Secretary s = new Secretary()
            {
                Username = secretaryUsername.Text,
                Password = secretaryPswd.Text,
                Address = addressBx.Text,
                Name = nameBx.Text
            };
            try
            {
                //Username cannot be redundant for multiple users.
                bool secExists = ctx.Secretaries.Select(s => s.Username).Contains(s.Username);
                if (secExists)
                {
                    MessageBox.Show("This username is used by another secretary, please try another name.",
                        "Invalid Username", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
                else
                {
                    ctx.Secretaries.Add(s);
                    ctx.SaveChanges();
                    MessageBox.Show("Account Added Successfully.", "Add New Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    CreateSecretary createSecretary = new CreateSecretary();
                    this.Close();

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
