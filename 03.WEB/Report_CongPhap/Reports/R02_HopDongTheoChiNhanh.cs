// =====================================================================
//  TẦNG 4 - NGUYÊN ANH · Chiêu 2: "Càn Khôn Đại Na Di" - nhóm & master-detail
//  Học được:
//   - Tham số báo cáo + danh sách chọn (lookup) + tham số bool ẩn/hiện band
//   - Nối tham số báo cáo -> tham số hàm dữ liệu (lọc tại nguồn)
//   - GroupHeader/GroupFooter, summary theo nhóm và toàn báo cáo
//   - DetailReportBand trên collection lồng (KyThuPhi)
//   - CalculatedField dùng aggregate trên collection: [KyThuPhi][[DaThu]].Sum([SoTien])
//   - Tô màu có điều kiện bằng Expression Binding (ForeColor)
// =====================================================================
using System.Drawing;
using DevExpress.DataAccess;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.Parameters;
using DevExpress.XtraReports.UI;
using Report_CongPhap.Data;
using OdsParameter = DevExpress.DataAccess.ObjectBinding.Parameter;

namespace Report_CongPhap.Reports;

public class R02_HopDongTheoChiNhanh : XtraReport
{
    public R02_HopDongTheoChiNhanh()
    {
        ReportKit.KhoiTao(this, "Hợp đồng theo chi nhánh", ngang: true);
        float w = ReportKit.RongTrang(this);

        // ---------- 1. Tham số ----------
        var pChiNhanh = new Parameter
        {
            Name = "pChiNhanh",
            Description = "Chi nhánh",
            Type = typeof(string),
            Value = DuLieuMau.TatCa
        };
        var lookup = new StaticListLookUpSettings();
        lookup.LookUpValues.Add(new LookUpValue(DuLieuMau.TatCa, "— Tất cả —"));
        lookup.LookUpValues.Add(new LookUpValue("HN", "Hà Nội"));
        lookup.LookUpValues.Add(new LookUpValue("HCM", "TP. Hồ Chí Minh"));
        lookup.LookUpValues.Add(new LookUpValue("DN", "Đà Nẵng"));
        lookup.LookUpValues.Add(new LookUpValue("CT", "Cần Thơ"));
        pChiNhanh.ValueSourceSettings = lookup;

        var pTuNgay = new Parameter { Name = "pTuNgay", Description = "Từ ngày", Type = typeof(DateTime), Value = new DateTime(DuLieuMau.NamMau, 1, 1) };
        var pDenNgay = new Parameter { Name = "pDenNgay", Description = "Đến ngày", Type = typeof(DateTime), Value = new DateTime(DuLieuMau.NamMau, 12, 31) };
        var pHienChiTiet = new Parameter { Name = "pHienChiTiet", Description = "Hiện chi tiết kỳ thu phí", Type = typeof(bool), Value = true };
        Parameters.AddRange(new[] { pChiNhanh, pTuNgay, pDenNgay, pHienChiTiet });

        // ---------- 2. Nguồn dữ liệu: tham số hàm <- tham số báo cáo ----------
        var ods = ReportKit.Ods("odsHopDong", nameof(DuLieuMau.LayHopDong));
        ods.Parameters.Add(new OdsParameter("maChiNhanh", typeof(Expression), new Expression("?pChiNhanh")));
        ods.Parameters.Add(new OdsParameter("tuNgay", typeof(Expression), new Expression("?pTuNgay")));
        ods.Parameters.Add(new OdsParameter("denNgay", typeof(Expression), new Expression("?pDenNgay")));
        DataSource = ods;

        // ---------- 3. Trường tính toán ----------
        CalculatedFields.Add(new CalculatedField
        {
            Name = "DaThuTien",
            DisplayName = "Đã thu",
            FieldType = FieldType.Decimal,
            Expression = "[KyThuPhi][[DaThu] = True].Sum([SoTien])"
        });
        CalculatedFields.Add(new CalculatedField
        {
            Name = "ConLai",
            DisplayName = "Còn phải thu",
            FieldType = FieldType.Decimal,
            Expression = "[PhiBaoHiem] - [DaThuTien]"
        });

        // ---------- 4. Cột ----------
        const string tien = "{0:#,##0}";
        var cots = new[]
        {
            new Cot("STT", "sumRecordNumber()", 0.5f, TextAlignment.MiddleCenter, TongHop: SummaryRunning.Group),
            new Cot("Số HĐ", "[SoHopDong]", 1.3f, TextAlignment.MiddleCenter),
            new Cot("Ngày ký", "[NgayKy]", 0.9f, TextAlignment.MiddleCenter, "{0:dd/MM/yyyy}"),
            new Cot("Khách hàng", "[TenKhachHang]", 1.8f),
            new Cot("Sản phẩm", "[SanPham]", 1.7f),
            new Cot("Phí BH/năm", "[PhiBaoHiem]", 1.2f, TextAlignment.MiddleRight, tien),
            new Cot("Đã thu", "[DaThuTien]", 1.2f, TextAlignment.MiddleRight, tien),
            new Cot("Còn phải thu", "[ConLai]", 1.2f, TextAlignment.MiddleRight, tien),
            new Cot("Trạng thái", "[TrangThai]", 0.9f, TextAlignment.MiddleCenter),
        };

        // ---------- 5. Band ----------
        var reportHeader = new ReportHeaderBand { HeightF = 85 };
        reportHeader.Controls.AddRange(ReportKit.KhoiTieuDe(w, "BÁO CÁO HỢP ĐỒNG BẢO HIỂM THEO CHI NHÁNH",
            "'Từ ngày ' + FormatString('{0:dd/MM/yyyy}', ?pTuNgay) + ' đến ngày ' + FormatString('{0:dd/MM/yyyy}', ?pDenNgay)" +
            " + Iif(?pChiNhanh = '*', ' · Toàn hệ thống', ' · Chi nhánh ' + ?pChiNhanh)"));

        var pageHeader = new PageHeaderBand { HeightF = 28 };
        pageHeader.Controls.Add(ReportKit.BangTieuDe(w, cots));

        var groupHeader = new GroupHeaderBand { HeightF = 28, RepeatEveryPage = true };
        groupHeader.GroupFields.Add(new GroupField(nameof(HopDong.TenChiNhanh)));
        groupHeader.Controls.Add(ReportKit.Nhan(new RectangleF(0, 2, w, 24), "'❖ Chi nhánh: ' + [TenChiNhanh]", "NhomTieuDe"));

        var detail = new DetailBand { HeightF = 24 };
        var bangDong = ReportKit.BangDuLieu(w, cots);
        // Còn nợ thì chữ đỏ, tạm dừng thì chữ xám - chỉ bằng biểu thức, không cần code sự kiện
        bangDong.Rows[0].Cells[7].ExpressionBindings.Add(
            new ExpressionBinding("BeforePrint", "ForeColor", "Iif([ConLai] > 0, 'Firebrick', 'ForestGreen')"));
        bangDong.Rows[0].Cells[8].ExpressionBindings.Add(
            new ExpressionBinding("BeforePrint", "ForeColor", "Iif([TrangThai] = 'Tạm dừng', 'Gray', 'Black')"));
        detail.Controls.Add(bangDong);

        // Master-detail: các kỳ thu phí của từng hợp đồng
        var chiTiet = TaoChiTietKyThuPhi(ods, w);

        var groupFooter = new GroupFooterBand { HeightF = 30 };
        groupFooter.Controls.Add(DongTong(w, "'Cộng ' + [TenChiNhanh] + ': ' + ToStr(sumCount([SoHopDong])) + ' hợp đồng'", SummaryRunning.Group, tien));

        var reportFooter = new ReportFooterBand { HeightF = 140 };
        var tongCuoi = DongTong(w, "'TỔNG CỘNG: ' + ToStr(sumCount([SoHopDong])) + ' hợp đồng'", SummaryRunning.Report, tien);
        tongCuoi.LocationF = new PointF(0, 6);
        reportFooter.Controls.Add(tongCuoi);
        reportFooter.Controls.AddRange(ReportKit.KhoiChuKy(w, 45, "Người lập biểu", "Kế toán trưởng", "Giám đốc"));

        Bands.AddRange(new Band[] { reportHeader, pageHeader, groupHeader, detail, chiTiet, groupFooter, reportFooter });
    }

