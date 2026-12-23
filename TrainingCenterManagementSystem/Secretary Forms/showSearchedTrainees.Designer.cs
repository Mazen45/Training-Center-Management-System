namespace TrainingCenterManagementSystem.Secretary_Forms
{
    partial class showSearchedTrainees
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
            traineesDisplay = new DataGridView();
            CloseBtn = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)traineesDisplay).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(traineesDisplay, 1, 1);
            tableLayoutPanel1.Controls.Add(CloseBtn, 1, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(875, 525);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // traineesDisplay
            // 
            traineesDisplay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            traineesDisplay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            traineesDisplay.Dock = DockStyle.Fill;
            traineesDisplay.Location = new Point(87, 62);
            traineesDisplay.Name = "traineesDisplay";
            traineesDisplay.RowHeadersWidth = 51;
            traineesDisplay.Size = new Size(700, 400);
            traineesDisplay.TabIndex = 0;
            // 
            // CloseBtn
            // 
            CloseBtn.Anchor = AnchorStyles.None;
            CloseBtn.Location = new Point(345, 471);
            CloseBtn.Name = "CloseBtn";
            CloseBtn.Size = new Size(183, 47);
            CloseBtn.TabIndex = 1;
            CloseBtn.Text = "Close";
            CloseBtn.UseVisualStyleBackColor = true;
            CloseBtn.Click += CloseBtn_Click;
            // 
            // showSearchedTrainees
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(875, 525);
            Controls.Add(tableLayoutPanel1);
            Name = "showSearchedTrainees";
            Text = "showSearchedTrainees";
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)traineesDisplay).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private DataGridView traineesDisplay;
        private Button CloseBtn;
    }
}