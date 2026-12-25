using System;
using System.IO;
using System.Threading;
using System.Windows.Forms;

namespace InventoryOOP2
{
    static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();

            if (args != null && args.Length > 0 && args[0] == "--screenshot")
            {
                InventoryForm.IsCaptureMode = true;

                string outDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "screenshots");
                if (!Directory.Exists(outDir))
                    Directory.CreateDirectory(outDir);

                string projectDir = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
                string rootScreenshots = Path.Combine(projectDir, "screenshots");
                if (!Directory.Exists(rootScreenshots))
                    Directory.CreateDirectory(rootScreenshots);

                // 1. Sign-In Screen
                using (var signIn = new SignInForm())
                {
                    signIn.Show();
                    signIn.SetDemoCredentials("ethila", "Ethila@123", false);
                    Thread.Sleep(250);
                    signIn.CaptureToBitmap(Path.Combine(outDir, "01_signin_screen.png"));
                    signIn.CaptureToBitmap(Path.Combine(rootScreenshots, "01_signin_screen.png"));
                    signIn.Close();
                }

                // 2. Sign-Up Screen
                using (var signUp = new SignUpForm())
                {
                    signUp.Show();
                    signUp.SetDemoFields("Torsa Tabassum Ethila", "ethila_oop2", "Staff", "Ethila@2026");
                    Thread.Sleep(250);
                    signUp.CaptureToBitmap(Path.Combine(outDir, "02_signup_screen.png"));
                    signUp.CaptureToBitmap(Path.Combine(rootScreenshots, "02_signup_screen.png"));
                    signUp.Close();
                }

                var demoUser = new User
                {
                    Id = 1,
                    Username = "ethila",
                    FullName = "Torsa Tabassum Ethila",
                    Role = "Admin"
                };

                var form = new InventoryForm(demoUser);
                form.Show();
                Application.DoEvents();
                Thread.Sleep(300);

                void SaveBoth(string fileName)
                {
                    form.CaptureToBitmap(Path.Combine(outDir, fileName));
                    form.CaptureToBitmap(Path.Combine(rootScreenshots, fileName));
                }

                // 3. Main Dashboard View (Read)
                SaveBoth("03_main_dashboard.png");

                // 4. Row Selection & Update Details (P03 Fresh Milk 1L)
                form.SelectRow(2);
                Thread.Sleep(200);
                SaveBoth("04_row_selection_update.png");

                // 5. Create New Product with Custom Stock Status selection
                form.SetProductForm("P05", "Farm Fresh Eggs 12pc", 145.00m, 5, true, "Low Stock");
                Thread.Sleep(200);
                SaveBoth("05_create_product.png");

                // 6. Live Search
                form.SetSearch("milk");
                Thread.Sleep(200);
                SaveBoth("06_live_search_filter.png");

                // 7. Delete Confirmation Dialog
                form.SetSearch("");
                Thread.Sleep(150);
                form.CaptureDeleteConfirmation(Path.Combine(outDir, "07_delete_confirmation.png"), 2);
                form.CaptureDeleteConfirmation(Path.Combine(rootScreenshots, "07_delete_confirmation.png"), 2);

                form.Close();
                return;
            }

            while (true)
            {
                using (var signInForm = new SignInForm())
                {
                    if (signInForm.ShowDialog() != DialogResult.OK || signInForm.AuthenticatedUser == null)
                        break;

                    using (var mainForm = new InventoryForm(signInForm.AuthenticatedUser))
                    {
                        Application.Run(mainForm);
                        if (!mainForm.IsLogoutRequested)
                            break;
                    }
                }
            }
        }
    }
}
