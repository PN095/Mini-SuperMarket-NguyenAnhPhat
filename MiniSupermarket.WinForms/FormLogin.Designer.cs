namespace MiniSupermarket.WinForms;

partial class FormLogin
{
    private System.ComponentModel.IContainer? components = null;
    private TextBox txtUser = null!;
    private TextBox txtPass = null!;
    private Button btnLogin = null!;
    private Button btnClear = null!;
    private Button btnTogglePassword = null!;
    private Button btnExit = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        txtUser = new TextBox();
        txtPass = new TextBox();
        btnLogin = new Button();
        btnClear = new Button();
        btnTogglePassword = new Button();
        btnExit = new Button();
        var title = new Label();
        var userLabel = new Label();
        var passwordLabel = new Label();
        var passwordPanel = new Panel();
        var buttons = new FlowLayoutPanel();
        SuspendLayout();

        title.AutoSize = true;
        title.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        title.Location = new Point(32, 24);
        title.Text = "Đăng nhập hệ thống";

        userLabel.AutoSize = true;
        userLabel.Location = new Point(34, 82);
        userLabel.Text = "Tài khoản";
        txtUser.Location = new Point(34, 105);
        txtUser.Size = new Size(370, 27);
        txtUser.Name = "txtUser";
        txtUser.PlaceholderText = "Nhập tên đăng nhập";

        passwordLabel.AutoSize = true;
        passwordLabel.Location = new Point(34, 151);
        passwordLabel.Text = "Mật khẩu";
        passwordPanel.BorderStyle = BorderStyle.FixedSingle;
        passwordPanel.Location = new Point(34, 174);
        passwordPanel.Size = new Size(370, 30);
        txtPass.BorderStyle = BorderStyle.None;
        txtPass.Location = new Point(5, 5);
        txtPass.Size = new Size(300, 20);
        txtPass.Name = "txtPass";
        txtPass.UseSystemPasswordChar = true;
        txtPass.PlaceholderText = "Nhập mật khẩu";
        btnTogglePassword.FlatStyle = FlatStyle.Flat;
        btnTogglePassword.FlatAppearance.BorderSize = 0;
        btnTogglePassword.Location = new Point(310, 0);
        btnTogglePassword.Size = new Size(55, 28);
        btnTogglePassword.Text = "Hiện";
        btnTogglePassword.Click += (_, _) =>
        {
            txtPass.UseSystemPasswordChar = !txtPass.UseSystemPasswordChar;
            btnTogglePassword.Text = txtPass.UseSystemPasswordChar ? "Hiện" : "Ẩn";
        };
        passwordPanel.Controls.Add(txtPass);
        passwordPanel.Controls.Add(btnTogglePassword);

        buttons.FlowDirection = FlowDirection.LeftToRight;
        buttons.Location = new Point(34, 232);
        buttons.Size = new Size(370, 42);
        buttons.WrapContents = false;
        btnLogin.Size = new Size(150, 36);
        btnLogin.Text = "Đăng nhập";
        btnLogin.Click += btnLogin_Click;
        btnClear.Size = new Size(95, 36);
        btnClear.Text = "Xóa";
        btnClear.Click += (_, _) => { txtUser.Clear(); txtPass.Clear(); txtUser.Focus(); };
        btnExit.Size = new Size(95, 36);
        btnExit.Text = "Thoát";
        btnExit.Click += (_, _) => Close();
        buttons.Controls.Add(btnLogin);
        buttons.Controls.Add(btnClear);
        buttons.Controls.Add(btnExit);

        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(440, 320);
        Controls.Add(title);
        Controls.Add(userLabel);
        Controls.Add(txtUser);
        Controls.Add(passwordLabel);
        Controls.Add(passwordPanel);
        Controls.Add(buttons);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập";
        ResumeLayout(false);
        PerformLayout();
    }
}
