using System.Drawing;
using System.Windows.Forms;

namespace MiniSupermarket.WinForms;

public sealed class FormMainShell : Form
{
    private readonly Panel panelSidebar = new();
    private readonly Panel panelTopHeader = new();
    private readonly Panel panelMainContent = new();
    private readonly Label lblTitle = new();
    private readonly Label lblUserInfo = new();
    private readonly Button btnPOS = new();
    private readonly Button btnCategory = new();
    private readonly Button btnProduct = new();
    private readonly Button btnCustomer = new();
    private readonly Button btnReports = new();
    private readonly Button btnUserManage = new();
    private readonly Button btnLogout = new();
    private Form? _activeForm;

    public FormMainShell()
    {
        Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";
        Size = new Size(1280, 720);
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(900, 600);
        BuildLayout();
        Load += FormMainShell_Load;
    }

    private void BuildLayout()
    {
        panelSidebar.Dock = DockStyle.Left;
        panelSidebar.Width = 230;
        panelSidebar.BackColor = Color.FromArgb(24, 30, 48);

        var logo = new Label
        {
            Dock = DockStyle.Top,
            Height = 70,
            Text = "MiniMart POS",
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold)
        };

        ConfigureMenuButton(btnPOS, "Bán hàng (POS)");
        ConfigureMenuButton(btnCategory, "Quản lý Danh mục");
        ConfigureMenuButton(btnProduct, "Quản lý Sản phẩm");
        ConfigureMenuButton(btnCustomer, "Quản lý Khách hàng");
        ConfigureMenuButton(btnReports, "Báo cáo Doanh thu");
        ConfigureMenuButton(btnUserManage, "Quản trị Tài khoản");

