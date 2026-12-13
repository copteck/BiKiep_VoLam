// =====================================================================
//  TẦNG 8 - ĐẠI THỪA: xuất file phía server.
//  CreateDocument + ExportToXxx chạy trong Task.Run để không chặn thread
//  request; giới hạn đồng thời bằng SemaphoreSlim để báo cáo nặng không
//  làm nghẽn cả server (mỗi báo cáo lớn có thể ngốn hàng trăm MB RAM).
// =====================================================================
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using Report_CongPhap.Reports;

namespace Report_CongPhap.Services;

public record FileXuat(byte[] Bytes, string ContentType, string FileName);

public class ReportExportService
{
    private static readonly SemaphoreSlim _gioiHan = new(Environment.ProcessorCount);
    private readonly IServiceScopeFactory _scopeFactory;

    public ReportExportService(IServiceScopeFactory scopeFactory) => _scopeFactory = scopeFactory;

    public async Task<FileXuat> ExportAsync(string ten, string dinhDang, IReadOnlyDictionary<string, string> thamSo, CancellationToken ct)
    {
        using var scope = _scopeFactory.CreateScope();
        var storage = (FileReportStorage)scope.ServiceProvider
            .GetRequiredService<DevExpress.XtraReports.Web.Extensions.ReportStorageWebExtension>();

        if (!storage.IsValidUrl(ten)) throw new ArgumentException("Tên báo cáo không hợp lệ");

        await _gioiHan.WaitAsync(ct);
        try
        {
            return await Task.Run(() =>
            {
                using var report = storage.TaiBaoCao(ten)
                    ?? throw new KeyNotFoundException($"Không có báo cáo '{ten}'");
                FileReportStorage.GanThamSo(report, thamSo);
                report.RequestParameters = false;
                report.CreateDocument();
                ct.ThrowIfCancellationRequested();

                using var ms = new MemoryStream();
                var tenFile = $"{ten}_{DateTime.Now:yyyyMMdd_HHmm}";
                switch (dinhDang.ToLowerInvariant())
                {
                    case "pdf":
                        report.ExportToPdf(ms, new PdfExportOptions
                        {
                            DocumentOptions = { Author = "Bí Kíp Võ Lâm", Title = report.DisplayName }
                        });
                        return new FileXuat(ms.ToArray(), "application/pdf", tenFile + ".pdf");
                    case "xlsx":
                        // SingleFile: gộp tất cả trang thành 1 sheet liền mạch - đúng ý dân kế toán
                        report.ExportToXlsx(ms, new XlsxExportOptions
                        {
                            ExportMode = XlsxExportMode.SingleFile,
                            TextExportMode = TextExportMode.Value,
                            SheetName = "BaoCao"
                        });
                        return new FileXuat(ms.ToArray(),
                            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", tenFile + ".xlsx");
                    case "docx":
                        report.ExportToDocx(ms);
                        return new FileXuat(ms.ToArray(),
                            "application/vnd.openxmlformats-officedocument.wordprocessingml.document", tenFile + ".docx");
                    case "csv":
                        report.ExportToCsv(ms, new CsvExportOptions { Encoding = System.Text.Encoding.UTF8 });
                        return new FileXuat(ms.ToArray(), "text/csv", tenFile + ".csv");
                    default:
                        throw new ArgumentException("Định dạng hỗ trợ: pdf, xlsx, docx, csv");
                }
            }, ct);
        }
        finally
        {
            _gioiHan.Release();
        }
    }
}
