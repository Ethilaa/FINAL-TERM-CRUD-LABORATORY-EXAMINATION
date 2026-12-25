using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryOOP2
{
    public partial class SignInForm : Form
    {
        private readonly InventoryDb db = new InventoryDb();
        private bool isDbConnected = false;

        // Offline demo fallback users (salted SHA-256 hashes)
        private static readonly List<User> offlineUsers = new List<User>
        {
            new User
            {
                Id = 1,
                Username = "ethila",
                FullName = "Torsa Tabassum Ethila",
                PasswordHash = PasswordHasher.HashPassword("Ethila@123"),
                Role = "Admin"
            },
            new User
            {
                Id = 2,
                Username = "staff",
                FullName = "Ethila Staff",
                PasswordHash = PasswordHasher.HashPassword("Staff@123"),
                Role = "Staff"
            }
        };

        public User AuthenticatedUser { get; private set; }

        public SignInForm()
        {
            InitializeComponent();
        }

        private void SignInForm_Load(object sender, EventArgs e)
        {
            isDbConnected = db.EnsureDatabaseAndTable(out string msg);
            if (isDbConnected)
            {
                lblStatus.Text = $"SQL Connected: {db.ActiveServerName} (InventoryOOP2_AssignmentDB)";
                lblStatus.ForeColor = Color.FromArgb(22, 128, 61);
            }
            else
            {
                lblStatus.Text = "SQL Offline: Running in Demo In-Memory Auth Mode";
                lblStatus.ForeColor = Color.DarkOrange;
            }
        }

        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
        }

        private void BtnSignIn_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both username and password.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                User user = null;
                if (isDbConnected)
                {
                    user = db.AuthenticateUser(username, password);
                }
                else
                {
                    foreach (var u in offlineUsers)
                    {
                        if (u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
                            PasswordHasher.VerifyPassword(password, u.PasswordHash))
                        {
                            user = u;
                            break;
                        }
                    }
                }

                if (user == null)
                {
                    MessageBox.Show("Invalid username or password.", "Authentication Failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                    return;
                }

                AuthenticatedUser = user;
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sign-in error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnGoSignUp_Click(object sender, EventArgs e)
        {
            using (var signUp = new SignUpForm(isDbConnected ? db : null, offlineUsers))
            {
                if (signUp.ShowDialog(this) == DialogResult.OK && signUp.CreatedUser != null)
                {
                    txtUsername.Text = signUp.CreatedUser.Username;
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
        }

        public void SetDemoCredentials(string username, string password, bool showPassword = false)
        {
            txtUsername.Text = username;
            txtPassword.Text = password;
            chkShowPassword.Checked = showPassword;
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
