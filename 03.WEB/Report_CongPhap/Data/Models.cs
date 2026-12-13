// =====================================================================
//  TẦNG 3 - KẾT ĐAN: mô hình dữ liệu (POCO) cho ObjectDataSource.
//  [Display(Name)] -> tên cột hiển thị trong Field List của Designer.
//  Mô phỏng nghiệp vụ bảo hiểm giống WEB_Database (bh_hopdongbaohiem_*).
// =====================================================================
using System.ComponentModel.DataAnnotations;

namespace Report_CongPhap.Data;

public class KhachHang
{
    [Display(Name = "Mã KH")] public string MaKH { get; set; } = "";
    [Display(Name = "Họ tên")] public string HoTen { get; set; } = "";
    [Display(Name = "Ngày sinh")] public DateTime? NgaySinh { get; set; }
    [Display(Name = "Giới tính")] public string GioiTinh { get; set; } = "";
    [Display(Name = "Điện thoại")] public string DienThoai { get; set; } = "";
    [Display(Name = "Địa chỉ")] public string DiaChi { get; set; } = "";
    [Display(Name = "Mã chi nhánh")] public string MaChiNhanh { get; set; } = "";
    [Display(Name = "Chi nhánh")] public string TenChiNhanh { get; set; } = "";
}

public class HopDong
{
    [Display(Name = "Số hợp đồng")] public string SoHopDong { get; set; } = "";
    [Display(Name = "Ngày ký")] public DateTime NgayKy { get; set; }
    [Display(Name = "Mã KH")] public string MaKH { get; set; } = "";
    [Display(Name = "Khách hàng")] public string TenKhachHang { get; set; } = "";
    [Display(Name = "Mã chi nhánh")] public string MaChiNhanh { get; set; } = "";
    [Display(Name = "Chi nhánh")] public string TenChiNhanh { get; set; } = "";
    [Display(Name = "Sản phẩm")] public string SanPham { get; set; } = "";
    [Display(Name = "Phí bảo hiểm")] public decimal PhiBaoHiem { get; set; }
    [Display(Name = "Trạng thái")] public string TrangThai { get; set; } = "";

    /// <summary>Collection lồng -> dùng cho DetailReportBand (Master-Detail).</summary>
    [Display(Name = "Kỳ thu phí")] public List<KyThuPhi> KyThuPhi { get; set; } = new();
}

public class KyThuPhi
{
    [Display(Name = "Kỳ")] public int Ky { get; set; }
    [Display(Name = "Ngày đến hạn")] public DateTime NgayDenHan { get; set; }
    [Display(Name = "Số tiền")] public decimal SoTien { get; set; }
    [Display(Name = "Đã thu")] public bool DaThu { get; set; }
    [Display(Name = "Ngày thu")] public DateTime? NgayThu { get; set; }
}

public class DoanhThuThang
{
    [Display(Name = "Tháng")] public string Thang { get; set; } = "";
    [Display(Name = "Tháng số")] public int ThangSo { get; set; }
    [Display(Name = "Chi nhánh")] public string TenChiNhanh { get; set; } = "";
    [Display(Name = "Doanh thu")] public decimal DoanhThu { get; set; }
}

public class PhieuThu
{
    [Display(Name = "Số phiếu")] public string SoPhieu { get; set; } = "";
    [Display(Name = "Ngày thu")] public DateTime NgayThu { get; set; }
    [Display(Name = "Người nộp")] public string NguoiNop { get; set; } = "";
    [Display(Name = "Địa chỉ")] public string DiaChi { get; set; } = "";
    [Display(Name = "Lý do")] public string LyDo { get; set; } = "";
    [Display(Name = "Số tiền")] public decimal SoTien { get; set; }
    [Display(Name = "Người lập")] public string NguoiLap { get; set; } = "";
}
