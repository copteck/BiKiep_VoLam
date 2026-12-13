// =====================================================================
//  Nguồn dữ liệu mẫu (sinh tất định, không cần SQL Server để chạy thử).
//  Thực chiến: thay thân hàm bằng truy vấn EF/Dapper - chữ ký giữ nguyên,
//  báo cáo không phải sửa gì. Đây là sức mạnh của ObjectDataSource.
//
//  [DataObject] + [DataObjectMethod] giúp Data Source Wizard nhận ra lớp/hàm.
//  Tham số của hàm (maChiNhanh, tuNgay, denNgay) được nối với tham số báo cáo
//  -> lọc tại nguồn (server-side), không kéo cả bảng lên rồi mới lọc.
// =====================================================================
using System.ComponentModel;

namespace Report_CongPhap.Data;

[DataObject]
[DisplayName("Dữ liệu mẫu Bí Kíp")]
public class DuLieuMau
{
    public const string TatCa = "*";

    private static readonly (string Ma, string Ten)[] ChiNhanh =
    {
        ("HN", "Hà Nội"), ("HCM", "TP. Hồ Chí Minh"), ("DN", "Đà Nẵng"), ("CT", "Cần Thơ")
    };

    private static readonly string[] Ho = { "Nguyễn", "Trần", "Lê", "Phạm", "Hoàng", "Võ", "Đặng", "Bùi" };
    private static readonly string[] Dem = { "Văn", "Thị", "Minh", "Ngọc", "Đức", "Thu", "Quốc", "Hải" };
    private static readonly string[] Ten = { "An", "Bình", "Châu", "Dũng", "Giang", "Hà", "Khoa", "Lan", "Mai", "Nam", "Phúc", "Quyên", "Sơn", "Trang", "Vy" };
    private static readonly string[] SanPham = { "An Phúc Trọn Đời", "Bảo Gia Hưng Thịnh", "Sức Khỏe Vàng", "Hưu Trí An Nhàn", "Học Vấn Tương Lai" };

    private static readonly Lazy<List<KhachHang>> _khachHang = new(SinhKhachHang);
    private static readonly Lazy<List<HopDong>> _hopDong = new(SinhHopDong);

    [DataObjectMethod(DataObjectMethodType.Select)]
    [DisplayName("Danh sách khách hàng")]
    public List<KhachHang> LayKhachHang() => _khachHang.Value;

    [DataObjectMethod(DataObjectMethodType.Select)]
    [DisplayName("Tất cả hợp đồng")]
    public List<HopDong> LayTatCaHopDong() => _hopDong.Value;

    [DataObjectMethod(DataObjectMethodType.Select)]
    [DisplayName("Hợp đồng theo chi nhánh & thời gian")]
    public List<HopDong> LayHopDong(string maChiNhanh, DateTime tuNgay, DateTime denNgay)
        => _hopDong.Value
            .Where(h => (string.IsNullOrEmpty(maChiNhanh) || maChiNhanh == TatCa || h.MaChiNhanh == maChiNhanh)
                        && h.NgayKy.Date >= tuNgay.Date && h.NgayKy.Date <= denNgay.Date)
            .OrderBy(h => h.TenChiNhanh).ThenBy(h => h.NgayKy)
            .ToList();

    [DataObjectMethod(DataObjectMethodType.Select)]
    [DisplayName("Doanh thu theo tháng")]
    public List<DoanhThuThang> LayDoanhThuThang()
        => _hopDong.Value
            .SelectMany(h => h.KyThuPhi.Where(k => k.DaThu && k.NgayThu.HasValue)
                .Select(k => new { h.TenChiNhanh, Ngay = k.NgayThu!.Value, k.SoTien }))
            .Where(x => x.Ngay.Year == NamMau)
            .GroupBy(x => new { x.TenChiNhanh, x.Ngay.Month })
            .Select(g => new DoanhThuThang
            {
                TenChiNhanh = g.Key.TenChiNhanh,
                ThangSo = g.Key.Month,
                Thang = $"T{g.Key.Month:00}",
                DoanhThu = g.Sum(x => x.SoTien)
            })
            .OrderBy(x => x.ThangSo).ThenBy(x => x.TenChiNhanh)
            .ToList();

