using System;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace InventoryOOP2
{
    public partial class InventoryForm : Form
    {
        private readonly Inventory inventory = new Inventory();
        private readonly InventoryDb db = new InventoryDb();
        private bool isDbConnected = false;
        public static bool IsCaptureMode = false;

        public InventoryForm()
        {
            InitializeComponent();
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            // Set default selection for Stock status
            if (cmbStockStatus.Items.Count > 0 && cmbStockStatus.SelectedIndex < 0)
            {
                cmbStockStatus.SelectedIndex = 0; // "In Stock"
            }

            // Attempt to connect to SQL Server database and initialize table if needed
            isDbConnected = db.EnsureDatabaseAndTable(out string dbMessage);

            if (isDbConnected)
            {
                this.Text = $"Inventory Manager [SQL Connected: {db.ActiveServerName} -> InventoryDB]";

                // Load existing products from SQL database
                try
                {
                    var dbProducts = db.GetAll();
                    foreach (var p in dbProducts)
                    {
                        inventory.Items.Add(p);
                    }
                }
                catch (Exception ex)
                {
                    if (!IsCaptureMode)
                    {
                        MessageBox.Show("Error loading data from SQL Server: " + ex.Message, "Database Warning",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            else
            {
                this.Text = "Inventory Manager [SQL Offline: In-Memory Mode]";

                // Starting demo data as specified in Lab 06 Section 6.3
                inventory.Add(new GeneralProduct("P01", "Rice 5kg", 450, 30, "In Stock"));
                inventory.Add(new GeneralProduct("P02", "Soybean Oil 2L", 380, 18, "In Stock"));
                inventory.Add(new PerishableProduct("P03", "Fresh Milk 1L", 95, 40, DateTime.Today.AddDays(2), "In Stock"));
                inventory.Add(new PerishableProduct("P04", "Bread", 60, 25, DateTime.Today.AddDays(6), "In Stock"));

                if (!IsCaptureMode)
                {
                    MessageBox.Show(
                        "Could not connect to SQL Server.\n\n" +
                        "Details: " + dbMessage + "\n\n" +
                        "The application is running in In-Memory mode.\n" +
                        "To connect with your database, verify your SQL Server Name in App.config.",
                        "SQL Server Connection Notice",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
            }

            // Grid -> BindingSource -> List
            productBindingSource.DataSource = inventory.Items;
            dgvProducts.DataSource = productBindingSource;

            // REMOVE FINAL PRICE and STOCK VALUE from DataGridView, keep only Price
            if (dgvProducts.Columns["FinalPrice"] != null)
                dgvProducts.Columns["FinalPrice"].Visible = false;

            if (dgvProducts.Columns["StockValue"] != null)
                dgvProducts.Columns["StockValue"].Visible = false;

            if (dgvProducts.Columns["Price"] != null)
            {
                dgvProducts.Columns["Price"].HeaderText = "Price (Tk)";
                dgvProducts.Columns["Price"].DefaultCellStyle.Format = "N2";
            }

            if (dgvProducts.Columns["StockStatus"] != null)
            {
                dgvProducts.Columns["StockStatus"].HeaderText = "Stock status";
                dgvProducts.Columns["StockStatus"].FillWeight = 120;
            }

            if (dgvProducts.Columns["Note"] != null)
                dgvProducts.Columns["Note"].FillWeight = 200;

            if (dgvProducts.Columns["Name"] != null)
                dgvProducts.Columns["Name"].FillWeight = 140;

            UpdateTotal();
            ClearForm();
        }

        // Build the right kind of object from the inputs (polymorphism: both are Products)
        private Product ReadProduct()
        {
            string chosenStatus = cmbStockStatus.SelectedItem?.ToString() ?? cmbStockStatus.Text;
            if (string.IsNullOrWhiteSpace(chosenStatus)) chosenStatus = "In Stock";

            if (rdoPerishable.Checked)
            {
                return new PerishableProduct(txtId.Text, txtName.Text, nudPrice.Value, (int)nudQty.Value, dtpExpiry.Value, chosenStatus);
            }
            return new GeneralProduct(txtId.Text, txtName.Text, nudPrice.Value, (int)nudQty.Value, chosenStatus);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                Product p = ReadProduct();

                // If SQL Server is connected, save into database
                if (isDbConnected)
                {
                    if (db.Exists(p.Id))
                        throw new InvalidOperationException("A product with ID " + p.Id + " already exists.");

                    db.Insert(p);
                }

                // Add to in-memory inventory binding list
                inventory.Add(p);
                UpdateTotal();
                ClearForm();
            }
            catch (ArgumentException ex) // bad value (thrown by a property setter)
            {
                MessageBox.Show(ex.Message, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex) // duplicate ID (thrown by Inventory.Add or DB check)
            {
                MessageBox.Show(ex.Message, "Cannot add", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                Product p = ReadProduct();

                // If SQL Server is connected, update in database
                if (isDbConnected)
                {
                    db.Update(p);
                }

                // Update in inventory binding list
                inventory.Update(p);
                productBindingSource.ResetBindings(false);
                UpdateTotal();
                ClearForm();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Check your input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cannot update", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Please select a product to delete.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Delete product " + txtId.Text + "?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // If SQL Server is connected, delete from database
                if (isDbConnected)
                {
                    db.Delete(txtId.Text);
                }

                inventory.Remove(txtId.Text);
                productBindingSource.ResetBindings(false);
                UpdateTotal();
                ClearForm();
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(ex.Message, "Cannot delete", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        // Clicking a row: DataBoundItem is the Product OBJECT behind that row
        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            Product p = (Product)dgvProducts.Rows[e.RowIndex].DataBoundItem;
            if (p == null) return;

            txtId.Text = p.Id;
            txtId.ReadOnly = true; // the ID is the key - do not change it
            txtName.Text = p.Name;
            nudPrice.Value = p.Price;
            nudQty.Value = p.Quantity;

            // Load and select the stock status in the dropdown
            if (!string.IsNullOrWhiteSpace(p.StockStatus) && cmbStockStatus.Items.Contains(p.StockStatus))
            {
                cmbStockStatus.SelectedItem = p.StockStatus;
            }
            else
            {
                cmbStockStatus.Text = p.StockStatus;
            }

            PerishableProduct perishable = p as PerishableProduct; // 'as' gives null if p is not perishable
            if (perishable != null)
            {
                rdoPerishable.Checked = true;
                dtpExpiry.Value = perishable.ExpiryDate;
                dtpExpiry.Enabled = true;
            }
            else
            {
                rdoGeneral.Checked = true;
                dtpExpiry.Enabled = false;
            }
        }

        // Search with LINQ: show only matching products (the original list is not changed)
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string key = txtSearch.Text.Trim().ToLower();
            if (key == "")
            {
                productBindingSource.DataSource = inventory.Items;
            }
            else
            {
                productBindingSource.DataSource = new BindingList<Product>(
                    inventory.Items.Where(p => p.Name.ToLower().Contains(key) ||
                                               p.Id.ToLower().Contains(key)).ToList());
            }
        }

        private void rdoType_CheckedChanged(object sender, EventArgs e)
        {
            dtpExpiry.Enabled = rdoPerishable.Checked;
        }

        private void nudQty_ValueChanged(object sender, EventArgs e)
        {
            // Auto-update suggestion in ComboBox based on quantity
            if (nudQty.Value == 0)
            {
                cmbStockStatus.SelectedItem = "Out of Stock";
            }
            else if (nudQty.Value <= 10)
            {
                cmbStockStatus.SelectedItem = "Low Stock";
            }
            else
            {
                cmbStockStatus.SelectedItem = "In Stock";
            }
        }

        private void dgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvProducts.Columns[e.ColumnIndex].Name == "StockStatus" && e.Value != null)
            {
                string status = e.Value.ToString();
                if (status == "In Stock")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(39, 174, 96);
                    e.CellStyle.Font = new Font(dgvProducts.Font, FontStyle.Bold);
                }
                else if (status == "Low Stock")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(211, 84, 0);
                    e.CellStyle.Font = new Font(dgvProducts.Font, FontStyle.Bold);
                }
                else if (status == "Out of Stock" || status == "Expired")
                {
                    e.CellStyle.ForeColor = Color.FromArgb(192, 57, 43);
                    e.CellStyle.Font = new Font(dgvProducts.Font, FontStyle.Bold);
                }
            }
        }

        private void UpdateTotal()
        {
            int inStockCount = inventory.Items.Count(p => p.StockStatus == "In Stock");
            int lowStockCount = inventory.Items.Count(p => p.StockStatus == "Low Stock");
            int outCount = inventory.Items.Count(p => p.StockStatus == "Out of Stock" || p.StockStatus == "Expired");

            lblTotal.Text = $"Stock status: {inStockCount} In Stock, {lowStockCount} Low, {outCount} Out/Expired | Total Value: Tk {inventory.TotalValue:N2}";
        }

        private string GetNextProductId()
        {
            int maxNum = 0;
            foreach (var p in inventory.Items)
            {
                if (p.Id != null && p.Id.StartsWith("P", StringComparison.OrdinalIgnoreCase))
                {
                    if (int.TryParse(p.Id.Substring(1), out int num))
                    {
                        if (num > maxNum) maxNum = num;
                    }
                }
            }
            return $"P{(maxNum + 1):D2}";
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

        public void SelectRow(int index)
        {
            if (index >= 0 && index < dgvProducts.Rows.Count)
            {
                dgvProducts.ClearSelection();
                dgvProducts.Rows[index].Selected = true;
                dgvProducts_CellClick(dgvProducts, new DataGridViewCellEventArgs(0, index));
                Application.DoEvents();
            }
        }

        public void SetSearch(string query)
        {
            txtSearch.Text = query;
            Application.DoEvents();
        }

        public void SetProductForm(string id, string name, decimal price, int qty, bool isPerishable, string status)
        {
            txtId.Text = id;
            txtId.ReadOnly = false;
            txtName.Text = name;
            nudPrice.Value = price;
            nudQty.Value = qty;
            if (isPerishable)
            {
                rdoPerishable.Checked = true;
                dtpExpiry.Value = DateTime.Today.AddDays(10);
            }
            else
            {
                rdoGeneral.Checked = true;
            }
            cmbStockStatus.SelectedItem = status;
            dgvProducts.ClearSelection();
            Application.DoEvents();
        }

        private void ClearForm()
        {
            txtId.Text = GetNextProductId();
            txtId.ReadOnly = false;
            txtName.Clear();
            nudPrice.Value = 0;
            nudQty.Value = 0;
            rdoGeneral.Checked = true;
            dtpExpiry.Value = DateTime.Today;
            dtpExpiry.Enabled = false;
            cmbStockStatus.SelectedItem = "In Stock";
            dgvProducts.ClearSelection();
        }
    }
}
