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
            AdminTabControl = new TabControl();
            manageSecretary = new TabPage();
            tableLayoutPanel3 = new TableLayoutPanel();
            flowLayoutPanel3 = new FlowLayoutPanel();
            createSecretaryBtn = new Button();
            button8 = new Button();
            manageTrainers = new TabPage();
            tableLayoutPanel2 = new TableLayoutPanel();
            flowLayoutPanel2 = new FlowLayoutPanel();
            addTrainerBtn = new Button();
            updateTrainerBtn = new Button();
            deleteTrainerBtn = new Button();
            button4 = new Button();
            manageCourses = new TabPage();
            tableLayoutPanel4 = new TableLayoutPanel();
            flowLayoutPanel4 = new FlowLayoutPanel();
            button3 = new Button();
            button9 = new Button();
            button10 = new Button();
            button11 = new Button();
            tableLayoutPanel1 = new TableLayoutPanel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            logoutBtn = new Button();
            button1 = new Button();
            button2 = new Button();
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
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // AdminTabControl
            // 
            AdminTabControl.Controls.Add(manageSecretary);
            AdminTabControl.Controls.Add(manageTrainers);
            AdminTabControl.Controls.Add(manageCourses);
            AdminTabControl.Dock = DockStyle.Fill;
            AdminTabControl.Location = new Point(0, 0);
            AdminTabControl.Name = "AdminTabControl";
            AdminTabControl.SelectedIndex = 0;
            AdminTabControl.Size = new Size(851, 452);
            AdminTabControl.TabIndex = 2;
            // 
            // manageSecretary
            // 
            manageSecretary.Controls.Add(tableLayoutPanel3);
            manageSecretary.Location = new Point(4, 29);
            manageSecretary.Name = "manageSecretary";
            manageSecretary.Padding = new Padding(3);
            manageSecretary.Size = new Size(843, 419);
            manageSecretary.TabIndex = 3;
            manageSecretary.Text = "Secretaries";
            manageSecretary.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.Anchor = AnchorStyles.Bottom;
            tableLayoutPanel3.ColumnCount = 3;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(flowLayoutPanel3, 1, 1);
            tableLayoutPanel3.Controls.Add(button8, 1, 2);
            tableLayoutPanel3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tableLayoutPanel3.Location = new Point(8, 8);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 3;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle());
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(843, 419);
            tableLayoutPanel3.TabIndex = 7;
            // 
            // flowLayoutPanel3
            // 
            flowLayoutPanel3.Anchor = AnchorStyles.None;
            flowLayoutPanel3.AutoSize = true;
            flowLayoutPanel3.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel3.Controls.Add(createSecretaryBtn);
            flowLayoutPanel3.Controls.Add(button1);
            flowLayoutPanel3.Controls.Add(button2);
            flowLayoutPanel3.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            flowLayoutPanel3.Location = new Point(287, 118);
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
            // 
            // button8
            // 
            button8.Anchor = AnchorStyles.None;
            button8.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button8.Location = new Point(290, 334);
            button8.Name = "button8";
            button8.Size = new Size(262, 55);
            button8.TabIndex = 6;
            button8.Text = "Logout";
            button8.UseVisualStyleBackColor = true;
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
            flowLayoutPanel2.Controls.Add(addTrainerBtn);
            flowLayoutPanel2.Controls.Add(updateTrainerBtn);
            flowLayoutPanel2.Controls.Add(deleteTrainerBtn);
            flowLayoutPanel2.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            flowLayoutPanel2.Location = new Point(287, 118);
            flowLayoutPanel2.Name = "flowLayoutPanel2";
            flowLayoutPanel2.Size = new Size(268, 183);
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
            // manageCourses
            // 
            manageCourses.Controls.Add(tableLayoutPanel4);
            manageCourses.Location = new Point(4, 29);
            manageCourses.Name = "manageCourses";
            manageCourses.Size = new Size(843, 419);
            manageCourses.TabIndex = 2;
            manageCourses.Text = "Courses";
            manageCourses.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel4
            // 
            tableLayoutPanel4.Anchor = AnchorStyles.Bottom;
            tableLayoutPanel4.ColumnCount = 3;
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel4.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Controls.Add(flowLayoutPanel4, 1, 1);
            tableLayoutPanel4.Controls.Add(button11, 1, 2);
            tableLayoutPanel4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            tableLayoutPanel4.Location = new Point(8, 8);
            tableLayoutPanel4.Name = "tableLayoutPanel4";
            tableLayoutPanel4.RowCount = 3;
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.RowStyles.Add(new RowStyle());
            tableLayoutPanel4.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel4.Size = new Size(843, 419);
            tableLayoutPanel4.TabIndex = 7;
            // 
            // flowLayoutPanel4
            // 
            flowLayoutPanel4.Anchor = AnchorStyles.None;
            flowLayoutPanel4.AutoSize = true;
            flowLayoutPanel4.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            flowLayoutPanel4.Controls.Add(button3);
            flowLayoutPanel4.Controls.Add(button9);
            flowLayoutPanel4.Controls.Add(button10);
            flowLayoutPanel4.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel4.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            flowLayoutPanel4.Location = new Point(287, 118);
            flowLayoutPanel4.Name = "flowLayoutPanel4";
            flowLayoutPanel4.Size = new Size(268, 183);
            flowLayoutPanel4.TabIndex = 6;
            flowLayoutPanel4.WrapContents = false;
            // 
            // button3
            // 
            button3.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button3.Location = new Point(3, 3);
            button3.Name = "button3";
            button3.Size = new Size(262, 55);
            button3.TabIndex = 5;
            button3.Text = "Add New Trainer";
            button3.UseVisualStyleBackColor = true;
            // 
            // button9
            // 
            button9.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button9.Location = new Point(3, 64);
            button9.Name = "button9";
            button9.Size = new Size(262, 55);
            button9.TabIndex = 3;
            button9.Text = "Update Trainer Information";
            button9.UseVisualStyleBackColor = true;
            // 
            // button10
            // 
            button10.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button10.Location = new Point(3, 125);
            button10.Name = "button10";
            button10.Size = new Size(262, 55);
            button10.TabIndex = 4;
            button10.Text = "Delete A Trainer";
            button10.UseVisualStyleBackColor = true;
            // 
            // button11
            // 
            button11.Anchor = AnchorStyles.None;
            button11.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button11.Location = new Point(290, 334);
            button11.Name = "button11";
            button11.Size = new Size(262, 55);
            button11.TabIndex = 6;
            button11.Text = "Logout";
            button11.UseVisualStyleBackColor = true;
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
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            flowLayoutPanel1.Location = new Point(421, 209);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(0, 0);
            flowLayoutPanel1.TabIndex = 6;
            flowLayoutPanel1.WrapContents = false;
            // 
            // logoutBtn
            // 
            logoutBtn.Anchor = AnchorStyles.None;
            logoutBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            logoutBtn.Location = new Point(290, 288);
            logoutBtn.Name = "logoutBtn";
            logoutBtn.Size = new Size(262, 55);
            logoutBtn.TabIndex = 6;
            logoutBtn.Text = "Logout";
            logoutBtn.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            button1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button1.Location = new Point(3, 64);
            button1.Name = "button1";
            button1.Size = new Size(262, 55);
            button1.TabIndex = 5;
            button1.Text = "Create New Secretary";
            button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            button2.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            button2.Location = new Point(3, 125);
            button2.Name = "button2";
            button2.Size = new Size(262, 55);
            button2.TabIndex = 6;
            button2.Text = "Create New Secretary";
            button2.UseVisualStyleBackColor = true;
            // 
            // Admin
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(851, 452);
            Controls.Add(AdminTabControl);
            Name = "Admin";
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
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl AdminTabControl;
        private TabPage tabPage1;
        private TableLayoutPanel tableLayoutPanel1;
        private FlowLayoutPanel flowLayoutPanel1;
        private Button logoutBtn;
        private TabPage manageTrainers;
        private TableLayoutPanel tableLayoutPanel2;
        private FlowLayoutPanel flowLayoutPanel2;
        private Button button1;
        private Button button2;
        private Button updateTrainerBtn;
        private Button button4;
        private TabPage manageCourses;
        private TabPage manageSecretary;
        private TableLayoutPanel tableLayoutPanel3;
        private FlowLayoutPanel flowLayoutPanel3;
        private Button button5;
        private Button button6;
        private Button button8;
        private Button createSecretaryBtn;
        private System.Windows.Forms.Button addTrainerBtn;
        private System.Windows.Forms.Button deleteTrainerBtn;
        private TableLayoutPanel tableLayoutPanel4;
        private FlowLayoutPanel flowLayoutPanel4;
        private Button button3;
        private Button button9;
        private Button button10;
        private Button button11;
    }
}