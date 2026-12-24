using TrainingCenterManagementSystem.Models;

namespace TrainingCenterManagementSystem
{
    public partial class loginForm : Form
    {
        public loginForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void tableLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void loginBtn_Click(object sender, EventArgs e)
        {
            //Check User Credentials
            if (usernameBx.Text == "Mazen" && pswdBx.Text == "1234" && rdoAdmin.Checked)
            {
                adminForm admin = new adminForm();
                admin.FormClosed += (s, args) => { usernameBx.Text = ""; pswdBx.Text = ""; rdoAdmin.Checked = false; this.Show(); };
                admin.Show();
                this.Hide();

            }
            else
            {
                try
                {
                    //Check if the entered username and password match secretary credentials in the database.
                    TCMSContext ctx = new TCMSContext();
                    bool exists = ctx.Secretaries.Any(s => s.Name == usernameBx.Text && s.Password == pswdBx.Text);
                    if (exists && rdoSecretary.Checked)
                    {
                        SecretaryForm secForm = new SecretaryForm();
                        secForm.FormClosed += (s, args) => { usernameBx.Text = ""; pswdBx.Text = ""; rdoAdmin.Checked = false; this.Show(); };
                        secForm.Show();
                        this.Hide();

                    }
                    else
                    {
                        MessageBox.Show("Invalid Credentials. Please check your username and password.", "Login Failed");

                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An Unexpected Error Occurred, Please Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }
    }
}

