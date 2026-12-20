namespace TrainingCenterManagementSystem
{
    partial class Admin
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            secretaryManagement = new TabControl();
            //this.manageSecretary = new TabPage();
            manageTrainers = new TabPage();
            tableLayoutPanel1 = new TableLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            displaySecretaryAccountsBtn = new Button();
            updateSecretaryInfoBtn = new Button();
            createSecretaryBtn = new Button();
            logoutBtn = new Button();
            manageCourses = new TabPage();
            tableLayoutPanel2 = new TableLayoutPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            secretaryManagement.SuspendLayout();
            //this.manageSecretary.SuspendLayout();
            manageTrainers.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            SuspendLayout();
            // 
            // secretaryManagement
            // 
            //secretaryManagement.Controls.Add(this.manageSecretary);
            secretaryManagement.Controls.Add(manageTrainers);
            secretaryManagement.Controls.Add(manageCourses);
            secretaryManagement.Dock = DockStyle.Fill;
            secretaryManagement.Location = new Point(0, 0);
            secretaryManagement.Name = "secretaryManagement";
            secretaryManagement.SelectedIndex = 0;
            secretaryManagement.Size = new Size(851, 452);
            secretaryManagement.TabIndex = 0;
            // 
            // manageSecretary
            // 
            //this.manageSecretary.Controls.Add(tableLayoutPanel1);
            //this.manageSecretary.Location = new Point(4, 29);
            //this.manageSecretary.Name = "manageSecretary";
            //this.manageSecretary.Padding = new Padding(3);
            //this.manageSecretary.Size = new Size(843, 419);
            //this.manageSecretary.TabIndex = 0;
            //this.manageSecretary.Text = "Secretaries";
            //this.manageSecretary.UseVisualStyleBackColor = true;
            // 
            // manageTrainers
            // 
            manageTrainers.Controls.Add(tableLayoutPanel2);
            manageTrainers.Location = new Point(4, 29);
            manageTrainers.Name = "manageTrainers";
            manageTrainers.Padding = new Padding(3);
            manageTrainers.Size = new Size(843, 419);
            manageTrainers.TabIndex = 1;
            manageTrainers.Text = "Trainers";
            manageTrainers.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Bottom;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 1, 1);
            tableLayoutPanel1.Controls.Add(logoutBtn, 1, 2);
            tableLayoutPanel1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(843, 419);
            tableLayoutPanel1.TabIndex = 5;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.None;
            flowLayoutPanel1.AutoSize = true;
            flowLayoutPanel1.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel1.Controls.Add(displaySecretaryAccountsBtn);
            flowLayoutPanel1.Controls.Add(updateSecretaryInfoBtn);
            flowLayoutPanel1.Controls.Add(createSecretaryBtn);
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            flowLayoutPanel1.Location = new Point(287, 118);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(268, 183);
            flowLayoutPanel1.TabIndex = 6;
            flowLayoutPanel1.WrapContents = false;
            // 
            // displaySecretaryAccountsBtn
            // 
            displaySecretaryAccountsBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            displaySecretaryAccountsBtn.Location = new Point(3, 3);
            displaySecretaryAccountsBtn.Name = "displaySecretaryAccountsBtn";
            displaySecretaryAccountsBtn.Size = new Size(262, 55);
            displaySecretaryAccountsBtn.TabIndex = 5;
            displaySecretaryAccountsBtn.Text = "Display Secretary Accounts";
            displaySecretaryAccountsBtn.UseVisualStyleBackColor = true;
            // 
            // updateSecretaryInfoBtn
            // 
            updateSecretaryInfoBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            updateSecretaryInfoBtn.Location = new Point(3, 64);
            updateSecretaryInfoBtn.Name = "updateSecretaryInfoBtn";
            updateSecretaryInfoBtn.Size = new Size(262, 55);
            updateSecretaryInfoBtn.TabIndex = 4;
            updateSecretaryInfoBtn.Text = "Update Secretary Information";
            updateSecretaryInfoBtn.UseVisualStyleBackColor = true;
            // 
            // createSecretaryBtn
            // 
            createSecretaryBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            createSecretaryBtn.Location = new Point(3, 125);
            createSecretaryBtn.Name = "createSecretaryBtn";
            createSecretaryBtn.Size = new Size(262, 55);
            createSecretaryBtn.TabIndex = 3;
            createSecretaryBtn.Text = "Create New Secretary";
            createSecretaryBtn.UseVisualStyleBackColor = true;
            // 
            // logoutBtn
            // 
            logoutBtn.Anchor = AnchorStyles.None;
            logoutBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            logoutBtn.Location = new Point(290, 334);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(262, 55);
            logoutBtn.TabIndex = 6;
            logoutBtn.Text = "Logout";
            logoutBtn.UseVisualStyleBackColor = true;
            // 
            // manageCourses
            // 
            manageCourses.Location = new Point(4, 29);
            manageCourses.Name = "manageCourses";
            manageCourses.Size = new Size(843, 419);
            manageCourses.TabIndex = 2;
            manageCourses.Text = "Courses";
            manageCourses.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.Bottom;
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(flowLayoutPanel2, 1, 1);
            tableLayoutPanel2.Controls.Add(button4, 1, 2);
            tableLayoutPanel2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tableLayoutPanel2.Location = new Point(8, 8);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 3;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(843, 419);
            tableLayoutPanel2.TabIndex = 6;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Anchor = AnchorStyles.None;
            flowLayoutPanel2.AutoSize = true;
            flowLayoutPanel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel2.Controls.Add(button1);
            flowLayoutPanel2.Controls.Add(button2);
            flowLayoutPanel2.Controls.Add(button3);
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            flowLayoutPanel2.Location = new Point(287, 118);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(268, 183);
            flowLayoutPanel2.TabIndex = 6;
            flowLayoutPanel2.WrapContents = false;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.Location = new Point(3, 3);
            button1.Name = "button1";
            button1.Size = new Size(262, 55);
            button1.TabIndex = 5;
            button1.Text = "Add New Trainer";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.Location = new Point(3, 64);
            button2.Name = "button2";
            button2.Size = new Size(262, 55);
            button2.TabIndex = 4;
            button2.Text = "Update Secretary Information";
            button2.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button3.Location = new Point(3, 125);
            button3.Name = "button3";
            button3.Size = new Size(262, 55);
            button3.TabIndex = 3;
            button3.Text = "Create New Secretary";
            button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.None;
            button4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button4.Location = new Point(290, 334);
            button4.Name = "button4";
            button4.Size = new Size(262, 55);
            button4.TabIndex = 6;
            button4.Text = "Logout";
            button4.UseVisualStyleBackColor = true;
            // 
            // Admin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(851, 452);
            Controls.Add(secretaryManagement);
            Name = "Admin";
            Text = "Admin";
            secretaryManagement.ResumeLayout(false);
            //this.manageSecretary.ResumeLayout(false);
            manageTrainers.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl secretaryManagement;
        private TabPage tabPage1;
        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button displaySecretaryAccountsBtn;
        private Button updateSecretaryInfoBtn;
        private Button createSecretaryBtn;
        private Button logoutBtn;
        private TabPage manageTrainers;
        private TableLayoutPanel tableLayoutPanel2;
        private FlowLayoutPanel flowLayoutPanel2;
        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private TabPage manageCourses;
    }
}