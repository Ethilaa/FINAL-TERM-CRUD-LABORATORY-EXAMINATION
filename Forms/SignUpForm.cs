using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace InventoryOOP
{
    public class SignUpForm : Form
    {
        private readonly InventoryDb db;
        private readonly List<User> offlineUsers;

        private Label lblTitle;
        private Label lblSubtitle;
        private Label lblFullName;
        private TextBox txtFullName;
        private Label lblUsername;
        private TextBox txtUsername;
        private Label lblRole;
        private ComboBox cmbRole;
        private Label lblPassword;
        private TextBox txtPassword;
        private Label lblConfirm;
        private TextBox txtConfirm;
        private CheckBox chkShowPassword;
        private Button btnRegister;
        private Button btnCancel;

        public User CreatedUser { get; private set; }

        public SignUpForm(InventoryDb connectedDb = null, List<User> fallbackUsers = null)
        {
            db = connectedDb;
            offlineUsers = fallbackUsers ?? new List<User>();
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "Inventory Manager — Sign Up";
            this.Size = new Size(460, 480);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.BackColor = Color.FromArgb(245, 247, 250);
            this.Font = new Font("Segoe UI", 9.5F);

            var card = new Panel
            {
                Location = new Point(24, 18),
                Size = new Size(396, 404),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            lblTitle = new Label
            {
                Text = "Create Account",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(24, 49, 83),
                Location = new Point(24, 14),
                AutoSize = true
            };

            lblSubtitle = new Label
            {
                Text = "Register a new user (salted SHA-256 password hash)",
                Font = new Font("Segoe UI", 8.8F),
                ForeColor = Color.DimGray,
                Location = new Point(26, 46),
                AutoSize = true
            };

            lblFullName = new Label { Text = "Full Name", Font = new Font("Segoe UI", 9.2F, FontStyle.Bold), Location = new Point(26, 78), AutoSize = true };
            txtFullName = new TextBox { Location = new Point(26, 98), Size = new Size(342, 25) };

            lblUsername = new Label { Text = "Username", Font = new Font("Segoe UI", 9.2F, FontStyle.Bold), Location = new Point(26, 130), AutoSize = true };
            txtUsername = new TextBox { Location = new Point(26, 150), Size = new Size(210, 25) };

            lblRole = new Label { Text = "Role", Font = new Font("Segoe UI", 9.2F, FontStyle.Bold), Location = new Point(248, 130), AutoSize = true };
            cmbRole = new ComboBox
            {
                Location = new Point(248, 150),
                Size = new Size(120, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbRole.Items.AddRange(new object[] { "Staff", "Manager", "Admin" });
            cmbRole.SelectedIndex = 0;

            lblPassword = new Label { Text = "Password (min 6 chars)", Font = new Font("Segoe UI", 9.2F, FontStyle.Bold), Location = new Point(26, 184), AutoSize = true };
            txtPassword = new TextBox { Location = new Point(26, 204), Size = new Size(342, 25), UseSystemPasswordChar = true };

            lblConfirm = new Label { Text = "Confirm Password", Font = new Font("Segoe UI", 9.2F, FontStyle.Bold), Location = new Point(26, 238), AutoSize = true };
            txtConfirm = new TextBox { Location = new Point(26, 258), Size = new Size(342, 25), UseSystemPasswordChar = true };

            chkShowPassword = new CheckBox
            {
                Text = "Show passwords",
                Location = new Point(26, 292),
                AutoSize = true,
                ForeColor = Color.FromArgb(64, 64, 64)
            };
            chkShowPassword.CheckedChanged += (s, e) =>
            {
                bool show = chkShowPassword.Checked;
                txtPassword.UseSystemPasswordChar = !show;
                txtConfirm.UseSystemPasswordChar = !show;
            };

            btnRegister = new Button
            {
                Text = "Sign Up",
                Location = new Point(26, 332),
                Size = new Size(164, 34),
                BackColor = Color.FromArgb(22, 128, 61),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Click += BtnRegister_Click;

            btnCancel = new Button
            {
                Text = "Back to Sign In",
                Location = new Point(204, 332),
                Size = new Size(164, 34),
                BackColor = Color.FromArgb(236, 240, 245),
                ForeColor = Color.FromArgb(24, 49, 83),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(200, 210, 220);
            btnCancel.Click += (s, e) =>
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            };

            card.Controls.AddRange(new Control[]
            {
                lblTitle, lblSubtitle,
                lblFullName, txtFullName,
                lblUsername, txtUsername,
                lblRole, cmbRole,
                lblPassword, txtPassword,
                lblConfirm, txtConfirm,
                chkShowPassword, btnRegister, btnCancel
            });

            this.Controls.Add(card);
            this.AcceptButton = btnRegister;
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
