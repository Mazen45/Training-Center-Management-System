namespace TrainingCenterManagementSystem.Admin_Forms
{
    partial class reportPaymentsPerCourse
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
            paymentPerCourseDisplay = new DataGridView();
            CloseBtn = new Button();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)paymentPerCourseDisplay).BeginInit();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(paymentPerCourseDisplay, 1, 1);
            tableLayoutPanel1.Controls.Add(CloseBtn, 1, 2);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(957, 555);
            tableLayoutPanel1.TabIndex = 2;
            // 
            // paymentPerCourseDisplay
            // 
            paymentPerCourseDisplay.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            paymentPerCourseDisplay.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            paymentPerCourseDisplay.Dock = DockStyle.Fill;
            paymentPerCourseDisplay.Location = new Point(128, 77);
            paymentPerCourseDisplay.Name = "paymentPerCourseDisplay";
            paymentPerCourseDisplay.RowHeadersWidth = 51;
            paymentPerCourseDisplay.Size = new Size(700, 400);
            paymentPerCourseDisplay.TabIndex = 0;
            // 
            // CloseBtn
            // 
            CloseBtn.Anchor = AnchorStyles.None;
            CloseBtn.Location = new Point(386, 494);
            CloseBtn.Name = "CloseBtn";
            CloseBtn.Size = new Size(183, 47);
            CloseBtn.TabIndex = 1;
            CloseBtn.Text = "Close";
            CloseBtn.UseVisualStyleBackColor = true;
            CloseBtn.Click += CloseBtn_Click;
            // 
            // reportPaymentsPerCourse
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(957, 555);
            Controls.Add(tableLayoutPanel1);
            Name = "reportPaymentsPerCourse";
            Text = "reportPaymentsPerCourse";
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)paymentPerCourseDisplay).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private DataGridView paymentPerCourseDisplay;
        private Button CloseBtn;
    }
}