namespace TrainingCenterManagementSystem
{
    partial class adminForm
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
            AdminTabControl = new TabControl();
            manageSecretary = new TabPage();
            tableLayoutPanel3 = new TableLayoutPanel();
            flowLayoutPanel3 = new FlowLayoutPanel();
            createSecretaryBtn = new Button();
            updateSecretaryBtn = new Button();
            displaySecretaryAccountsBtn = new Button();
            manageTrainers = new TabPage();
            tableLayoutPanel2 = new TableLayoutPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            addTrainerBtn = new Button();
            updateTrainerBtn = new Button();
            deleteTrainerBtn = new Button();
            searchForATrainerBtn = new Button();
            displayTrainerCoursesBtn = new Button();
            manageCourses = new TabPage();
            tableLayoutPanel4 = new TableLayoutPanel();
            flowLayoutPanel4 = new FlowLayoutPanel();
            addCourseBtn = new Button();
            updateCourseBtn = new Button();
            deleteCourseBtn = new Button();
            searchCourseBtn = new Button();
            displayCourses = new Button();
            reportsTab = new TabPage();
            tableLayoutPanel5 = new TableLayoutPanel();
            flowLayoutPanel5 = new FlowLayoutPanel();
            traineesPerCourseBtn = new Button();
            paymentsPerCourseBtn = new Button();
            mostPopularCourseBtn = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel1 = new Panel();
            adminDashBoardLabel = new Label();
            logoutBtn = new Button();
            AdminTabControl.SuspendLayout();
            manageSecretary.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            flowLayoutPanel3.SuspendLayout();
            manageTrainers.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            flowLayoutPanel2.SuspendLayout();
            manageCourses.SuspendLayout();
            tableLayoutPanel4.SuspendLayout();
            flowLayoutPanel4.SuspendLayout();
            reportsTab.SuspendLayout();
            tableLayoutPanel5.SuspendLayout();
            flowLayoutPanel5.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // AdminTabControl
            // 
            AdminTabControl.Controls.Add(manageSecretary);
            AdminTabControl.Controls.Add(manageTrainers);
            AdminTabControl.Controls.Add(manageCourses);
            AdminTabControl.Controls.Add(reportsTab);
            AdminTabControl.Dock = DockStyle.Fill;
            AdminTabControl.Location = new Point(0, 50);
            AdminTabControl.Name = "AdminTabControl";
            AdminTabControl.SelectedIndex = 0;
            AdminTabControl.Size = new Size(901, 438);
            AdminTabControl.TabIndex = 2;
            // 
            // manageSecretary
            // 
            manageSecretary.Controls.Add(tableLayoutPanel3);
            manageSecretary.Location = new Point(4, 29);
            manageSecretary.Name = "manageSecretary";
            manageSecretary.Padding = new Padding(3);
            manageSecretary.Size = new Size(893, 405);
            manageSecretary.TabIndex = 3;
            manageSecretary.Text = "Secretaries";
            manageSecretary.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 3;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(flowLayoutPanel3, 1, 1);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tableLayoutPanel3.Location = new Point(3, 3);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 3;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle());
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(887, 399);
            tableLayoutPanel3.TabIndex = 7;
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.Anchor = AnchorStyles.None;
            flowLayoutPanel3.AutoSize = true;
            flowLayoutPanel3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel3.Controls.Add(createSecretaryBtn);
            flowLayoutPanel3.Controls.Add(updateSecretaryBtn);
            flowLayoutPanel3.Controls.Add(displaySecretaryAccountsBtn);
            flowLayoutPanel3.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            flowLayoutPanel3.Location = new Point(309, 108);
            flowLayoutPanel3.Name = "flowLayoutPanel3";
            flowLayoutPanel3.Size = new Size(268, 183);
            flowLayoutPanel3.TabIndex = 6;
            flowLayoutPanel3.WrapContents = false;
            // 
            // createSecretaryBtn
            // 
            createSecretaryBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            createSecretaryBtn.Location = new Point(3, 3);
            createSecretaryBtn.Name = "createSecretaryBtn";
            createSecretaryBtn.Size = new Size(262, 55);
            createSecretaryBtn.TabIndex = 4;
            createSecretaryBtn.Text = "Create New Secretary";
            createSecretaryBtn.UseVisualStyleBackColor = true;
            createSecretaryBtn.Click += createSecretaryBtn_Click;
            // 
            // updateSecretaryBtn
            // 
            updateSecretaryBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            updateSecretaryBtn.Location = new Point(3, 64);
            updateSecretaryBtn.Name = "updateSecretaryBtn";
            updateSecretaryBtn.Size = new Size(262, 55);
            updateSecretaryBtn.TabIndex = 5;
            updateSecretaryBtn.Text = "Update Secretary Information";
            updateSecretaryBtn.UseVisualStyleBackColor = true;
            updateSecretaryBtn.Click += updateSecretaryBtn_Click;
            // 
            // displaySecretaryAccountsBtn
            // 
            displaySecretaryAccountsBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            displaySecretaryAccountsBtn.Location = new Point(3, 125);
            displaySecretaryAccountsBtn.Name = "displaySecretaryAccountsBtn";
            displaySecretaryAccountsBtn.Size = new Size(262, 55);
            displaySecretaryAccountsBtn.TabIndex = 6;
            displaySecretaryAccountsBtn.Text = "Display All Secretary Accounts";
            displaySecretaryAccountsBtn.UseVisualStyleBackColor = true;
            displaySecretaryAccountsBtn.Click += displaySecretaryAccountsBtn_Click;
            // 
            // manageTrainers
            // 
            manageTrainers.Controls.Add(tableLayoutPanel2);
            manageTrainers.Location = new Point(4, 29);
            manageTrainers.Name = "manageTrainers";
            manageTrainers.Padding = new Padding(3);
            manageTrainers.Size = new Size(893, 405);
            manageTrainers.TabIndex = 1;
            manageTrainers.Text = "Trainers";
            manageTrainers.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 3;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(flowLayoutPanel2, 1, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tableLayoutPanel2.Location = new Point(3, 3);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 3;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(887, 399);
            tableLayoutPanel2.TabIndex = 6;
            // 
            // flowLayoutPanel2
            // 
            flowLayoutPanel2.Anchor = AnchorStyles.None;
            flowLayoutPanel2.AutoSize = true;
            flowLayoutPanel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel2.Controls.Add(addTrainerBtn);
            flowLayoutPanel2.Controls.Add(updateTrainerBtn);
            flowLayoutPanel2.Controls.Add(deleteTrainerBtn);
            flowLayoutPanel2.Controls.Add(searchForATrainerBtn);
            flowLayoutPanel2.Controls.Add(displayTrainerCoursesBtn);
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            flowLayoutPanel2.Location = new Point(309, 47);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(268, 305);
            flowLayoutPanel2.TabIndex = 6;
            flowLayoutPanel2.WrapContents = false;
            // 
            // addTrainerBtn
            // 
            addTrainerBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            addTrainerBtn.Location = new Point(3, 3);
            addTrainerBtn.Name = "addTrainerBtn";
            addTrainerBtn.Size = new Size(262, 55);
            addTrainerBtn.TabIndex = 5;
            addTrainerBtn.Text = "Add New Trainer";
            addTrainerBtn.UseVisualStyleBackColor = true;
            addTrainerBtn.Click += addTrainerBtn_Click;
            // 
            // updateTrainerBtn
            // 
            updateTrainerBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            updateTrainerBtn.Location = new Point(3, 64);
            updateTrainerBtn.Name = "updateTrainerBtn";
            updateTrainerBtn.Size = new Size(262, 55);
            updateTrainerBtn.TabIndex = 3;
            updateTrainerBtn.Text = "Update Trainer Information";
            updateTrainerBtn.UseVisualStyleBackColor = true;
            updateTrainerBtn.Click += updateTrainerBtn_Click;
            // 
            // deleteTrainerBtn
            // 
            deleteTrainerBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            deleteTrainerBtn.Location = new Point(3, 125);
            deleteTrainerBtn.Name = "deleteTrainerBtn";
            deleteTrainerBtn.Size = new Size(262, 55);
            deleteTrainerBtn.TabIndex = 4;
            deleteTrainerBtn.Text = "Delete A Trainer";
            deleteTrainerBtn.UseVisualStyleBackColor = true;
            deleteTrainerBtn.Click += deleteTrainerBtn_Click;
            // 
            // searchForATrainerBtn
            // 
            searchForATrainerBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            searchForATrainerBtn.Location = new Point(3, 186);
            searchForATrainerBtn.Name = "searchForATrainerBtn";
            searchForATrainerBtn.Size = new Size(262, 55);
            searchForATrainerBtn.TabIndex = 6;
            searchForATrainerBtn.Text = "Search";
            searchForATrainerBtn.UseVisualStyleBackColor = true;
            searchForATrainerBtn.Click += searchForATrainerBtn_Click;
            // 
            // displayTrainerCoursesBtn
            // 
            displayTrainerCoursesBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            displayTrainerCoursesBtn.Location = new Point(3, 247);
            displayTrainerCoursesBtn.Name = "displayTrainerCoursesBtn";
            displayTrainerCoursesBtn.Size = new Size(262, 55);
            displayTrainerCoursesBtn.TabIndex = 7;
            displayTrainerCoursesBtn.Text = "Display Trainer Courses";
            displayTrainerCoursesBtn.UseVisualStyleBackColor = true;
            displayTrainerCoursesBtn.Click += displayTrainerCoursesBtn_Click;
            // 
            // manageCourses
            // 
            manageCourses.Controls.Add(tableLayoutPanel4);
            manageCourses.Location = new Point(4, 29);
            manageCourses.Name = "manageCourses";
            manageCourses.Size = new Size(893, 405);
            manageCourses.TabIndex = 2;
            manageCourses.Text = "Courses";
            manageCourses.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.ColumnCount = 3;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(flowLayoutPanel4, 1, 1);
            tableLayoutPanel4.Dock = DockStyle.Fill;
            tableLayoutPanel4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tableLayoutPanel4.Location = new Point(0, 0);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 3;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle());
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Size = new Size(893, 405);
            tableLayoutPanel4.TabIndex = 7;
            // 
            // flowLayoutPanel4
            // 
            flowLayoutPanel4.Anchor = AnchorStyles.None;
            flowLayoutPanel4.AutoSize = true;
            flowLayoutPanel4.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel4.Controls.Add(addCourseBtn);
            flowLayoutPanel4.Controls.Add(updateCourseBtn);
            flowLayoutPanel4.Controls.Add(deleteCourseBtn);
            flowLayoutPanel4.Controls.Add(searchCourseBtn);
            flowLayoutPanel4.Controls.Add(displayCourses);
            flowLayoutPanel4.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            flowLayoutPanel4.Location = new Point(312, 50);
            flowLayoutPanel4.Name = "flowLayoutPanel4";
            flowLayoutPanel4.Size = new Size(268, 305);
            flowLayoutPanel4.TabIndex = 6;
            flowLayoutPanel4.WrapContents = false;
            // 
            // addCourseBtn
            // 
            addCourseBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            addCourseBtn.Location = new Point(3, 3);
            addCourseBtn.Name = "addCourseBtn";
            addCourseBtn.Size = new Size(262, 55);
            addCourseBtn.TabIndex = 5;
            addCourseBtn.Text = "Add New Course";
            addCourseBtn.UseVisualStyleBackColor = true;
            addCourseBtn.Click += addCourseBtn_Click;
            // 
            // updateCourseBtn
            // 
            updateCourseBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            updateCourseBtn.Location = new Point(3, 64);
            updateCourseBtn.Name = "updateCourseBtn";
            updateCourseBtn.Size = new Size(262, 55);
            updateCourseBtn.TabIndex = 3;
            updateCourseBtn.Text = "Update Course Information";
            updateCourseBtn.UseVisualStyleBackColor = true;
            updateCourseBtn.Click += updateCourseBtn_Click;
            // 
            // deleteCourseBtn
            // 
            deleteCourseBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            deleteCourseBtn.Location = new Point(3, 125);
            deleteCourseBtn.Name = "deleteCourseBtn";
            deleteCourseBtn.Size = new Size(262, 55);
            deleteCourseBtn.TabIndex = 4;
            deleteCourseBtn.Text = "Delete A Course";
            deleteCourseBtn.UseVisualStyleBackColor = true;
            deleteCourseBtn.Click += deleteCourseBtn_Click;
            // 
            // searchCourseBtn
            // 
            searchCourseBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            searchCourseBtn.Location = new Point(3, 186);
            searchCourseBtn.Name = "searchCourseBtn";
            searchCourseBtn.Size = new Size(262, 55);
            searchCourseBtn.TabIndex = 6;
            searchCourseBtn.Text = "Search";
            searchCourseBtn.UseVisualStyleBackColor = true;
            searchCourseBtn.Click += searchCourseBtn_Click;
            // 
            // displayCourses
            // 
            displayCourses.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            displayCourses.Location = new Point(3, 247);
            displayCourses.Name = "displayCourses";
            displayCourses.Size = new Size(262, 55);
            displayCourses.TabIndex = 7;
            displayCourses.Text = "Display All Courses";
            displayCourses.UseVisualStyleBackColor = true;
            displayCourses.Click += displayCourses_Click;
            // 
            // reportsTab
            // 
            reportsTab.Controls.Add(tableLayoutPanel5);
            reportsTab.Location = new Point(4, 29);
            reportsTab.Name = "reportsTab";
            reportsTab.Padding = new Padding(3);
            reportsTab.Size = new Size(893, 405);
            reportsTab.TabIndex = 4;
            reportsTab.Text = "Reports";
            reportsTab.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel5
            // 
            tableLayoutPanel5.ColumnCount = 3;
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel5.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Controls.Add(flowLayoutPanel5, 1, 1);
            tableLayoutPanel5.Dock = DockStyle.Fill;
            tableLayoutPanel5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tableLayoutPanel5.Location = new Point(3, 3);
            tableLayoutPanel5.Name = "tableLayoutPanel5";
            tableLayoutPanel5.RowCount = 3;
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.RowStyles.Add(new RowStyle());
            tableLayoutPanel5.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel5.Size = new Size(887, 399);
            tableLayoutPanel5.TabIndex = 8;
            // 
            // flowLayoutPanel5
            // 
            flowLayoutPanel5.Anchor = AnchorStyles.Top;
            flowLayoutPanel5.AutoSize = true;
            flowLayoutPanel5.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel5.Controls.Add(traineesPerCourseBtn);
            flowLayoutPanel5.Controls.Add(paymentsPerCourseBtn);
            flowLayoutPanel5.Controls.Add(mostPopularCourseBtn);
            flowLayoutPanel5.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel5.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            flowLayoutPanel5.Location = new Point(309, 108);
            flowLayoutPanel5.Name = "flowLayoutPanel5";
            flowLayoutPanel5.Size = new Size(268, 183);
            flowLayoutPanel5.TabIndex = 6;
            flowLayoutPanel5.WrapContents = false;
            // 
            // traineesPerCourseBtn
            // 
            traineesPerCourseBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            traineesPerCourseBtn.Location = new Point(3, 3);
            traineesPerCourseBtn.Name = "traineesPerCourseBtn";
            traineesPerCourseBtn.Size = new Size(262, 55);
            traineesPerCourseBtn.TabIndex = 7;
            traineesPerCourseBtn.Text = "Trainees Per Course";
            traineesPerCourseBtn.UseVisualStyleBackColor = true;
            traineesPerCourseBtn.Click += traineesPerCourseBtn_Click;
            // 
            // paymentsPerCourseBtn
            // 
            paymentsPerCourseBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            paymentsPerCourseBtn.Location = new Point(3, 64);
            paymentsPerCourseBtn.Name = "paymentsPerCourseBtn";
            paymentsPerCourseBtn.Size = new Size(262, 55);
            paymentsPerCourseBtn.TabIndex = 8;
            paymentsPerCourseBtn.Text = "Payments Per Course";
            paymentsPerCourseBtn.UseVisualStyleBackColor = true;
            paymentsPerCourseBtn.Click += paymentsPerCourseBtn_Click;
            // 
            // mostPopularCourseBtn
            // 
            mostPopularCourseBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            mostPopularCourseBtn.Location = new Point(3, 125);
            mostPopularCourseBtn.Name = "mostPopularCourseBtn";
            mostPopularCourseBtn.Size = new Size(262, 55);
            mostPopularCourseBtn.TabIndex = 9;
            mostPopularCourseBtn.Text = "Most Popular Course";
            mostPopularCourseBtn.UseVisualStyleBackColor = true;
            mostPopularCourseBtn.Click += mostPopularCourseBtn_Click;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.Anchor = AnchorStyles.Bottom;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(flowLayoutPanel1, 1, 1);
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
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            flowLayoutPanel1.Location = new Point(421, 209);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(0, 0);
            flowLayoutPanel1.TabIndex = 6;
            flowLayoutPanel1.WrapContents = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(adminDashBoardLabel);
            panel1.Controls.Add(logoutBtn);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(901, 50);
            panel1.TabIndex = 3;
            // 
            // adminDashBoardLabel
            // 
            adminDashBoardLabel.Anchor = AnchorStyles.Left;
            adminDashBoardLabel.Location = new Point(12, 17);
            adminDashBoardLabel.Name = "adminDashBoardLabel";
            adminDashBoardLabel.Padding = new Padding(10, 0, 0, 0);
            adminDashBoardLabel.Size = new Size(167, 25);
            adminDashBoardLabel.TabIndex = 8;
            adminDashBoardLabel.Text = "Admin Dashboard";
            adminDashBoardLabel.TextAlign = ContentAlignment.MiddleLeft;
            adminDashBoardLabel.Click += adminDashBoardLabel_Click;
            // 
            // logoutBtn
            // 
            logoutBtn.Anchor = AnchorStyles.Right;
            logoutBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            logoutBtn.Location = new Point(794, 0);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(100, 47);
            logoutBtn.TabIndex = 7;
            logoutBtn.Text = "Logout";
            logoutBtn.UseVisualStyleBackColor = true;
            logoutBtn.Click += logoutBtn_Click_1;
            // 
            // adminForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(901, 488);
            Controls.Add(AdminTabControl);
            Controls.Add(panel1);
            Name = "adminForm";
            Text = "Admin";
            AdminTabControl.ResumeLayout(false);
            manageSecretary.ResumeLayout(false);
            tableLayoutPanel3.ResumeLayout(false);
            tableLayoutPanel3.PerformLayout();
            flowLayoutPanel3.ResumeLayout(false);
            manageTrainers.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            flowLayoutPanel2.ResumeLayout(false);
            manageCourses.ResumeLayout(false);
            tableLayoutPanel4.ResumeLayout(false);
            tableLayoutPanel4.PerformLayout();
            flowLayoutPanel4.ResumeLayout(false);
            reportsTab.ResumeLayout(false);
            tableLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel5.PerformLayout();
            flowLayoutPanel5.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl AdminTabControl;
        private TabPage tabPage1;
        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private TabPage manageTrainers;
        private TableLayoutPanel tableLayoutPanel2;
        private FlowLayoutPanel flowLayoutPanel2;
        private Button updateSecretaryBtn;
        private Button displaySecretaryAccountsBtn;
        private Button updateTrainerBtn;
        private TabPage manageCourses;
        private TabPage manageSecretary;
        private TableLayoutPanel tableLayoutPanel3;
        private FlowLayoutPanel flowLayoutPanel3;

        private Button logOutBtn2;
        private Button createSecretaryBtn;
        private System.Windows.Forms.Button addTrainerBtn;
        private System.Windows.Forms.Button deleteTrainerBtn;
        private TableLayoutPanel tableLayoutPanel4;
        private FlowLayoutPanel flowLayoutPanel4;
        private Button updateCourseBtn;
        private Button addCourseBtn;
        private Button deleteCourseBtn;
        private Button searchForATrainerBtn;
        private Button displayTrainerCoursesBtn;
        private Button searchCourseBtn;
        private Button displayCourses;
        private TabPage reportsTab;
        private TableLayoutPanel tableLayoutPanel5;
        private FlowLayoutPanel flowLayoutPanel5;
        private Button traineesPerCourseBtn;
        private Button paymentsPerCourseBtn;
        private Button mostPopularCourseBtn;
        private Panel panel1;
        private Label adminDashBoardLabel;
        private Button logoutBtn;
    }
}