    private static DetailReportBand TaoChiTietKyThuPhi(object ods, float w)
    {
        var band = new DetailReportBand { DataSource = ods, DataMember = nameof(HopDong.KyThuPhi), Level = 0 };
        // Ẩn/hiện cả band theo tham số bool
        band.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Visible", "?pHienChiTiet"));

        float lui = 60, rong = w * 0.6f;
        var cots = new[]
        {
            new Cot("", "'Kỳ ' + ToStr([Ky])", 0.6f, TextAlignment.MiddleCenter),
            new Cot("", "[NgayDenHan]", 1f, TextAlignment.MiddleCenter, "Hạn {0:dd/MM/yyyy}"),
            new Cot("", "[SoTien]", 1f, TextAlignment.MiddleRight, "{0:#,##0}"),
            new Cot("", "Iif([DaThu], 'Đã thu ' + FormatString('{0:dd/MM/yyyy}', [NgayThu]), Iif([NgayDenHan] < Today(), 'QUÁ HẠN', 'Chưa đến hạn'))",
                    1.4f, TextAlignment.MiddleLeft),
        };
        var t = ReportKit.BangDuLieu(rong, cots, cao: 18, chanLe: false);
        t.LocationF = new PointF(lui, 0);
        t.Font = ReportKit.F(8.5f, DevExpress.Drawing.DXFontStyle.Italic);
        t.Rows[0].Cells[3].ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "ForeColor",
            "Iif([DaThu], 'ForestGreen', Iif([NgayDenHan] < Today(), 'Red', 'DimGray'))"));

        var detail = new DetailBand { HeightF = 18 };
        detail.Controls.Add(t);
        band.Bands.Add(detail);
        return band;
    }

    /// <summary>Dòng tổng: 5 cột đầu gộp làm nhãn, 3 cột tiền là summary, cột cuối trống.</summary>
    private static XRTable DongTong(float w, string nhan, SummaryRunning running, string dinhDang)
    {
        var cells = new[]
        {
            ReportKit.O(new Cot("", nhan, 0.5f + 1.3f + 0.9f + 1.8f + 1.7f, TextAlignment.MiddleLeft, TongHop: running), "Tong"),
            ReportKit.O(new Cot("", "sumSum([PhiBaoHiem])", 1.2f, TextAlignment.MiddleRight, dinhDang, running), "Tong"),
            ReportKit.O(new Cot("", "sumSum([DaThuTien])", 1.2f, TextAlignment.MiddleRight, dinhDang, running), "Tong"),
            ReportKit.O(new Cot("", "sumSum([ConLai])", 1.2f, TextAlignment.MiddleRight, dinhDang, running), "Tong"),
            ReportKit.O(new Cot("", "", 0.9f), "Tong"),
        };
        return ReportKit.Bang(w, 24, cells);
    }
}
