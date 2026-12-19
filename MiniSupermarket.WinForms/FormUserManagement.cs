using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormUserManagement : Form
{
    private readonly DataGridView dgvUsers = new();
    private readonly TextBox txtUsername = new();
    private readonly TextBox txtFullName = new();
    private readonly TextBox txtPassword = new();
    private readonly ComboBox cboRole = new();

    public FormUserManagement()
    {
        BuildLayout();
        Load += async (_, _) => await LoadUsersAsync();
    }

    private void BuildLayout()
    {
        dgvUsers.Dock = DockStyle.Fill;
        dgvUsers.ReadOnly = true;
        dgvUsers.AllowUserToAddRows = false;
        dgvUsers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

        var right = new Panel { Dock = DockStyle.Right, Width = 340, Padding = new Padding(12) };
        var table = new TableLayoutPanel { Dock = DockStyle.Top, Height = 220, ColumnCount = 2 };
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120)); table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        cboRole.Items.AddRange(["Admin", "Cashier", "Warehouse"]); cboRole.SelectedIndex = 1;
        txtPassword.UseSystemPasswordChar = true;
        string[] labels = ["Tên đăng nhập", "Họ tên", "Mật khẩu", "Vai trò"];
        Control[] controls = [txtUsername, txtFullName, txtPassword, cboRole];
        for (var i = 0; i < labels.Length; i++)
        {
            table.Controls.Add(new Label { Text = labels[i], Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft }, 0, i);
            table.Controls.Add(controls[i], 1, i);
        }

        var actions = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 100 };
        var btnAdd = new Button { Text = "Thêm tài khoản", Width = 140 }; btnAdd.Click += btnAddUser_Click;
        var btnReset = new Button { Text = "Đặt lại mật khẩu", Width = 140 }; btnReset.Click += btnResetPassword_Click;
        var btnToggle = new Button { Text = "Khóa/Mở khóa", Width = 140 }; btnToggle.Click += btnToggleLock_Click;
        actions.Controls.AddRange([btnAdd, btnReset, btnToggle]);
        right.Controls.Add(actions); right.Controls.Add(table);

        dgvUsers.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0)
            {
                txtUsername.Text = dgvUsers.Rows[e.RowIndex].Cells["Username"]?.Value?.ToString() ?? "";
                txtFullName.Text = dgvUsers.Rows[e.RowIndex].Cells["FullName"]?.Value?.ToString() ?? "";
                cboRole.Text = dgvUsers.Rows[e.RowIndex].Cells["Role"]?.Value?.ToString() ?? "Cashier";
            }
        };

        Controls.Add(dgvUsers); Controls.Add(right);
    }

    private async Task LoadUsersAsync()
    {
        try { dgvUsers.DataSource = await ApiClientService.Client.GetFromJsonAsync<List<UserDto>>("users"); }
        catch (Exception ex) { MessageBox.Show($"Lỗi lấy danh sách tài khoản: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
    }

    private async void btnAddUser_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
        { MessageBox.Show("Tên đăng nhập và mật khẩu không được trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        var request = new { Username = txtUsername.Text.Trim(), Password = txtPassword.Text, FullName = txtFullName.Text.Trim(), Role = cboRole.SelectedItem?.ToString() ?? "Cashier" };
        var response = await ApiClientService.Client.PostAsJsonAsync("users", request);
        if (response.IsSuccessStatusCode)
        { MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); await LoadUsersAsync(); ClearInputs(); }
        else MessageBox.Show(await response.Content.ReadAsStringAsync(), "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private async void btnResetPassword_Click(object? sender, EventArgs e)
    {
        if (dgvUsers.CurrentRow is null) return;
        var id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserId"]?.Value);
        if (string.IsNullOrWhiteSpace(txtPassword.Text)) { MessageBox.Show("Nhập mật khẩu mới!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        var response = await ApiClientService.Client.PutAsJsonAsync($"users/{id}/password", new { Password = txtPassword.Text });
        if (response.IsSuccessStatusCode) { MessageBox.Show("Đặt lại mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information); txtPassword.Clear(); }
        else MessageBox.Show(await response.Content.ReadAsStringAsync(), "Thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private async void btnToggleLock_Click(object? sender, EventArgs e)
    {
        if (dgvUsers.CurrentRow is null) return;
        var id = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserId"]?.Value);
        var isActive = Convert.ToBoolean(dgvUsers.CurrentRow.Cells["IsActive"]?.Value);
        var response = await ApiClientService.Client.PutAsJsonAsync($"users/{id}/active", new { IsActive = !isActive });
        if (response.IsSuccessStatusCode) { await LoadUsersAsync(); }
        else MessageBox.Show(await response.Content.ReadAsStringAsync(), "Không thể thay đổi trạng thái", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void ClearInputs() { txtUsername.Clear(); txtFullName.Clear(); txtPassword.Clear(); cboRole.SelectedIndex = 1; }
}

public sealed class UserDto
{
    public int UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}
