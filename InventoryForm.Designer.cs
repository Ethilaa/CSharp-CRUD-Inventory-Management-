namespace InventoryOOP
{
    partial class InventoryForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.BindingSource productBindingSource;
        private System.Windows.Forms.GroupBox grpProduct;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.NumericUpDown nudPrice;
        private System.Windows.Forms.Label lblQuantity;
        private System.Windows.Forms.NumericUpDown nudQty;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.RadioButton rdoGeneral;
        private System.Windows.Forms.RadioButton rdoPerishable;
        private System.Windows.Forms.Label lblExpiry;
        private System.Windows.Forms.DateTimePicker dtpExpiry;
        private System.Windows.Forms.Label lblStockStatus;
        private System.Windows.Forms.ComboBox cmbStockStatus;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.Label lblTotal;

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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            productBindingSource = new BindingSource(components);
            grpProduct = new GroupBox();
            lblId = new Label();
            txtId = new TextBox();
            lblName = new Label();
            txtName = new TextBox();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            lblQuantity = new Label();
            nudQty = new NumericUpDown();
            lblType = new Label();
            rdoGeneral = new RadioButton();
            rdoPerishable = new RadioButton();
            lblExpiry = new Label();
            dtpExpiry = new DateTimePicker();
            lblStockStatus = new Label();
            cmbStockStatus = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            lblSearch = new Label();
            txtSearch = new TextBox();
            dgvProducts = new DataGridView();
            lblTotal = new Label();
            ((System.ComponentModel.ISupportInitialize)productBindingSource).BeginInit();
            grpProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQty).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // grpProduct
            // 
            grpProduct.Controls.Add(lblId);
            grpProduct.Controls.Add(txtId);
            grpProduct.Controls.Add(lblName);
            grpProduct.Controls.Add(txtName);
            grpProduct.Controls.Add(lblPrice);
            grpProduct.Controls.Add(nudPrice);
            grpProduct.Controls.Add(lblQuantity);
            grpProduct.Controls.Add(nudQty);
            grpProduct.Controls.Add(lblType);
            grpProduct.Controls.Add(rdoGeneral);
            grpProduct.Controls.Add(rdoPerishable);
            grpProduct.Controls.Add(lblExpiry);
            grpProduct.Controls.Add(dtpExpiry);
            grpProduct.Controls.Add(lblStockStatus);
            grpProduct.Controls.Add(cmbStockStatus);
            grpProduct.Controls.Add(btnAdd);
            grpProduct.Controls.Add(btnUpdate);
            grpProduct.Controls.Add(btnDelete);
            grpProduct.Controls.Add(btnClear);
            grpProduct.Font = new Font("Segoe UI", 9F);
            grpProduct.Location = new Point(14, 14);
            grpProduct.Name = "grpProduct";
            grpProduct.Size = new Size(320, 420);
            grpProduct.TabIndex = 0;
            grpProduct.TabStop = false;
            grpProduct.Text = "Product";
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(15, 28);
            lblId.Name = "lblId";
            lblId.Size = new Size(66, 15);
            lblId.TabIndex = 0;
            lblId.Text = "Product ID:";
            // 
            // txtId
            // 
            txtId.Location = new Point(100, 25);
            txtId.Name = "txtId";
            txtId.Size = new Size(200, 23);
            txtId.TabIndex = 1;
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(15, 64);
            lblName.Name = "lblName";
            lblName.Size = new Size(42, 15);
            lblName.TabIndex = 2;
            lblName.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(100, 61);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 23);
            txtName.TabIndex = 3;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(15, 100);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(60, 15);
            lblPrice.TabIndex = 4;
            lblPrice.Text = "Price (Tk):";
            // 
            // nudPrice
            // 
            nudPrice.DecimalPlaces = 2;
            nudPrice.Location = new Point(100, 97);
            nudPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudPrice.Name = "nudPrice";
            nudPrice.Size = new Size(200, 23);
            nudPrice.TabIndex = 5;
            // 
            // lblQuantity
            // 
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(15, 136);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Size = new Size(56, 15);
            lblQuantity.TabIndex = 6;
            lblQuantity.Text = "Quantity:";
            // 
            // nudQty
            // 
            nudQty.Location = new Point(100, 133);
            nudQty.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudQty.Name = "nudQty";
            nudQty.Size = new Size(200, 23);
            nudQty.TabIndex = 7;
            nudQty.ValueChanged += nudQty_ValueChanged;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(15, 172);
            lblType.Name = "lblType";
            lblType.Size = new Size(35, 15);
            lblType.TabIndex = 8;
            lblType.Text = "Type:";
            // 
            // rdoGeneral
            // 
            rdoGeneral.AutoSize = true;
            rdoGeneral.Checked = true;
            rdoGeneral.Location = new Point(100, 170);
            rdoGeneral.Name = "rdoGeneral";
            rdoGeneral.Size = new Size(65, 19);
            rdoGeneral.TabIndex = 9;
            rdoGeneral.TabStop = true;
            rdoGeneral.Text = "General";
            rdoGeneral.UseVisualStyleBackColor = true;
            rdoGeneral.CheckedChanged += rdoType_CheckedChanged;
            // 
            // rdoPerishable
            // 
            rdoPerishable.AutoSize = true;
            rdoPerishable.Location = new Point(180, 170);
            rdoPerishable.Name = "rdoPerishable";
            rdoPerishable.Size = new Size(79, 19);
            rdoPerishable.TabIndex = 10;
            rdoPerishable.Text = "Perishable";
            rdoPerishable.UseVisualStyleBackColor = true;
            rdoPerishable.CheckedChanged += rdoType_CheckedChanged;
            // 
            // lblExpiry
            // 
            lblExpiry.AutoSize = true;
            lblExpiry.Location = new Point(15, 208);
            lblExpiry.Name = "lblExpiry";
            lblExpiry.Size = new Size(67, 15);
            lblExpiry.TabIndex = 11;
            lblExpiry.Text = "Expiry date:";
            // 
            // dtpExpiry
            // 
            dtpExpiry.Enabled = false;
            dtpExpiry.Format = DateTimePickerFormat.Short;
            dtpExpiry.Location = new Point(100, 204);
            dtpExpiry.Name = "dtpExpiry";
            dtpExpiry.Size = new Size(200, 23);
            dtpExpiry.TabIndex = 12;
            // 
            // lblStockStatus
            // 
            lblStockStatus.AutoSize = true;
            lblStockStatus.Location = new Point(15, 244);
            lblStockStatus.Name = "lblStockStatus";
            lblStockStatus.Size = new Size(73, 15);
            lblStockStatus.TabIndex = 13;
            lblStockStatus.Text = "Stock status:";
            // 
            // cmbStockStatus
            // 
            cmbStockStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStockStatus.FormattingEnabled = true;
            cmbStockStatus.Items.AddRange(new object[] { "In Stock", "Low Stock", "Out of Stock", "Expired" });
            cmbStockStatus.Location = new Point(100, 240);
            cmbStockStatus.Name = "cmbStockStatus";
            cmbStockStatus.Size = new Size(200, 23);
            cmbStockStatus.TabIndex = 14;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.Navy;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(20, 288);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(130, 35);
            btnAdd.TabIndex = 15;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.Green;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(170, 288);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(130, 35);
            btnUpdate.TabIndex = 16;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(192, 57, 43);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(20, 335);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(130, 35);
            btnDelete.TabIndex = 17;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(127, 140, 141);
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(170, 335);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(130, 35);
            btnClear.TabIndex = 18;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblSearch.Location = new Point(350, 18);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(52, 17);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search:";
            // 
            // txtSearch
            // 
            txtSearch.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            txtSearch.Font = new Font("Segoe UI", 9.5F);
            txtSearch.Location = new Point(408, 14);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search by ID or Name...";
            txtSearch.Size = new Size(606, 24);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(240, 243, 244);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvProducts.DefaultCellStyle = dataGridViewCellStyle2;
            dgvProducts.Location = new Point(350, 48);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.Size = new Size(664, 420);
            dgvProducts.TabIndex = 3;
            dgvProducts.CellClick += dgvProducts_CellClick;
            dgvProducts.CellFormatting += dgvProducts_CellFormatting;
            // 
            // lblTotal
            // 
            lblTotal.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblTotal.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(44, 62, 80);
            lblTotal.Location = new Point(350, 476);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(664, 25);
            lblTotal.TabIndex = 4;
            lblTotal.Text = "Stock status: Loading...";
            lblTotal.TextAlign = ContentAlignment.MiddleRight;
            // 
            // InventoryForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(1029, 514);
            Controls.Add(lblTotal);
            Controls.Add(dgvProducts);
            Controls.Add(txtSearch);
            Controls.Add(lblSearch);
            Controls.Add(grpProduct);
            Font = new Font("Segoe UI", 9F);
            MinimumSize = new Size(950, 510);
            Name = "InventoryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inventory Manager";
            Load += InventoryForm_Load;
            ((System.ComponentModel.ISupportInitialize)productBindingSource).EndInit();
            grpProduct.ResumeLayout(false);
            grpProduct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQty).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }
    }
}
