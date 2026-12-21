namespace TrainingCenterManagementSystem
{
    partial class loginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            this.pswdBx = new TextBox();
            usernameBx = new TextBox();
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            rdoSecretary = new RadioButton();
            rdoAdmin = new RadioButton();
            loginBtn = new Button();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(248, 55);
            label1.Name = "label1";
            label1.Size = new Size(240, 20);
            label1.TabIndex = 0;
            label1.Text = "Enter your username and password";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(243, 135);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 2;
            label2.Text = "Username";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(248, 187);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 4;
            label3.Text = "Password";
            // 
            // pswdBx
            // 
            this.pswdBx.Location = new Point(324, 184);
            this.pswdBx.Multiline = true;
            this.pswdBx.Name = "pswdBx";
            this.pswdBx.PasswordChar = '*';
            this.pswdBx.Size = new Size(177, 38);
            this.pswdBx.TabIndex = 3;
            // 
            // usernameBx
            // 
            usernameBx.Location = new Point(324, 132);
            usernameBx.Multiline = true;
            usernameBx.Name = "usernameBx";
            usernameBx.Size = new Size(177, 38);
            usernameBx.TabIndex = 5;
            // 
            // rdoSecretary
            // 
            rdoSecretary.AutoSize = true;
            rdoSecretary.Location = new Point(377, 245);
            rdoSecretary.Name = "rdoSecretary";
            rdoSecretary.Size = new Size(91, 24);
            rdoSecretary.TabIndex = 6;
            rdoSecretary.TabStop = true;
            rdoSecretary.Text = "Secretary";
            rdoSecretary.UseVisualStyleBackColor = true;
            // 
            // rdoAdmin
            // 
            rdoAdmin.AutoSize = true;
            rdoAdmin.Location = new Point(271, 245);
            rdoAdmin.Name = "rdoAdmin";
            rdoAdmin.Size = new Size(74, 24);
            rdoAdmin.TabIndex = 7;
            rdoAdmin.TabStop = true;
            rdoAdmin.Text = "Admin";
            rdoAdmin.UseVisualStyleBackColor = true;
            // 
            // loginBtn
            // 
            loginBtn.Location = new Point(297, 301);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(169, 49);
            loginBtn.TabIndex = 8;
            loginBtn.Text = "Login";
            loginBtn.UseVisualStyleBackColor = true;
            loginBtn.Click += loginBtn_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(loginBtn);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(rdoAdmin);
            groupBox1.Controls.Add(this.pswdBx);
            groupBox1.Controls.Add(rdoSecretary);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(usernameBx);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 426);
            groupBox1.TabIndex = 9;
            groupBox1.TabStop = false;
            // 
            // loginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(groupBox1);
            Name = "loginForm";
            Text = "Login";
            Load += Form1_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox pswdBx;
        private TextBox usernameBx;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private RadioButton rdoSecretary;
        private RadioButton rdoAdmin;
        private Button loginBtn;
        private GroupBox groupBox1;
    }
}