        var menu = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 0) };
        menu.Controls.Add(btnUserManage);
        menu.Controls.Add(btnReports);
        menu.Controls.Add(btnCustomer);
        menu.Controls.Add(btnProduct);
        menu.Controls.Add(btnCategory);
        menu.Controls.Add(btnPOS);

        var footer = new Panel { Dock = DockStyle.Bottom, Height = 60 };
        btnLogout.Text = "Đăng xuất";
        btnLogout.Dock = DockStyle.Fill;
        btnLogout.FlatStyle = FlatStyle.Flat;
        btnLogout.FlatAppearance.BorderSize = 0;
        btnLogout.ForeColor = Color.White;
        btnLogout.BackColor = Color.FromArgb(24, 30, 48);
        btnLogout.Height = 45;
        btnLogout.TextAlign = ContentAlignment.MiddleLeft;
        btnLogout.Padding = new Padding(18, 0, 0, 0);
        btnLogout.Click += btnLogout_Click;
        footer.Controls.Add(btnLogout);

        panelSidebar.Controls.Add(menu);
        panelSidebar.Controls.Add(footer);
        panelSidebar.Controls.Add(logo);

        panelTopHeader.Dock = DockStyle.Top;
        panelTopHeader.Height = 60;
        panelTopHeader.BackColor = Color.White;
        lblTitle.Dock = DockStyle.Fill;
        lblTitle.Padding = new Padding(20, 0, 0, 0);
        lblTitle.TextAlign = ContentAlignment.MiddleLeft;
        lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
        lblTitle.Text = "BÀN LÀM VIỆC HỆ THỐNG";
        lblUserInfo.Dock = DockStyle.Right;
        lblUserInfo.Width = 360;
        lblUserInfo.TextAlign = ContentAlignment.MiddleRight;
        lblUserInfo.Padding = new Padding(0, 0, 20, 0);
        lblUserInfo.Font = new Font("Segoe UI", 10F);
        panelTopHeader.Controls.Add(lblTitle);
        panelTopHeader.Controls.Add(lblUserInfo);

        panelMainContent.Dock = DockStyle.Fill;
        panelMainContent.BackColor = Color.FromArgb(244, 245, 247);

        Controls.Add(panelMainContent);
        Controls.Add(panelTopHeader);
        Controls.Add(panelSidebar);

        btnCategory.Click += (_, _) => OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory);
        btnPOS.Click += (_, _) => OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS);
        btnProduct.Click += (_, _) => OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct);
        btnCustomer.Click += (_, _) => OpenChildForm(new FormCustomerManagement(), "QUẢN LÝ KHÁCH HÀNG & TÍCH ĐIỂM", btnCustomer);
        btnReports.Click += btnReports_Click;
        btnUserManage.Click += (_, _) => OpenChildForm(new FormUserManagement(), "QUẢN TRỊ TÀI KHOẢN VÀ PHÂN QUYỀN HỆ THỐNG", btnUserManage);
    }

    private void ConfigureMenuButton(Button button, string text)
    {
        button.Dock = DockStyle.Top;
        button.Height = 45;
        button.Text = text;
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.ForeColor = Color.White;
        button.BackColor = Color.FromArgb(24, 30, 48);
        button.TextAlign = ContentAlignment.MiddleLeft;
        button.Padding = new Padding(18, 0, 0, 0);
    }

    private void FormMainShell_Load(object? sender, EventArgs e)
    {
        lblUserInfo.Text = $"Nhân viên: {SessionManager.CurrentUsername} | Vai trò: [{SessionManager.CurrentRole}]";
        ApplyRolePermissions(SessionManager.CurrentRole);
        OpenDefaultScreenByRole(SessionManager.CurrentRole);
    }

    private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
    {
        _activeForm?.Close();
        HighlightActiveButton(senderButton);
        _activeForm = childForm;
        childForm.TopLevel = false;
        childForm.FormBorderStyle = FormBorderStyle.None;
        childForm.Dock = DockStyle.Fill;
        panelMainContent.Controls.Clear();
        panelMainContent.Controls.Add(childForm);
        lblTitle.Text = screenTitle;
        childForm.BringToFront();
        childForm.Show();
    }

    private void HighlightActiveButton(Button activeButton)
    {
        foreach (Control control in panelSidebar.Controls)
        {
            ResetButtonTree(control, activeButton);
        }
    }

    private void ResetButtonTree(Control control, Button activeButton)
    {
        if (control is Button button && button != btnLogout)
        {
            button.BackColor = Color.FromArgb(24, 30, 48);
        }
        foreach (Control child in control.Controls)
        {
            ResetButtonTree(child, activeButton);
        }
        if (control == activeButton)
        {
            activeButton.BackColor = Color.FromArgb(41, 100, 180);
        }
    }

    private void ApplyRolePermissions(string role)
    {
        switch (role.ToUpperInvariant())
        {
            case "ADMIN":
                btnPOS.Visible = btnCategory.Visible = btnProduct.Visible = true;
                btnCustomer.Visible = btnReports.Visible = btnUserManage.Visible = true;
                break;
            case "CASHIER":
                btnPOS.Visible = btnCustomer.Visible = true;
                btnCategory.Visible = btnProduct.Visible = btnReports.Visible = btnUserManage.Visible = false;
                break;
            case "WAREHOUSE":
                btnCategory.Visible = btnProduct.Visible = true;
                btnPOS.Visible = btnCustomer.Visible = btnReports.Visible = btnUserManage.Visible = false;
                break;
            default:
                MessageBox.Show("Tài khoản chưa được cấp quyền hạn hợp lệ!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Close();
                break;
        }
    }

    private void OpenDefaultScreenByRole(string role)
    {
        switch (role.ToUpperInvariant())
        {
            case "ADMIN": OpenChildForm(new FormCategoryManagement(), "QUẢN LÝ DANH MỤC NHÓM HÀNG", btnCategory); break;
            case "WAREHOUSE": OpenChildForm(new FormProductManagement(), "QUẢN LÝ THÔNG TIN SẢN PHẨM & KHO HÀNG", btnProduct); break;
            case "CASHIER": OpenChildForm(new FormPOS(), "HỆ THỐNG QUẦY BÁN HÀNG & THU NGÂN (POS)", btnPOS); break;
        }
    }

    private void btnReports_Click(object? sender, EventArgs e)
    {
        if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        OpenChildForm(new FormQuickReport(), "BÁO CÁO DOANH THU & HIỆU SUẤT", btnReports);
    }

    private void btnLogout_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show("Bạn có chắc chắn muốn đăng xuất phiên làm việc?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }
        SessionManager.Clear();
        Close();
    }
}
