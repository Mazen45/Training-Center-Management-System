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
            backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            rdoSecretary = new RadioButton();
            rdoAdmin = new RadioButton();
            loginBtn = new Button();
            tableLayoutPanel2 = new TableLayoutPanel();
            label2 = new Label();
            usernameBx = new TextBox();
            pswdBx = new TextBox();
            label3 = new Label();
            label1 = new Label();
            tableLayoutPanel1 = new TableLayoutPanel();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            SuspendLayout();
            // 
            // rdoSecretary
            // 
            rdoSecretary.Anchor = AnchorStyles.Left;
            rdoSecretary.AutoSize = true;
            rdoSecretary.Location = new Point(195, 161);
            rdoSecretary.Name = "rdoSecretary";
            rdoSecretary.Size = new Size(91, 24);
            rdoSecretary.TabIndex = 6;
            rdoSecretary.TabStop = true;
            rdoSecretary.Text = "Secretary";
            rdoSecretary.UseVisualStyleBackColor = true;
            // 
            // rdoAdmin
            // 
            rdoAdmin.Anchor = AnchorStyles.Right;
            rdoAdmin.AutoSize = true;
            rdoAdmin.Location = new Point(115, 161);
            rdoAdmin.Name = "rdoAdmin";
            rdoAdmin.Size = new Size(74, 24);
            rdoAdmin.TabIndex = 7;
            rdoAdmin.TabStop = true;
            rdoAdmin.Text = "Admin";
            rdoAdmin.UseVisualStyleBackColor = true;
            // 
            // loginBtn
            // 
            loginBtn.Anchor = AnchorStyles.None;
            loginBtn.Location = new Point(315, 386);
            loginBtn.Name = "loginBtn";
            loginBtn.Size = new Size(169, 49);
            loginBtn.TabIndex = 8;
            loginBtn.Text = "Login";
            loginBtn.UseVisualStyleBackColor = true;
            loginBtn.Click += loginBtn_Click;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 2;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Controls.Add(label2, 0, 0);
            tableLayoutPanel2.Controls.Add(rdoSecretary, 1, 2);
            tableLayoutPanel2.Controls.Add(rdoAdmin, 0, 2);
            tableLayoutPanel2.Controls.Add(usernameBx, 1, 0);
            tableLayoutPanel2.Controls.Add(pswdBx, 1, 1);
            tableLayoutPanel2.Controls.Add(label3, 0, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Location = new Point(208, 159);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 3;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel2.Size = new Size(384, 209);
            tableLayoutPanel2.TabIndex = 10;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.None;
            label2.AutoSize = true;
            label2.Location = new Point(58, 24);
            label2.Name = "label2";
            label2.Size = new Size(75, 20);
            label2.TabIndex = 2;
            label2.Text = "Username";
            // 
            // usernameBx
            // 
            usernameBx.Anchor = AnchorStyles.None;
            usernameBx.Location = new Point(197, 15);
            usernameBx.Multiline = true;
            usernameBx.Name = "usernameBx";
            usernameBx.Size = new Size(181, 38);
            usernameBx.TabIndex = 5;
            // 
            // pswdBx
            // 
            pswdBx.Anchor = AnchorStyles.None;
            pswdBx.Location = new Point(197, 84);
            pswdBx.Multiline = true;
            pswdBx.Name = "pswdBx";
            pswdBx.PasswordChar = '*';
            pswdBx.Size = new Size(181, 38);
            pswdBx.TabIndex = 3;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.None;
            label3.AutoSize = true;
            label3.Location = new Point(61, 93);
            label3.Name = "label3";
            label3.Size = new Size(70, 20);
            label3.TabIndex = 4;
            label3.Text = "Password";
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.None;
            label1.AutoSize = true;
            label1.Location = new Point(280, 68);
            label1.Name = "label1";
            label1.Size = new Size(240, 20);
            label1.TabIndex = 0;
            label1.Text = "Enter your username and password";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.AutoSize = true;
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle());
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Controls.Add(loginBtn, 1, 2);
            tableLayoutPanel1.Controls.Add(label1, 1, 0);
            tableLayoutPanel1.Controls.Add(tableLayoutPanel2, 1, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 3;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 66.6666641F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle());
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Size = new Size(800, 450);
            tableLayoutPanel1.TabIndex = 10;
            // 
            // loginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tableLayoutPanel1);
            Name = "loginForm";
            Text = "Login";
            Load += Form1_Load;
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
        private RadioButton rdoSecretary;
        private RadioButton rdoAdmin;
        private Button loginBtn;
        private TableLayoutPanel tableLayoutPanel2;
        private Label label2;
        private TextBox usernameBx;
        private TextBox pswdBx;
        private Label label3;
        private Label label1;
        private TableLayoutPanel tableLayoutPanel1;
    }
}
