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
                var form = new InventoryForm();
                form.Show();
                Application.DoEvents();
                Thread.Sleep(300);

                string outDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "screenshots");
                if (!Directory.Exists(outDir))
                    Directory.CreateDirectory(outDir);

                // Also save to root project directory for git repo
                string projectDir = Path.GetFullPath(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", ".."));
                string rootScreenshots = Path.Combine(projectDir, "screenshots");
                if (!Directory.Exists(rootScreenshots))
                    Directory.CreateDirectory(rootScreenshots);

                void SaveBoth(string fileName)
                {
                    form.CaptureToBitmap(Path.Combine(outDir, fileName));
                    form.CaptureToBitmap(Path.Combine(rootScreenshots, fileName));
                }

                // 1. Main Dashboard View
                SaveBoth("01_main_dashboard.png");

                // 2. Row Selection & Details (P03 Fresh Milk 1L)
                form.SelectRow(2);
                Thread.Sleep(200);
                SaveBoth("02_row_selection_crud.png");

                // 3. New Product input with Custom Stock Status selection
                form.SetProductForm("P05", "Farm Fresh Eggs 12pc", 145.00m, 5, true, "Low Stock");
                Thread.Sleep(200);
                SaveBoth("03_add_product_and_stock_status.png");

                // 4. Live Search
                form.SetSearch("milk");
                Thread.Sleep(200);
                SaveBoth("04_live_search_filter.png");

                form.Close();
                return;
            }

            Application.Run(new InventoryForm());
        }
    }
}
