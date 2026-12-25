using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryOOP2
{
    public partial class SignUpForm : Form
    {
        private readonly InventoryDb db;
        private readonly List<User> offlineUsers;

        public User CreatedUser { get; private set; }

        public SignUpForm(InventoryDb connectedDb = null, List<User> fallbackUsers = null)
        {
            db = connectedDb;
            offlineUsers = fallbackUsers ?? new List<User>();
            InitializeComponent();
            if (cmbRole.Items.Count > 0)
            {
                cmbRole.SelectedIndex = 0;
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            bool show = chkShowPassword.Checked;
            txtPassword.UseSystemPasswordChar = !show;
            txtConfirm.UseSystemPasswordChar = !show;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            string fullName = txtFullName.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;
            string confirm = txtConfirm.Text;
            string role = cmbRole.SelectedItem?.ToString() ?? "Staff";

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(username))
            {
                MessageBox.Show("Full Name and Username are required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (username.Length < 3)
            {
                MessageBox.Show("Username must be at least 3 characters.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 6)
            {
                MessageBox.Show("Password must be at least 6 characters.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password != confirm)
            {
                MessageBox.Show("Passwords do not match.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                if (db != null)
                {
                    CreatedUser = db.RegisterUser(username, fullName, password, role);
                }
                else
                {
                    foreach (var existing in offlineUsers)
                    {
                        if (existing.Username.Equals(username, StringComparison.OrdinalIgnoreCase))
                            throw new InvalidOperationException($"Username '{username}' is already taken.");
                    }

                    CreatedUser = new User
                    {
                        Id = offlineUsers.Count + 1,
                        Username = username,
                        FullName = fullName,
                        Role = role,
                        PasswordHash = PasswordHasher.HashPassword(password),
                        CreatedAt = DateTime.Now
                    };
                    offlineUsers.Add(CreatedUser);
                }

                MessageBox.Show($"Account '{CreatedUser.Username}' created successfully! You can now sign in.",
                    "Sign Up Successful", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Registration Failed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void SetDemoFields(string fullName, string username, string role, string password)
        {
            txtFullName.Text = fullName;
            txtUsername.Text = username;
            cmbRole.SelectedItem = role;
            txtPassword.Text = password;
            txtConfirm.Text = password;
            Application.DoEvents();
        }

        public void CaptureToBitmap(string filePath)
        {
            Application.DoEvents();
            using (var bmp = new Bitmap(this.Width, this.Height))
            {
                this.DrawToBitmap(bmp, new Rectangle(0, 0, this.Width, this.Height));
                bmp.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);
            }
        }
    }
}
