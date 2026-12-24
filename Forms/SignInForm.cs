using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryOOP
{
    public class SignInForm : Form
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

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblPassword;
        private TextBox txtPassword;
        private CheckBox chkShowPassword;
        private Button btnSignIn;
        private Button btnGoSignUp;
        private Label lblStatus;

        public User AuthenticatedUser { get; private set; }

        public SignInForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Inventory Manager — Sign In";
            this.Size = new Size(460, 386);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5F);

            var card = new Panel
            {
                Location = new Point(24, 20),
                Size = new Size(396, 308),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblTitle = new Label
            {
                Text = "Sign In",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 49, 83),
                Location = new Point(24, 18),
                AutoSize = true
            };

            lblSubtitle = new Label
            {
                Text = "Smart Inventory Management System (OOP & MSSQL)",
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = Color.DimGray,
                Location = new Point(26, 50),
                AutoSize = true,
                UseMnemonic = false
            };

            lblUsername = new Label
            {
                Text = "Username",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(26, 86),
                AutoSize = true
            };

            txtUsername = new TextBox
            {
                Location = new Point(26, 108),
                Size = new Size(342, 26),
                Font = new Font("Segoe UI", 10F)
            };

            lblPassword = new Label
            {
                Text = "Password",
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Location = new Point(26, 144),
                AutoSize = true
            };

            txtPassword = new TextBox
            {
                Location = new Point(26, 166),
                Size = new Size(342, 26),
                Font = new Font("Segoe UI", 10F),
                UseSystemPasswordChar = true
            };

            chkShowPassword = new CheckBox
            {
                Text = "Show password",
                Location = new Point(26, 198),
                AutoSize = true,
                ForeColor = Color.FromArgb(64, 64, 64)
            };
            chkShowPassword.CheckedChanged += (s, e) =>
            {
                txtPassword.UseSystemPasswordChar = !chkShowPassword.Checked;
            };

            btnSignIn = new Button
            {
                Text = "Sign In",
                Location = new Point(26, 232),
                Size = new Size(164, 34),
                BackColor = Color.FromArgb(24, 90, 157),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnSignIn.FlatAppearance.BorderSize = 0;
            btnSignIn.Click += BtnSignIn_Click;

            btnGoSignUp = new Button
            {
                Text = "Create Account",
                Location = new Point(204, 232),
                Size = new Size(164, 34),
                BackColor = Color.FromArgb(236, 240, 245),
                ForeColor = Color.FromArgb(24, 49, 83),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnGoSignUp.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 220);
            btnGoSignUp.Click += BtnGoSignUp_Click;

            lblStatus = new Label
            {
                Text = "Checking SQL Server connection...",
                Font = new Font("Segoe UI", 8.2F, FontStyle.Italic),
                ForeColor = Color.SteelBlue,
                Location = new Point(26, 278),
                Size = new Size(342, 18)
            };

            card.Controls.AddRange(new Control[]
            {
                lblTitle, lblSubtitle, lblUsername, txtUsername,
                lblPassword, txtPassword, chkShowPassword,
                btnSignIn, btnGoSignUp, lblStatus
            });

            this.Controls.Add(card);
            this.AcceptButton = btnSignIn;
            this.Load += SignInForm_Load;
        }

        private void SignInForm_Load(object sender, EventArgs e)
        {
            isDbConnected = db.EnsureDatabaseAndTable(out string msg);
            if (isDbConnected)
            {
                lblStatus.Text = $"SQL Connected: {db.ActiveServerName} (InventoryOOP_AssignmentDB)";
                lblStatus.ForeColor = Color.FromArgb(22, 128, 61);
            }
            else
            {
                lblStatus.Text = "SQL Offline: Running in Demo In-Memory Auth Mode";
                lblStatus.ForeColor = Color.DarkOrange;
            }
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
