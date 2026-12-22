namespace TrainingCenterManagementSystem
{
    partial class ShowSearchedCourse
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
            courseDisplay = new DataGridView();
            CloseBtn = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)courseDisplay).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(courseDisplay, 1, 1);
            tableLayoutPanel1.Controls.Add(CloseBtn, 1, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(880, 517);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // courseDisplay
            // 
            courseDisplay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            courseDisplay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            courseDisplay.Dock = DockStyle.Fill;
            courseDisplay.Location = new Point(90, 58);
            courseDisplay.Name = "courseDisplay";
            courseDisplay.RowHeadersWidth = 51;
            courseDisplay.Size = new Size(700, 400);
            courseDisplay.TabIndex = 0;
            // 
            // CloseBtn
            // 
            CloseBtn.Anchor = AnchorStyles.None;
            CloseBtn.Location = new Point(348, 465);
            CloseBtn.Name = "CloseBtn";
            CloseBtn.Size = new Size(183, 47);
            CloseBtn.TabIndex = 1;
            CloseBtn.Text = "Close";
            CloseBtn.UseVisualStyleBackColor = true;
            CloseBtn.Click += CloseBtn_Click;
            // 
            // ShowSearchedCourse
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(880, 517);
            Controls.Add(tableLayoutPanel1);
            Name = "ShowSearchedCourse";
            Text = "ShowSearchedCourse";
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)courseDisplay).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private DataGridView courseDisplay;
        private Button CloseBtn;
    }
}