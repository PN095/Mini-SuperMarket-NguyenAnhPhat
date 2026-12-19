using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

public sealed class FormQuickReport : Form
{
    private readonly DateTimePicker dtpReportDate = new();
    private readonly Label lblTotalOrders = new();
    private readonly Label lblTotalRevenue = new();
    private readonly Label lblBestSeller = new();

    public FormQuickReport()
    {
        BuildLayout();
        Load += async (_, _) => await RunReportAsync();
    }

    private void BuildLayout()
    {
        BackColor = Color.FromArgb(244, 245, 247);
        var top = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(10) };
        top.Controls.Add(new Label { Text = "Chọn ngày", Location = new Point(10, 14), Width = 80 });
        dtpReportDate.Location = new Point(95, 10); dtpReportDate.Width = 220; dtpReportDate.Format = DateTimePickerFormat.Short;
        top.Controls.Add(dtpReportDate);
        var button = new Button { Text = "Xem báo cáo", Location = new Point(330, 8), Width = 130, Height = 32, BackColor = Color.FromArgb(41, 100, 180), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        button.Click += async (_, _) => await RunReportAsync(); top.Controls.Add(button);

        var cards = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, Padding = new Padding(10) };
        cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F)); cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F)); cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
        cards.Controls.Add(CreateCard("Tổng số hóa đơn", lblTotalOrders, Color.FromArgb(41, 128, 185)), 0, 0);
        cards.Controls.Add(CreateCard("Tổng doanh thu", lblTotalRevenue, Color.FromArgb(39, 174, 96)), 1, 0);
        cards.Controls.Add(CreateCard("Mặt hàng bán chạy nhất", lblBestSeller, Color.FromArgb(230, 126, 34)), 2, 0);

        Controls.Add(cards); Controls.Add(top);
    }

    private static Panel CreateCard(string title, Label value, Color color)
    {
        var card = new Panel { Dock = DockStyle.Fill, Margin = new Padding(10), BackColor = color, Padding = new Padding(15) };
        value.Dock = DockStyle.Fill;
        value.Text = "0";
        value.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        value.ForeColor = Color.White;
        value.TextAlign = ContentAlignment.MiddleCenter;
        card.Controls.Add(value);
        card.Controls.Add(new Label { Dock = DockStyle.Top, Height = 55, Text = title, Font = new Font("Segoe UI", 11F, FontStyle.Bold), ForeColor = Color.White, TextAlign = ContentAlignment.MiddleCenter });
        return card;
    }

    private async Task RunReportAsync()
    {
        if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            return;
        }
        try
        {
            var date = dtpReportDate.Value.ToString("yyyy-MM-dd");
            var report = await ApiClientService.Client.GetFromJsonAsync<ReportSummary>($"orders/summary?date={date}");
            if (report is null) return;
            lblTotalOrders.Text = report.TotalOrders.ToString("N0");
            lblTotalRevenue.Text = $"{report.TotalRevenue:N0} đ";
            lblBestSeller.Text = string.IsNullOrWhiteSpace(report.BestSeller) ? "Chưa có dữ liệu" : report.BestSeller;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Không thể tải báo cáo: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}

public sealed class ReportSummary
{
    public int TotalOrders { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TodayRevenue { get; set; }
    public string? BestSeller { get; set; }
}
