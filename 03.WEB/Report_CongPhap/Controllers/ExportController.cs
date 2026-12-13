// =====================================================================
//  TẦNG 8 - ĐẠI THỪA: xuất báo cáo KHÔNG cần viewer (API thuần)
//  GET /api/baocao/R02_HopDongTheoChiNhanh/pdf?pChiNhanh=HN&pTuNgay=2026-01-01
//  Dùng cho: nút "Tải về" trong SPA, gửi email định kỳ, tích hợp hệ thống khác.
// =====================================================================
using Microsoft.AspNetCore.Mvc;
using Report_CongPhap.Services;

namespace Report_CongPhap.Controllers;

[ApiController]
[Route("api/baocao")]
public class ExportController : ControllerBase
{
    private readonly ReportExportService _export;

    public ExportController(ReportExportService export) => _export = export;

    [HttpGet("{ten}/{dinhDang}")]
    public async Task<IActionResult> Export(string ten, string dinhDang, CancellationToken ct)
    {
        var thamSo = Request.Query.ToDictionary(q => q.Key, q => q.Value.ToString());
        try
        {
            var file = await _export.ExportAsync(ten, dinhDang, thamSo, ct);
            return File(file.Bytes, file.ContentType, file.FileName);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
