namespace MiniSupermarket.WinForms;

public partial class FormLogin : Form
{
    public FormLogin()
    {
        InitializeComponent();
    }

    // Xác thực tài khoản với Web API và mở màn hình quản lý sau khi đăng nhập.
    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        var username = txtUser.Text.Trim();
        var password = txtPass.Text.Trim();

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        btnLogin.Enabled = false;
        try
        {
            if (!await ApiClientService.LoginAsync(username, password))
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using var mainForm = new FormMainShell();
            Hide();
            mainForm.ShowDialog();
            if (string.IsNullOrWhiteSpace(SessionManager.JwtToken))
            {
                txtPass.Clear();
                Show();
            }
            else
            {
                Close();
            }
        }
        catch (HttpRequestException ex)
        {
            MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (TaskCanceledException ex)
        {
            MessageBox.Show("Yêu cầu đăng nhập hết thời gian chờ: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed)
            {
                btnLogin.Enabled = true;
            }
        }
    }
}
