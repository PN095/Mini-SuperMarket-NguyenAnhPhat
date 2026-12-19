using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormPOS : Form
{
    private readonly List<CartItemDto> _cart = [];
    private readonly TextBox txtBarcode = new();
    private readonly TextBox txtCustomerPhone = new();
    private readonly TextBox txtCashReceived = new();
    private readonly Label lblCustomerName = new();
    private readonly Label lblTotalAmount = new();
    private readonly Label lblChange = new();
    private readonly DataGridView dgvCart = new();

    public FormPOS()
    {
        BuildLayout();
        SetupCartGrid();
        KeyPreview = true;
        KeyDown += (_, e) => { if (e.KeyCode == Keys.F9) { btnCheckout.PerformClick(); } };
    }

    private readonly Button btnCheckout = new();
    private readonly Button btnClearCart = new();

    private void BuildLayout()
    {
        BackColor = Color.FromArgb(244, 245, 247);
        var left = new Panel { Dock = DockStyle.Fill, Padding = new Padding(10) };
        var right = new Panel { Dock = DockStyle.Right, Width = 340, Padding = new Padding(10) };

        var top = new TableLayoutPanel { Dock = DockStyle.Top, Height = 45, ColumnCount = 2 };
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
        top.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        top.Controls.Add(new Label { Text = "Mã vạch:", TextAlign = ContentAlignment.MiddleLeft, Dock = DockStyle.Fill }, 0, 0);
        top.Controls.Add(txtBarcode, 1, 0);
        txtBarcode.KeyDown += txtBarcode_KeyDown;

        dgvCart.Dock = DockStyle.Fill;
        dgvCart.ReadOnly = true;
        dgvCart.AllowUserToAddRows = false;
        dgvCart.AutoGenerateColumns = false;
        dgvCart.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        left.Controls.Add(dgvCart);
        left.Controls.Add(top);

        var phonePanel = new Panel { Dock = DockStyle.Top, Height = 90 };
        phonePanel.Controls.Add(new Label { Text = "Số điện thoại khách hàng", Dock = DockStyle.Top, Height = 25 });
        txtCustomerPhone.Dock = DockStyle.Top;
        txtCustomerPhone.TextChanged += txtCustomerPhone_TextChanged;
        phonePanel.Controls.Add(txtCustomerPhone);
        lblCustomerName.Dock = DockStyle.Top;
        lblCustomerName.Height = 30;
        lblCustomerName.Text = "Khách vãng lai";
        phonePanel.Controls.Add(lblCustomerName);

        lblTotalAmount.Dock = DockStyle.Top;
        lblTotalAmount.Height = 70;
        lblTotalAmount.Text = "0 đ";
        lblTotalAmount.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblTotalAmount.ForeColor = Color.DarkGreen;
        lblTotalAmount.TextAlign = ContentAlignment.MiddleCenter;

        var cashPanel = new Panel { Dock = DockStyle.Top, Height = 120 };
        lblChange.Dock = DockStyle.Top;
        lblChange.Height = 35;
        lblChange.Text = "0 đ";
        lblChange.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        txtCashReceived.Dock = DockStyle.Top;
        cashPanel.Controls.Add(lblChange);
        cashPanel.Controls.Add(txtCashReceived);
        cashPanel.Controls.Add(new Label { Dock = DockStyle.Top, Height = 25, Text = "Tiền khách đưa" });
        txtCashReceived.TextChanged += (_, _) => CalculateChange();

        btnCheckout.Text = "THANH TOÁN (F9)";
        btnCheckout.Dock = DockStyle.Bottom;
        btnCheckout.Height = 55;
        btnCheckout.BackColor = Color.FromArgb(30, 136, 56);
        btnCheckout.ForeColor = Color.White;
        btnCheckout.FlatStyle = FlatStyle.Flat;
        btnCheckout.Click += btnCheckout_Click;

        btnClearCart.Text = "HỦY GIỎ HÀNG";
        btnClearCart.Dock = DockStyle.Bottom;
        btnClearCart.Height = 45;
        btnClearCart.BackColor = Color.FromArgb(192, 57, 43);
        btnClearCart.ForeColor = Color.White;
        btnClearCart.FlatStyle = FlatStyle.Flat;
        btnClearCart.Click += (_, _) => { _cart.Clear(); UpdateCartDisplay(); };

        right.Controls.Add(btnCheckout);
        right.Controls.Add(btnClearCart);
        right.Controls.Add(cashPanel);
        right.Controls.Add(lblTotalAmount);
        right.Controls.Add(phonePanel);

        Controls.Add(left);
        Controls.Add(right);
    }

    private void SetupCartGrid()
    {
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductId", HeaderText = "Mã SP", Width = 80 });
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "ProductName", HeaderText = "Tên Sản Phẩm", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill });
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "UnitPrice", HeaderText = "Đơn Giá", Width = 110 });
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "Quantity", HeaderText = "SL", Width = 70 });
        dgvCart.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = "TotalPrice", HeaderText = "Thành Tiền", Width = 120 });
    }

    private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter || string.IsNullOrWhiteSpace(txtBarcode.Text)) return;
        e.SuppressKeyPress = true;
        var barcode = txtBarcode.Text.Trim();
        txtBarcode.Clear();
        await AddProductToCartAsync(barcode);
    }

    private async Task AddProductToCartAsync(string barcode)
    {
        try
        {
            var product = await ApiClientService.Client.GetFromJsonAsync<ProductDto>($"products/barcode/{Uri.EscapeDataString(barcode)}");
            if (product is null)
            {
                MessageBox.Show("Không tìm thấy sản phẩm có mã vạch này!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            var item = _cart.FirstOrDefault(cartItem => cartItem.ProductId == product.ProductId);
            if (item is null)
            {
                _cart.Add(new CartItemDto { ProductId = product.ProductId, ProductName = product.ProductName, UnitPrice = product.Price, Quantity = 1 });
            }
            else item.Quantity++;
            UpdateCartDisplay();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Lỗi kết nối máy chủ: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void txtCustomerPhone_TextChanged(object? sender, EventArgs e)
    {
        var phone = txtCustomerPhone.Text.Trim();
        if (phone.Length < 10) { lblCustomerName.Text = "Khách vãng lai"; return; }
        try
        {
            var customers = await ApiClientService.Client.GetFromJsonAsync<List<CustomerDto>>("customers");
            var customer = customers?.FirstOrDefault(item => item.PhoneNumber == phone);
            lblCustomerName.Text = customer is null ? "Không tìm thấy khách hàng" : $"{customer.CustomerName} - {customer.MembershipRank}";
        }
        catch { lblCustomerName.Text = "Không thể tra cứu khách hàng"; }
    }

    private void UpdateCartDisplay()
    {
        dgvCart.DataSource = null;
        dgvCart.DataSource = _cart;
        lblTotalAmount.Text = $"{_cart.Sum(item => item.TotalPrice):N0} đ";
        CalculateChange();
    }

    private void CalculateChange()
    {
        var total = _cart.Sum(item => item.TotalPrice);
        if (decimal.TryParse(txtCashReceived.Text, out var cash))
        {
            var change = cash - total;
            lblChange.Text = change >= 0 ? $"{change:N0} đ" : "Chưa đủ tiền!";
            lblChange.ForeColor = change >= 0 ? Color.Black : Color.Red;
        }
        else lblChange.Text = "0 đ";
    }

    private async void btnCheckout_Click(object? sender, EventArgs e)
    {
        if (_cart.Count == 0)
        {
            MessageBox.Show("Giỏ hàng đang trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        var request = new
        {
            CashierUsername = SessionManager.CurrentUsername,
            CustomerPhone = txtCustomerPhone.Text.Trim(),
            Items = _cart.Select(item => new { item.ProductId, item.Quantity }).ToList()
        };
        var response = await ApiClientService.Client.PostAsJsonAsync("orders/checkout", request);
        if (response.IsSuccessStatusCode)
        {
            MessageBox.Show("Thanh toán thành công và đã in hóa đơn!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
            _cart.Clear(); UpdateCartDisplay(); txtCashReceived.Clear(); txtCustomerPhone.Clear(); lblCustomerName.Text = "Khách vãng lai";
        }
        else
        {
            var detail = await response.Content.ReadAsStringAsync();
            MessageBox.Show($"Thanh toán thất bại: {detail}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

public sealed class CartItemDto
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal TotalPrice => UnitPrice * Quantity;
}

public sealed class ProductDto
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }
}
