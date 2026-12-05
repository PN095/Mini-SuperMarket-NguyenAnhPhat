using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

// Lưu thông tin phiên đăng nhập dùng chung cho các Form.
public static class SessionManager
{
    public static string JwtToken { get; set; } = string.Empty;
    public static string CurrentRole { get; set; } = string.Empty;
}

// Dịch vụ đăng nhập và gọi API có kèm JWT Bearer token.
public static class ApiClientService
{
    private static readonly HttpClient _client = new()
    {
        BaseAddress = new Uri("https://localhost:7259/api/")
    };

    public static async Task<bool> LoginAsync(string username, string password)
    {
        var loginObject = new { Username = username, Password = password };
        using var response = await _client.PostAsJsonAsync("auth/login", loginObject);
        if (!response.IsSuccessStatusCode)
        {
            return false;
        }

        var jsonString = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(jsonString);
        SessionManager.JwtToken = document.RootElement.GetProperty("token").GetString() ?? string.Empty;
        SessionManager.CurrentRole = document.RootElement.GetProperty("role").GetString() ?? string.Empty;
        return !string.IsNullOrWhiteSpace(SessionManager.JwtToken);
    }

    public static async Task<string> GetDataWithTokenAsync(string endpoint)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, endpoint);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
        using var response = await _client.SendAsync(request);

        if (response.IsSuccessStatusCode)
        {
            return await response.Content.ReadAsStringAsync();
        }

        if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
        {
            throw new HttpRequestException("Phiên làm việc hết hạn hoặc chưa đăng nhập!", null, response.StatusCode);
        }

        var details = await response.Content.ReadAsStringAsync();
        throw new HttpRequestException(
            $"Lỗi khi gọi dữ liệu từ Server ({(int)response.StatusCode}): {details}",
            null,
            response.StatusCode);
    }
}
