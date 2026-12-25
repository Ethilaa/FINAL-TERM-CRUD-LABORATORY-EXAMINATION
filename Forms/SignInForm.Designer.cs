namespace InventoryOOP2
{
    partial class SignInForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel card;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnSignIn;
        private System.Windows.Forms.Button btnGoSignUp;
        private System.Windows.Forms.Label lblStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            card = new System.Windows.Forms.Panel();
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            lblUsername = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            lblPassword = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            chkShowPassword = new System.Windows.Forms.CheckBox();
            btnSignIn = new System.Windows.Forms.Button();
            btnGoSignUp = new System.Windows.Forms.Button();
            lblStatus = new System.Windows.Forms.Label();
            card.SuspendLayout();
            SuspendLayout();

            // 
            // card
            // 
            card.BackColor = System.Drawing.Color.White;
            card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblSubtitle);
            card.Controls.Add(lblUsername);
            card.Controls.Add(txtUsername);
            card.Controls.Add(lblPassword);
            card.Controls.Add(txtPassword);
            card.Controls.Add(chkShowPassword);
            card.Controls.Add(btnSignIn);
            card.Controls.Add(btnGoSignUp);
            card.Controls.Add(lblStatus);
            card.Location = new System.Drawing.Point(24, 20);
            card.Name = "card";
            card.Size = new System.Drawing.Size(396, 308);
            card.TabIndex = 0;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            lblTitle.Location = new System.Drawing.Point(24, 18);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(80, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Sign In";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.8F);
            lblSubtitle.ForeColor = System.Drawing.Color.DimGray;
            lblSubtitle.Location = new System.Drawing.Point(26, 50);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(290, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Smart Inventory Management System (OOP2 & MSSQL)";
            lblSubtitle.UseMnemonic = false;

            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblUsername.Location = new System.Drawing.Point(26, 86);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(70, 17);
            lblUsername.TabIndex = 2;
            lblUsername.Text = "Username";

            // 
            // txtUsername
            // 
            txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtUsername.Location = new System.Drawing.Point(26, 108);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(342, 25);
            txtUsername.TabIndex = 3;

            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            lblPassword.Location = new System.Drawing.Point(26, 144);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(67, 17);
            lblPassword.TabIndex = 4;
            lblPassword.Text = "Password";

            // 
            // txtPassword
            // 
            txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            txtPassword.Location = new System.Drawing.Point(26, 166);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(342, 25);
            txtPassword.TabIndex = 5;
            txtPassword.UseSystemPasswordChar = true;

            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            chkShowPassword.Location = new System.Drawing.Point(26, 198);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new System.Drawing.Size(112, 21);
            chkShowPassword.TabIndex = 6;
            chkShowPassword.Text = "Show password";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            // 
            // btnSignIn
            // 
            btnSignIn.BackColor = System.Drawing.Color.FromArgb(24, 90, 157);
            btnSignIn.Cursor = System.Windows.Forms.Cursors.Hand;
            btnSignIn.FlatAppearance.BorderSize = 0;
            btnSignIn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSignIn.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnSignIn.ForeColor = System.Drawing.Color.White;
            btnSignIn.Location = new System.Drawing.Point(26, 232);
            btnSignIn.Name = "btnSignIn";
            btnSignIn.Size = new System.Drawing.Size(164, 34);
            btnSignIn.TabIndex = 7;
            btnSignIn.Text = "Sign In";
            btnSignIn.UseVisualStyleBackColor = false;
            btnSignIn.Click += BtnSignIn_Click;

            // 
            // btnGoSignUp
            // 
            btnGoSignUp.BackColor = System.Drawing.Color.FromArgb(236, 240, 245);
            btnGoSignUp.Cursor = System.Windows.Forms.Cursors.Hand;
            btnGoSignUp.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 210, 220);
            btnGoSignUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnGoSignUp.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnGoSignUp.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            btnGoSignUp.Location = new System.Drawing.Point(204, 232);
            btnGoSignUp.Name = "btnGoSignUp";
            btnGoSignUp.Size = new System.Drawing.Size(164, 34);
            btnGoSignUp.TabIndex = 8;
            btnGoSignUp.Text = "Create Account";
            btnGoSignUp.UseVisualStyleBackColor = false;
            btnGoSignUp.Click += BtnGoSignUp_Click;

            // 
            // lblStatus
            // 
            lblStatus.Font = new System.Drawing.Font("Segoe UI", 8.2F, System.Drawing.FontStyle.Italic);
            lblStatus.ForeColor = System.Drawing.Color.SteelBlue;
            lblStatus.Location = new System.Drawing.Point(26, 278);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new System.Drawing.Size(342, 18);
            lblStatus.TabIndex = 9;
            lblStatus.Text = "Checking SQL Server connection...";

            // 
            // SignInForm
            // 
            AcceptButton = btnSignIn;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            ClientSize = new System.Drawing.Size(444, 347);
            Controls.Add(card);
            Font = new System.Drawing.Font("Segoe UI", 9.5F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "SignInForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Inventory Manager — Sign In";
            Load += SignInForm_Load;
            card.ResumeLayout(false);
            card.PerformLayout();
            ResumeLayout(false);
        }
    }
}
