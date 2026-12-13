// =====================================================================
//  TẦNG 7 - HỢP THỂ: Kho báu lưu báo cáo (ReportStorageWebExtension)
//
//  Viewer gọi GetData(url) để lấy layout; Designer gọi thêm SetData/SetNewData
//  để lưu. Thứ tự tìm: file .repx đã lưu (người dùng sửa trong Designer)
//  -> báo cáo viết bằng code trong ReportCatalog.
//
//  Tuyệt kỹ: url dạng "R02_HopDongTheoChiNhanh?pChiNhanh=HN&pTuNgay=2026-01-01"
//  sẽ được gán sẵn giá trị tham số -> deep-link báo cáo từ bất kỳ đâu.
//
//  Thực chiến nên lưu vào bảng SQL (cột varbinary) thay vì thư mục.
// =====================================================================
using System.Globalization;
using System.Text.RegularExpressions;
using DevExpress.XtraReports.UI;
using DevExpress.XtraReports.Web.ClientControls;
using DevExpress.XtraReports.Web.Extensions;
using Report_CongPhap.Reports;

namespace Report_CongPhap.Services;

public partial class FileReportStorage : ReportStorageWebExtension
{
    private const string DuoiFile = ".repx";
    private readonly string _thuMuc;

    public FileReportStorage(IWebHostEnvironment env, IConfiguration config)
    {
        _thuMuc = Path.Combine(env.ContentRootPath, config["CongPhap:ThuMucLuuBaoCao"] ?? "ReportsStore");
        Directory.CreateDirectory(_thuMuc);
    }

    // Độ kiếp: chặn path traversal ("../../appsettings.json") - chỉ cho chữ, số, _ và -
    [GeneratedRegex("^[A-Za-z0-9_\\-]{1,100}$")]
    private static partial Regex TenHopLe();

    private string DuongDan(string ten) => Path.Combine(_thuMuc, ten + DuoiFile);

    public override bool CanSetData(string url) => TenHopLe().IsMatch(TachUrl(url).Ten);

    public override bool IsValidUrl(string url) => TenHopLe().IsMatch(TachUrl(url).Ten);

    public override byte[] GetData(string url)
    {
        var (ten, thamSo) = TachUrl(url);
        if (!TenHopLe().IsMatch(ten))
            throw new FaultException($"Tên báo cáo không hợp lệ: '{ten}'");

        using var report = TaiBaoCao(ten)
            ?? throw new FaultException($"Không tìm thấy báo cáo '{ten}'");

        GanThamSo(report, thamSo);

        using var ms = new MemoryStream();
        report.SaveLayoutToXml(ms);
        return ms.ToArray();
    }

    public override Dictionary<string, string> GetUrls()
    {
        var kq = ReportCatalog.All.ToDictionary(r => r.Ten, r => r.TenHienThi);
        foreach (var f in Directory.EnumerateFiles(_thuMuc, "*" + DuoiFile))
        {
            var ten = Path.GetFileNameWithoutExtension(f);
            kq[ten] = kq.TryGetValue(ten, out var cu) ? cu + " (đã chỉnh sửa)" : ten;
        }
        return kq;
    }

    public override void SetData(XtraReport report, string url)
    {
        var ten = TachUrl(url).Ten;
        if (!TenHopLe().IsMatch(ten))
            throw new FaultException("Tên báo cáo chỉ gồm chữ không dấu, số, '_' hoặc '-'.");
        report.SaveLayoutToXml(DuongDan(ten));
    }

    public override string SetNewData(XtraReport report, string defaultUrl)
    {
        SetData(report, defaultUrl);
        return TachUrl(defaultUrl).Ten;
    }

    // ------------------------------------------------------------------

    /// <summary>Dùng chung cho Viewer, Designer và ReportExportService.</summary>
    public XtraReport? TaiBaoCao(string ten)
    {
        var path = DuongDan(ten);
        if (File.Exists(path))
        {
            var r = new XtraReport();
            using var fs = File.OpenRead(path);
            r.LoadLayoutFromXml(fs);
            return r;
        }
        return ReportCatalog.TaoMoi(ten);
    }

    public static void GanThamSo(XtraReport report, IReadOnlyDictionary<string, string> thamSo)
    {
        foreach (var (key, giaTri) in thamSo)
        {
            var p = report.Parameters[key];
            if (p is null) continue;
            // Bỏ biểu thức mặc định (vd: Today()) để giá trị truyền vào không bị ghi đè
            p.ExpressionBindings.Clear();
            p.Value = ChuyenKieu(giaTri, p.Type);
        }
    }

    private static object? ChuyenKieu(string s, Type t)
    {
        var ci = CultureInfo.InvariantCulture;
        if (t == typeof(string)) return s;
        if (t == typeof(DateTime))
            return DateTime.TryParseExact(s, new[] { "yyyy-MM-dd", "dd/MM/yyyy" }, ci, DateTimeStyles.None, out var d)
                ? d : DateTime.Parse(s, ci);
        if (t == typeof(bool)) return s is "1" or "true" or "True" or "on";
        return Convert.ChangeType(s, t, ci);
    }

    public static (string Ten, Dictionary<string, string> ThamSo) TachUrl(string url)
    {
        var i = url.IndexOf('?');
        if (i < 0) return (url, new());
        var query = Microsoft.AspNetCore.WebUtilities.QueryHelpers.ParseQuery(url[(i + 1)..]);
        return (url[..i], query.ToDictionary(q => q.Key, q => q.Value.ToString()));
    }
}
