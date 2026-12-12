namespace MiniSupermarket.WinForms;

public sealed class FormMainMenu : Form
{
    public FormMainMenu()
    {
        Text = "Mini Supermarket - Menu chính";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(480, 300);

        var title = new Label
        {
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = Color.DarkSlateBlue,
            Text = "QUẢN LÝ SIÊU THỊ MINI",
            TextAlign = ContentAlignment.MiddleCenter
        };

        var role = new Label
        {
            Dock = DockStyle.Fill,
            Text = $"Đăng nhập với quyền: {SessionManager.CurrentRole}",
            TextAlign = ContentAlignment.MiddleCenter
        };

        var categoriesButton = new Button
        {
            Dock = DockStyle.Fill,
            Text = "Quản lý danh mục",
            Height = 48
        };
        categoriesButton.Click += (_, _) => OpenForm(new FormCategoryManagement());

        var customersButton = new Button
        {
            Dock = DockStyle.Fill,
            Text = "Quản lý khách hàng",
            Height = 48
        };
        customersButton.Click += (_, _) => OpenForm(new FormCustomerManagement());

        var layout = new TableLayoutPanel
        {
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Padding = new Padding(28),
            RowCount = 4
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 35F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 32.5F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 32.5F));
        layout.Controls.Add(title, 0, 0);
        layout.Controls.Add(role, 0, 1);
        layout.Controls.Add(categoriesButton, 0, 2);
        layout.Controls.Add(customersButton, 0, 3);

        Controls.Add(layout);
    }

    private void OpenForm(Form form)
    {
        using (form)
        {
            form.ShowDialog(this);
        }
    }
}