    [DataObjectMethod(DataObjectMethodType.Select)]
    [DisplayName("Phiếu thu")]
    public List<PhieuThu> LayPhieuThu(string soPhieu)
    {
        var ds = _hopDong.Value
            .SelectMany(h => h.KyThuPhi.Where(k => k.DaThu).Select(k => (h, k)))
            .Take(20)
            .Select((x, i) => new PhieuThu
            {
                SoPhieu = $"PT{NamMau}-{i + 1:0000}",
                NgayThu = x.k.NgayThu ?? x.k.NgayDenHan,
                NguoiNop = x.h.TenKhachHang,
                DiaChi = _khachHang.Value.First(c => c.MaKH == x.h.MaKH).DiaChi,
                LyDo = $"Thu phí bảo hiểm kỳ {x.k.Ky} - HĐ {x.h.SoHopDong}",
                SoTien = x.k.SoTien,
                NguoiLap = "Kế toán Vô Lâm"
            })
            .ToList();

        return string.IsNullOrWhiteSpace(soPhieu) || soPhieu == TatCa
            ? ds
            : ds.Where(p => p.SoPhieu == soPhieu).ToList();
    }

    // ------------------------------------------------------------------
    public const int NamMau = 2026;

    private static List<KhachHang> SinhKhachHang()
    {
        var rnd = new Random(2026);
        return Enumerable.Range(1, 60).Select(i =>
        {
            var cn = ChiNhanh[rnd.Next(ChiNhanh.Length)];
            var nu = rnd.Next(2) == 0;
            return new KhachHang
            {
                MaKH = $"KH{i:000}",
                HoTen = $"{Ho[rnd.Next(Ho.Length)]} {(nu ? "Thị" : Dem[rnd.Next(Dem.Length)])} {Ten[rnd.Next(Ten.Length)]}",
                NgaySinh = new DateTime(1960 + rnd.Next(40), rnd.Next(1, 13), rnd.Next(1, 28)),
                GioiTinh = nu ? "Nữ" : "Nam",
                DienThoai = $"09{rnd.Next(10000000, 99999999)}",
                DiaChi = $"Số {rnd.Next(1, 300)}, đường {Ten[rnd.Next(Ten.Length)]}, {cn.Ten}",
                MaChiNhanh = cn.Ma,
                TenChiNhanh = cn.Ten
            };
        }).ToList();
    }

    private static List<HopDong> SinhHopDong()
    {
        var rnd = new Random(1989);
        var homNay = new DateTime(NamMau, 12, 31);
        var ds = new List<HopDong>();
        int stt = 1;
        foreach (var kh in _khachHang.Value)
        {
            int soHd = rnd.Next(1, 4);
            for (int j = 0; j < soHd; j++)
            {
                var ngayKy = new DateTime(NamMau, 1, 1).AddDays(rnd.Next(0, 300));
                var phiNam = rnd.Next(6, 60) * 1_000_000m;
                var hd = new HopDong
                {
                    SoHopDong = $"HD{NamMau}{stt++:00000}",
                    NgayKy = ngayKy,
                    MaKH = kh.MaKH,
                    TenKhachHang = kh.HoTen,
                    MaChiNhanh = kh.MaChiNhanh,
                    TenChiNhanh = kh.TenChiNhanh,
                    SanPham = SanPham[rnd.Next(SanPham.Length)],
                    PhiBaoHiem = phiNam,
                    TrangThai = rnd.Next(10) == 0 ? "Tạm dừng" : "Hiệu lực"
                };
                // Đóng phí theo quý
                for (int ky = 1; ky <= 4; ky++)
                {
                    var denHan = ngayKy.AddMonths(3 * (ky - 1));
                    var daThu = denHan <= homNay && rnd.Next(100) < 85;
                    hd.KyThuPhi.Add(new KyThuPhi
                    {
                        Ky = ky,
                        NgayDenHan = denHan,
                        SoTien = phiNam / 4,
                        DaThu = daThu,
                        NgayThu = daThu ? denHan.AddDays(rnd.Next(0, 10)) : null
                    });
                }
                ds.Add(hd);
            }
        }
        return ds;
    }
}
