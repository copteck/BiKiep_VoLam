// =====================================================================
//  TẦNG 2 - TRÚC CƠ · Chiêu 1: "Nhất Dương Chỉ" - báo cáo danh sách
//  Học được: cấu trúc band, PageHeader lặp mỗi trang, sắp xếp, STT,
//  summary toàn báo cáo, style chẵn/lẻ.
// =====================================================================
using System.Drawing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using Report_CongPhap.Data;

namespace Report_CongPhap.Reports;

public class R01_DanhSachKhachHang : XtraReport
{
    public R01_DanhSachKhachHang()
    {
        ReportKit.KhoiTao(this, "Danh sách khách hàng");
        DataSource = ReportKit.Ods("odsKhachHang", nameof(DuLieuMau.LayKhachHang));
        float w = ReportKit.RongTrang(this);

        var cots = new[]
        {
            new Cot("STT", "sumRecordNumber()", 0.5f, TextAlignment.MiddleCenter, TongHop: SummaryRunning.Report),
            new Cot("Mã KH", "[MaKH]", 0.8f, TextAlignment.MiddleCenter),
            new Cot("Họ và tên", "[HoTen]", 2f),
            new Cot("Ngày sinh", "[NgaySinh]", 1f, TextAlignment.MiddleCenter, "{0:dd/MM/yyyy}"),
            new Cot("Giới tính", "[GioiTinh]", 0.7f, TextAlignment.MiddleCenter),
            new Cot("Điện thoại", "[DienThoai]", 1.1f, TextAlignment.MiddleCenter),
            new Cot("Chi nhánh", "[TenChiNhanh]", 1.4f),
        };

        // ReportHeader: in 1 lần ở đầu báo cáo
        var reportHeader = new ReportHeaderBand { HeightF = 85 };
        reportHeader.Controls.AddRange(ReportKit.KhoiTieuDe(w, "DANH SÁCH KHÁCH HÀNG",
            "'Toàn hệ thống - số liệu đến ngày ' + FormatString('{0:dd/MM/yyyy}', Today())"));

        // PageHeader: tiêu đề cột lặp lại ở mọi trang
        var pageHeader = new PageHeaderBand { HeightF = 28 };
        pageHeader.Controls.Add(ReportKit.BangTieuDe(w, cots));

        // Detail: mỗi bản ghi 1 dòng, sắp theo chi nhánh rồi họ tên
        var detail = new DetailBand { HeightF = 24 };
        detail.SortFields.Add(new GroupField(nameof(KhachHang.TenChiNhanh), XRColumnSortOrder.Ascending));
        detail.SortFields.Add(new GroupField(nameof(KhachHang.HoTen), XRColumnSortOrder.Ascending));
        detail.Controls.Add(ReportKit.BangDuLieu(w, cots));

        // ReportFooter: tổng kết
        var footer = new ReportFooterBand { HeightF = 40 };
        var tong = ReportKit.Nhan(new RectangleF(0, 10, w, 24),
            "'Tổng cộng: ' + ToStr(sumCount([MaKH])) + ' khách hàng (' + ToStr(sumCount(Iif([GioiTinh] = 'Nữ', 1, null))) + ' nữ)'",
            "NhomTieuDe");
        tong.Summary = new XRSummary { Running = SummaryRunning.Report };
        footer.Controls.Add(tong);

        Bands.AddRange(new Band[] { reportHeader, pageHeader, detail, footer });
    }
}
