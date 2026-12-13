using DevExpress.XtraReports.UI;

namespace Report_CongPhap.Reports;

public record BaoCaoInfo(string Ten, string TenHienThi, string Tang, string MoTa, Func<XtraReport> Tao);

/// <summary>Bảng mục lục chiêu thức: tên URL -> hàm tạo báo cáo.</summary>
public static class ReportCatalog
{
    public const string MacDinh = nameof(R01_DanhSachKhachHang);

    public static readonly IReadOnlyList<BaoCaoInfo> All = new BaoCaoInfo[]
    {
        new(nameof(R01_DanhSachKhachHang), "Danh sách khách hàng", "Tầng 2 · Trúc Cơ",
            "Bảng cơ bản, style, sắp xếp, đánh STT, đếm tổng, số trang.", () => new R01_DanhSachKhachHang()),
        new(nameof(R02_HopDongTheoChiNhanh), "Hợp đồng theo chi nhánh", "Tầng 4 · Nguyên Anh",
            "Tham số + lookup, lọc tại nguồn, nhóm, tổng nhóm/tổng cuối, master-detail, calculated field, tô màu có điều kiện.",
            () => new R02_HopDongTheoChiNhanh()),
        new(nameof(R03_PhieuThu), "Phiếu thu (mẫu 01-TT)", "Tầng 5 · Hóa Thần",
            "Chứng từ A5, hàm tự chế DocSoThanhChu, QR code, ngắt trang theo bản ghi.", () => new R03_PhieuThu()),
        new(nameof(R04_BieuDoDoanhThu), "Biểu đồ doanh thu", "Tầng 6 · Luyện Hư",
            "XRChart theo series động, bảng tổng hợp theo tháng.", () => new R04_BieuDoDoanhThu()),
    };

    public static XtraReport? TaoMoi(string ten)
        => All.FirstOrDefault(x => string.Equals(x.Ten, ten, StringComparison.OrdinalIgnoreCase))?.Tao();
}
