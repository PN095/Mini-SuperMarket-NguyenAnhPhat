using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormProductManagement : Form
{
    private readonly DataGridView dgvProducts = new();
    private readonly TextBox txtId = new();
    private readonly TextBox txtSearchBarcode = new();
    private readonly TextBox txtBarcode = new();
    private readonly TextBox txtProductName = new();
    private readonly NumericUpDown nudPrice = new();
    private readonly NumericUpDown nudStock = new();
    private readonly ComboBox cboCategory = new();
    private readonly ComboBox cboFilterCategory = new();

    public FormProductManagement()
    {
        BuildLayout();
        Load += FormProductManagement_Load;
    }

    private void BuildLayout()
    {
        var search = new Panel { Dock = DockStyle.Top, Height = 55, Padding = new Padding(8) };
        txtSearchBarcode.Width = 180;
        cboFilterCategory.Width = 180;
        var btnSearch = new Button { Text = "Tìm kiếm", Width = 100, Location = new Point(390, 10) };
        btnSearch.Click += btnSearch_Click;
        search.Controls.Add(new Label { Text = "Mã vạch", Location = new Point(8, 12), AutoSize = true });
        txtSearchBarcode.Location = new Point(70, 8); search.Controls.Add(txtSearchBarcode);
        search.Controls.Add(new Label { Text = "Nhóm hàng", Location = new Point(260, 12), AutoSize = true });
        cboFilterCategory.Location = new Point(325, 8); search.Controls.Add(cboFilterCategory); search.Controls.Add(btnSearch);

        var detail = new Panel { Dock = DockStyle.Right, Width = 320, Padding = new Padding(12) };
        var grid = new Panel { Dock = DockStyle.Fill, Padding = new Padding(8) };
        dgvProducts.Dock = DockStyle.Fill;
        dgvProducts.ReadOnly = true;
        dgvProducts.AllowUserToAddRows = false;
        dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvProducts.CellClick += dgvProducts_CellClick;
        grid.Controls.Add(dgvProducts);

        var table = new TableLayoutPanel { Dock = DockStyle.Top, Height = 260, ColumnCount = 2, RowCount = 7 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100)); table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        void AddRow(int row, string label, Control control) { table.Controls.Add(new Label { Text = label, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, row); table.Controls.Add(control, 1, row); }
        AddRow(0, "ID", txtId); AddRow(1, "Mã vạch", txtBarcode); AddRow(2, "Tên sản phẩm", txtProductName);
        nudPrice.Maximum = 100000000; nudPrice.DecimalPlaces = 0; AddRow(3, "Đơn giá", nudPrice);
        nudStock.Maximum = 100000000; AddRow(4, "Tồn kho", nudStock); AddRow(5, "Nhóm hàng", cboCategory);
        txtId.ReadOnly = true;

        var actions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50 };
        var btnLoad = new Button { Text = "Tải lại", Width = 75 }; btnLoad.Click += async (_, _) => await LoadProductsAsync();
        var btnAdd = new Button { Text = "Thêm", Width = 75 }; btnAdd.Click += btnAdd_Click;
        var btnUpdate = new Button { Text = "Sửa", Width = 75 }; btnUpdate.Click += btnUpdate_Click;
        var btnDelete = new Button { Text = "Xóa", Width = 75 }; btnDelete.Click += btnDelete_Click;
        actions.Controls.AddRange([btnLoad, btnAdd, btnUpdate, btnDelete]);
        detail.Controls.Add(actions); detail.Controls.Add(table);

        Controls.Add(grid); Controls.Add(detail); Controls.Add(search);
    }

    private async void FormProductManagement_Load(object? sender, EventArgs e)
    {
        await LoadCategoriesAsync();
        await LoadProductsAsync();
    }

    private async Task LoadCategoriesAsync()
    {
        try
        {
            var categories = await ApiClientService.Client.GetFromJsonAsync<List<CategoryDto>>("categories") ?? [];
            cboCategory.DataSource = categories.ToList(); cboCategory.DisplayMember = "CategoryName"; cboCategory.ValueMember = "CategoryId";
            var filter = new List<CategoryDto> { new() { CategoryId = 0, CategoryName = "Tất cả" } }; filter.AddRange(categories);
            cboFilterCategory.DataSource = filter; cboFilterCategory.DisplayMember = "CategoryName"; cboFilterCategory.ValueMember = "CategoryId";
        }
        catch (Exception ex) { MessageBox.Show($"Lỗi nạp danh mục: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private async Task LoadProductsAsync()
    {
        try { dgvProducts.DataSource = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>("products"); }
        catch (Exception ex) { MessageBox.Show($"Lỗi nạp sản phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private async void btnSearch_Click(object? sender, EventArgs e)
    {
        var barcode = Uri.EscapeDataString(txtSearchBarcode.Text.Trim());
        var categoryId = cboFilterCategory.SelectedValue is int id ? id : 0;
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(barcode)) query.Add($"barcode={barcode}");
        if (categoryId > 0) query.Add($"categoryId={categoryId}");
        var endpoint = "products" + (query.Count > 0 ? "?" + string.Join("&", query) : "");
        try { dgvProducts.DataSource = await ApiClientService.Client.GetFromJsonAsync<List<ProductDto>>(endpoint); }
        catch (Exception ex) { MessageBox.Show($"Lỗi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private void dgvProducts_CellClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0) return;
        var row = dgvProducts.Rows[e.RowIndex];
        txtId.Text = row.Cells["ProductId"]?.Value?.ToString() ?? "";
        txtBarcode.Text = row.Cells["Barcode"]?.Value?.ToString() ?? "";
        txtProductName.Text = row.Cells["ProductName"]?.Value?.ToString() ?? "";
        nudPrice.Value = decimal.TryParse(row.Cells["Price"]?.Value?.ToString(), out var price) ? price : 0;
        nudStock.Value = int.TryParse(row.Cells["StockQuantity"]?.Value?.ToString(), out var stock) ? stock : 0;
        if (row.Cells["CategoryId"]?.Value is int categoryId) cboCategory.SelectedValue = categoryId;
    }

    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text) || cboCategory.SelectedValue is not int)
        { MessageBox.Show("Vui lòng nhập đầy đủ thông tin sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        var request = new { Barcode = txtBarcode.Text.Trim(), ProductName = txtProductName.Text.Trim(), Price = nudPrice.Value, StockQuantity = (int)nudStock.Value, CategoryId = (int)cboCategory.SelectedValue };
        var response = await ApiClientService.Client.PostAsJsonAsync("products", request);
        if (response.IsSuccessStatusCode) { MessageBox.Show("Thêm mới sản phẩm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); await LoadProductsAsync(); ClearInputs(); }
        else MessageBox.Show(await response.Content.ReadAsStringAsync(), "Thêm thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private async void btnUpdate_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtId.Text, out var id) || cboCategory.SelectedValue is not int categoryId) return;
        var request = new { Barcode = txtBarcode.Text.Trim(), ProductName = txtProductName.Text.Trim(), Price = nudPrice.Value, StockQuantity = (int)nudStock.Value, CategoryId = categoryId };
        var response = await ApiClientService.Client.PutAsJsonAsync($"products/{id}", request);
        if (response.IsSuccessStatusCode) { MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); await LoadProductsAsync(); }
        else MessageBox.Show(await response.Content.ReadAsStringAsync(), "Cập nhật thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (!int.TryParse(txtId.Text, out var id)) return;
        if (MessageBox.Show($"Xác nhận xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        var response = await ApiClientService.Client.DeleteAsync($"products/{id}");
        if (response.IsSuccessStatusCode) { MessageBox.Show("Đã xóa sản phẩm!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); await LoadProductsAsync(); ClearInputs(); }
        else MessageBox.Show(await response.Content.ReadAsStringAsync(), "Xóa thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void ClearInputs()
    {
        txtId.Clear(); txtBarcode.Clear(); txtProductName.Clear(); nudPrice.Value = 0; nudStock.Value = 0;
    }
}
