using Microsoft.AspNetCore.Mvc;
using Report_CongPhap.Data;
using Report_CongPhap.Reports;

namespace Report_CongPhap.Controllers;

public class HomeController : Controller
{
    private readonly IConfiguration _config;

    public HomeController(IConfiguration config) => _config = config;

    /// <summary>Mục lục các chiêu thức (danh sách báo cáo).</summary>
    public IActionResult Index() => View(ReportCatalog.All);

    /// <summary>
    /// Xem báo cáo. id có thể kèm tham số: /Home/Viewer?id=R02_HopDongTheoChiNhanh&amp;pChiNhanh=HN
    /// Mọi query string (trừ id) được ghép thành URL báo cáo -> FileReportStorage tự gán tham số.
    /// </summary>
    public IActionResult Viewer(string id = ReportCatalog.MacDinh)
    {
        var extra = Request.Query
            .Where(q => q.Key != "id")
            .Select(q => $"{Uri.EscapeDataString(q.Key)}={Uri.EscapeDataString(q.Value.ToString())}");
        var url = id + (extra.Any() ? "?" + string.Join("&", extra) : "");
        ViewData["TenBaoCao"] = id;
        return View(model: url);
    }

    /// <summary>Thiết kế báo cáo ngay trên trình duyệt.</summary>
    public IActionResult Designer(string id = ReportCatalog.MacDinh)
    {
        if (!_config.GetValue("CongPhap:ChoPhepDesigner", false))
            return Forbid();

        var model = new DesignerModel
        {
            ReportUrl = id,
            // Các nguồn dữ liệu có sẵn để người dùng kéo thả khi tạo báo cáo mới
            DataSources = new Dictionary<string, object>
            {
                ["Khách hàng"] = ReportKit.Ods("odsKhachHang", nameof(DuLieuMau.LayKhachHang)),
                ["Hợp đồng (tất cả)"] = ReportKit.Ods("odsHopDong", nameof(DuLieuMau.LayTatCaHopDong)),
                ["Doanh thu tháng"] = ReportKit.Ods("odsDoanhThu", nameof(DuLieuMau.LayDoanhThuThang)),
            }
        };
        return View(model);
    }

    public IActionResult Error() => Problem("Có lỗi xảy ra - xem log máy chủ.");
}

public class DesignerModel
{
    public string ReportUrl { get; set; } = "";
    public Dictionary<string, object> DataSources { get; set; } = new();
}
