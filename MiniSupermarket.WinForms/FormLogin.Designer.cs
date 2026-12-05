namespace MiniSupermarket.WinForms;

partial class FormLogin
{
    private System.ComponentModel.IContainer? components = null;
    private TextBox txtUser = null!;
    private TextBox txtPass = null!;
    private Button btnLogin = null!;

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
        components = new System.ComponentModel.Container();
        txtUser = new TextBox();
        txtPass = new TextBox();
        btnLogin = new Button();
        var title = new Label();
        var userLabel = new Label();
        var passwordLabel = new Label();
        var layout = new TableLayoutPanel();
        SuspendLayout();

        layout.ColumnCount = 2;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(title, 0, 0);
        layout.SetColumnSpan(title, 2);
        layout.Controls.Add(userLabel, 0, 1);
        layout.Controls.Add(txtUser, 1, 1);
        layout.Controls.Add(passwordLabel, 0, 2);
        layout.Controls.Add(txtPass, 1, 2);
        layout.Controls.Add(btnLogin, 1, 3);
        layout.Dock = DockStyle.Fill;
        layout.Padding = new Padding(24);
        layout.RowCount = 4;
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 40F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 60F));

        title.Dock = DockStyle.Fill;
        title.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        title.ForeColor = Color.DarkSlateBlue;
        title.Text = "ĐĂNG NHẬP HỆ THỐNG";
        title.TextAlign = ContentAlignment.MiddleCenter;
        userLabel.Dock = DockStyle.Fill;
        userLabel.Text = "Tài khoản:";
        userLabel.TextAlign = ContentAlignment.MiddleLeft;
        passwordLabel.Dock = DockStyle.Fill;
        passwordLabel.Text = "Mật khẩu:";
        passwordLabel.TextAlign = ContentAlignment.MiddleLeft;

        txtUser.Dock = DockStyle.Fill;
        txtUser.Name = "txtUser";
        txtUser.Margin = new Padding(3, 8, 3, 8);
        txtPass.Dock = DockStyle.Fill;
        txtPass.Name = "txtPass";
        txtPass.UseSystemPasswordChar = true;
        txtPass.Margin = new Padding(3, 8, 3, 8);
        btnLogin.Anchor = AnchorStyles.Right;
        btnLogin.Name = "btnLogin";
        btnLogin.Size = new Size(190, 38);
        btnLogin.Text = "Đăng nhập hệ thống";
        btnLogin.Click += btnLogin_Click;

        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(480, 300);
        Controls.Add(layout);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "FormLogin";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Đăng nhập";
        ResumeLayout(false);
    }
}
