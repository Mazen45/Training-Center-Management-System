namespace TrainingCenterManagementSystem.Secretary_Forms
{
    partial class assignTraineeToGroup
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
            tableLayoutPanel1 = new TableLayoutPanel();
            label3 = new Label();
            tableLayoutPanel2 = new TableLayoutPanel();
            courseList = new ComboBox();
            label2 = new Label();
            traineeList = new ComboBox();
            label1 = new Label();
            tableLayoutPanel3 = new TableLayoutPanel();
            backBtn = new Button();
            showGroupsBtn = new Button();
            tableLayoutPanel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(label3, 1, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 1, 1);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel3, 1, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Location = new Point(249, 80);
            label3.Name = "label3";
            label3.Size = new Size(302, 20);
            label3.TabIndex = 1;
            label3.Text = "Assign a selected trainee to a training group";
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.Anchor = AnchorStyles.None;
            tableLayoutPanel2.AutoSize = true;
            tableLayoutPanel2.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 250F));
            tableLayoutPanel2.Controls.Add(courseList, 1, 1);
            tableLayoutPanel2.Controls.Add(label2, 0, 1);
            tableLayoutPanel2.Controls.Add(traineeList, 1, 0);
            tableLayoutPanel2.Controls.Add(label1, 0, 0);
            tableLayoutPanel2.Location = new Point(214, 183);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.RowStyles.Add(new RowStyle());
            tableLayoutPanel2.Size = new Size(372, 84);
            tableLayoutPanel2.TabIndex = 5;
            // 
            // courseList
            // 
            courseList.Anchor = AnchorStyles.None;
            courseList.DropDownStyle = ComboBoxStyle.DropDownList;
            courseList.Font = new Font("Segoe UI", 12F);
            courseList.FormattingEnabled = true;
            courseList.Location = new Point(125, 45);
            courseList.Name = "courseList";
            courseList.Size = new Size(244, 36);
            courseList.TabIndex = 4;
            courseList.SelectedIndexChanged += courseList_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Left;
            label2.AutoSize = true;
            label2.Location = new Point(3, 53);
            label2.Name = "label2";
            label2.Size = new Size(116, 20);
            label2.TabIndex = 1;
            label2.Text = "Select A Course ";
            // 
            // traineeList
            // 
            traineeList.Anchor = AnchorStyles.None;
            traineeList.DropDownStyle = ComboBoxStyle.DropDownList;
            traineeList.Font = new Font("Segoe UI", 12F);
            traineeList.FormattingEnabled = true;
            traineeList.Location = new Point(125, 3);
            traineeList.Name = "traineeList";
            traineeList.Size = new Size(244, 36);
            traineeList.TabIndex = 3;
            traineeList.SelectedIndexChanged += traineeList_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Left;
            label1.AutoSize = true;
            label1.Location = new Point(3, 11);
            label1.Name = "label1";
            label1.Size = new Size(115, 20);
            label1.TabIndex = 0;
            label1.Text = "Select A Trainee";
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 2;
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Controls.Add(backBtn, 1, 0);
            tableLayoutPanel3.Controls.Add(showGroupsBtn, 0, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(214, 273);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel3.Size = new Size(372, 174);
            tableLayoutPanel3.TabIndex = 7;
            // 
            // backBtn
            // 
            backBtn.Anchor = AnchorStyles.None;
            backBtn.Location = new Point(189, 63);
            backBtn.Name = "backBtn";
            backBtn.Size = new Size(180, 47);
            backBtn.TabIndex = 7;
            backBtn.Text = "Back";
            backBtn.UseVisualStyleBackColor = true;
            backBtn.Click += backBtn_Click;
            // 
            // showGroupsBtn
            // 
            showGroupsBtn.Anchor = AnchorStyles.None;
            showGroupsBtn.Location = new Point(3, 63);
            showGroupsBtn.Name = "showGroupsBtn";
            showGroupsBtn.Size = new Size(180, 47);
            showGroupsBtn.TabIndex = 6;
            showGroupsBtn.Text = "Available Groups";
            showGroupsBtn.UseVisualStyleBackColor = true;
            showGroupsBtn.Click += showGroupsBtn_Click;
            // 
            // assignTraineeToGroup
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            Name = "assignTraineeToGroup";
            Text = "assignTraineeToGroup";
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label label3;
        private TableLayoutPanel tableLayoutPanel2;
        private ComboBox courseList;
        private Label label2;
        private ComboBox traineeList;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel3;
        private Button backBtn;
        private Button showGroupsBtn;
    }
}