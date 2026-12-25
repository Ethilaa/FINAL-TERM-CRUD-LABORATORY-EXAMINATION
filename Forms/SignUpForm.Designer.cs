namespace InventoryOOP2
{
    partial class SignUpForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel card;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblFullName;
        private System.Windows.Forms.TextBox txtFullName;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Label lblConfirm;
        private System.Windows.Forms.TextBox txtConfirm;
        private System.Windows.Forms.CheckBox chkShowPassword;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Button btnCancel;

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
            lblFullName = new System.Windows.Forms.Label();
            txtFullName = new System.Windows.Forms.TextBox();
            lblUsername = new System.Windows.Forms.Label();
            txtUsername = new System.Windows.Forms.TextBox();
            lblRole = new System.Windows.Forms.Label();
            cmbRole = new System.Windows.Forms.ComboBox();
            lblPassword = new System.Windows.Forms.Label();
            txtPassword = new System.Windows.Forms.TextBox();
            lblConfirm = new System.Windows.Forms.Label();
            txtConfirm = new System.Windows.Forms.TextBox();
            chkShowPassword = new System.Windows.Forms.CheckBox();
            btnRegister = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            card.SuspendLayout();
            SuspendLayout();

            // 
            // card
            // 
            card.BackColor = System.Drawing.Color.White;
            card.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            card.Controls.Add(lblTitle);
            card.Controls.Add(lblSubtitle);
            card.Controls.Add(lblFullName);
            card.Controls.Add(txtFullName);
            card.Controls.Add(lblUsername);
            card.Controls.Add(txtUsername);
            card.Controls.Add(lblRole);
            card.Controls.Add(cmbRole);
            card.Controls.Add(lblPassword);
            card.Controls.Add(txtPassword);
            card.Controls.Add(lblConfirm);
            card.Controls.Add(txtConfirm);
            card.Controls.Add(chkShowPassword);
            card.Controls.Add(btnRegister);
            card.Controls.Add(btnCancel);
            card.Location = new System.Drawing.Point(24, 18);
            card.Name = "card";
            card.Size = new System.Drawing.Size(396, 404);
            card.TabIndex = 0;

            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            lblTitle.Location = new System.Drawing.Point(24, 14);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(164, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Create Account";

            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 8.8F);
            lblSubtitle.ForeColor = System.Drawing.Color.DimGray;
            lblSubtitle.Location = new System.Drawing.Point(26, 46);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(270, 15);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Register a new user (salted SHA-256 password hash)";

            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new System.Drawing.Font("Segoe UI", 9.2F, System.Drawing.FontStyle.Bold);
            lblFullName.Location = new System.Drawing.Point(26, 78);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new System.Drawing.Size(68, 17);
            lblFullName.TabIndex = 2;
            lblFullName.Text = "Full Name";

            // 
            // txtFullName
            // 
            txtFullName.Location = new System.Drawing.Point(26, 98);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new System.Drawing.Size(342, 24);
            txtFullName.TabIndex = 3;

            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.Font = new System.Drawing.Font("Segoe UI", 9.2F, System.Drawing.FontStyle.Bold);
            lblUsername.Location = new System.Drawing.Point(26, 130);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new System.Drawing.Size(68, 17);
            lblUsername.TabIndex = 4;
            lblUsername.Text = "Username";

            // 
            // txtUsername
            // 
            txtUsername.Location = new System.Drawing.Point(26, 150);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new System.Drawing.Size(210, 24);
            txtUsername.TabIndex = 5;

            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.Font = new System.Drawing.Font("Segoe UI", 9.2F, System.Drawing.FontStyle.Bold);
            lblRole.Location = new System.Drawing.Point(248, 130);
            lblRole.Name = "lblRole";
            lblRole.Size = new System.Drawing.Size(35, 17);
            lblRole.TabIndex = 6;
            lblRole.Text = "Role";

            // 
            // cmbRole
            // 
            cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbRole.FormattingEnabled = true;
            cmbRole.Items.AddRange(new object[] { "Staff", "Manager", "Admin" });
            cmbRole.Location = new System.Drawing.Point(248, 150);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new System.Drawing.Size(120, 24);
            cmbRole.TabIndex = 7;

            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new System.Drawing.Font("Segoe UI", 9.2F, System.Drawing.FontStyle.Bold);
            lblPassword.Location = new System.Drawing.Point(26, 184);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new System.Drawing.Size(145, 17);
            lblPassword.TabIndex = 8;
            lblPassword.Text = "Password (min 6 chars)";

            // 
            // txtPassword
            // 
            txtPassword.Location = new System.Drawing.Point(26, 204);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new System.Drawing.Size(342, 24);
            txtPassword.TabIndex = 9;
            txtPassword.UseSystemPasswordChar = true;

            // 
            // lblConfirm
            // 
            lblConfirm.AutoSize = true;
            lblConfirm.Font = new System.Drawing.Font("Segoe UI", 9.2F, System.Drawing.FontStyle.Bold);
            lblConfirm.Location = new System.Drawing.Point(26, 238);
            lblConfirm.Name = "lblConfirm";
            lblConfirm.Size = new System.Drawing.Size(118, 17);
            lblConfirm.TabIndex = 10;
            lblConfirm.Text = "Confirm Password";

            // 
            // txtConfirm
            // 
            txtConfirm.Location = new System.Drawing.Point(26, 258);
            txtConfirm.Name = "txtConfirm";
            txtConfirm.Size = new System.Drawing.Size(342, 24);
            txtConfirm.TabIndex = 11;
            txtConfirm.UseSystemPasswordChar = true;

            // 
            // chkShowPassword
            // 
            chkShowPassword.AutoSize = true;
            chkShowPassword.ForeColor = System.Drawing.Color.FromArgb(64, 64, 64);
            chkShowPassword.Location = new System.Drawing.Point(26, 292);
            chkShowPassword.Name = "chkShowPassword";
            chkShowPassword.Size = new System.Drawing.Size(118, 21);
            chkShowPassword.TabIndex = 12;
            chkShowPassword.Text = "Show passwords";
            chkShowPassword.UseVisualStyleBackColor = true;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;

            // 
            // btnRegister
            // 
            btnRegister.BackColor = System.Drawing.Color.FromArgb(22, 128, 61);
            btnRegister.Cursor = System.Windows.Forms.Cursors.Hand;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnRegister.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnRegister.ForeColor = System.Drawing.Color.White;
            btnRegister.Location = new System.Drawing.Point(26, 332);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new System.Drawing.Size(164, 34);
            btnRegister.TabIndex = 13;
            btnRegister.Text = "Sign Up";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += BtnRegister_Click;

            // 
            // btnCancel
            // 
            btnCancel.BackColor = System.Drawing.Color.FromArgb(236, 240, 245);
            btnCancel.Cursor = System.Windows.Forms.Cursors.Hand;
            btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(200, 210, 220);
            btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnCancel.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            btnCancel.ForeColor = System.Drawing.Color.FromArgb(24, 49, 83);
            btnCancel.Location = new System.Drawing.Point(204, 332);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(164, 34);
            btnCancel.TabIndex = 14;
            btnCancel.Text = "Back to Sign In";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;

            // 
            // SignUpForm
            // 
            AcceptButton = btnRegister;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            BackColor = System.Drawing.Color.FromArgb(245, 247, 250);
            ClientSize = new System.Drawing.Size(444, 441);
            Controls.Add(card);
            Font = new System.Drawing.Font("Segoe UI", 9.5F);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "SignUpForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Inventory Manager — Sign Up";
            card.ResumeLayout(false);
            card.PerformLayout();
            ResumeLayout(false);
        }
    }
}
