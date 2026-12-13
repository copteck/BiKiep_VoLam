// =====================================================================
//  TẦNG 2 - TRÚC CƠ: "Nội công nền" dùng chung cho mọi báo cáo.
//  Gom font, khổ giấy, style, bảng biểu về một chỗ -> mọi báo cáo đồng bộ,
//  đổi giao diện toàn hệ thống chỉ sửa 1 file.
//
//  Ghi chú phiên bản: từ v23.x XRControl.Font là DevExpress.Drawing.DXFont,
//  PaperKind là DXPaperKind. Nếu dùng bản cũ (22.1 trở về trước) đổi sang
//  System.Drawing.Font / System.Drawing.Printing.PaperKind tại file này.
// =====================================================================
using System.Drawing;
using DevExpress.DataAccess.ObjectBinding;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using Report_CongPhap.Data;

namespace Report_CongPhap.Reports;

/// <summary>Định nghĩa 1 cột bảng: tiêu đề, biểu thức dữ liệu, tỉ lệ độ rộng.</summary>
public record Cot(
    string TieuDe,
    string BieuThuc,
    float TyLe,
    TextAlignment Canh = TextAlignment.MiddleLeft,
    string? DinhDang = null,
    SummaryRunning? TongHop = null);

public static class ReportKit
{
    public const string FontChu = "Times New Roman";   // font có đủ dấu tiếng Việt (Linux: cài gói font!)

    public static readonly Color MauChuDao = Color.FromArgb(0x8B, 0x1E, 0x1E);   // đỏ son
    public static readonly Color MauNen = Color.FromArgb(0xFB, 0xF5, 0xEC);      // giấy dó
    public static readonly Color MauTong = Color.FromArgb(0xF3, 0xE6, 0xD0);
    public static readonly Color MauVien = Color.FromArgb(0xC9, 0xB2, 0x8F);

    public static DXFont F(float size, DXFontStyle style = DXFontStyle.Regular) => new(FontChu, size, style);

    /// <summary>Khởi tạo khung chuẩn: khổ giấy, lề, style, chân trang có số trang.</summary>
    public static void KhoiTao(XtraReport r, string tenHienThi, bool ngang = false, DXPaperKind kho = DXPaperKind.A4)
    {
        r.DisplayName = tenHienThi;
        r.PaperKind = kho;
        r.Landscape = ngang;
        r.Margins = new(60, 60, 50, 50);
        r.Font = F(10);
        ThemStyle(r);

        r.Bands.Add(new TopMarginBand { HeightF = 50 });

        var bottom = new BottomMarginBand { HeightF = 50 };
        float w = RongTrang(r);
        bottom.Controls.Add(new XRPageInfo
        {
            BoundsF = new RectangleF(0, 10, w / 2, 20),
            PageInfo = PageInfo.DateTime,
            TextFormatString = "In lúc {0:dd/MM/yyyy HH:mm}",
            StyleName = "ChanTrang"
        });
        bottom.Controls.Add(new XRPageInfo
        {
            BoundsF = new RectangleF(w / 2, 10, w / 2, 20),
            PageInfo = PageInfo.NumberOfTotal,
            TextFormatString = "Trang {0} / {1}",
            TextAlignment = TextAlignment.MiddleRight,
            StyleName = "ChanTrang"
        });
        r.Bands.Add(bottom);
    }

    public static float RongTrang(XtraReport r) => (float)(r.PageWidth - r.Margins.Left - r.Margins.Right);

    public static ObjectDataSource Ods(string name, string method) => new()
    {
        Name = name,
        DataSource = typeof(DuLieuMau),
        DataMember = method,
        Constructor = new ObjectConstructorInfo()
    };

    private static void ThemStyle(XtraReport r)
    {
        var pad = new PaddingInfo(4, 4, 2, 2);
        r.StyleSheet.AddRange(new[]
        {
            new XRControlStyle { Name = "TieuDe", Font = F(16, DXFontStyle.Bold), ForeColor = MauChuDao, TextAlignment = TextAlignment.MiddleCenter },
            new XRControlStyle { Name = "TieuDePhu", Font = F(10, DXFontStyle.Italic), ForeColor = Color.DimGray, TextAlignment = TextAlignment.MiddleCenter },
            new XRControlStyle { Name = "HeaderBang", Font = F(10, DXFontStyle.Bold), ForeColor = Color.White, BackColor = MauChuDao,
                                 Borders = BorderSide.All, BorderColor = MauVien, Padding = pad, TextAlignment = TextAlignment.MiddleCenter },
            new XRControlStyle { Name = "DongDuLieu", Font = F(10), Borders = BorderSide.Left | BorderSide.Right | BorderSide.Bottom,
                                 BorderColor = MauVien, Padding = pad },
            new XRControlStyle { Name = "DongChan", BackColor = MauNen },
            new XRControlStyle { Name = "NhomTieuDe", Font = F(11, DXFontStyle.Bold), ForeColor = MauChuDao, Padding = pad },
            new XRControlStyle { Name = "Tong", Font = F(10, DXFontStyle.Bold), BackColor = MauTong,
                                 Borders = BorderSide.All, BorderColor = MauVien, Padding = pad },
            new XRControlStyle { Name = "ChanTrang", Font = F(8, DXFontStyle.Italic), ForeColor = Color.Gray },
            new XRControlStyle { Name = "KyTen", Font = F(10, DXFontStyle.Bold), TextAlignment = TextAlignment.TopCenter },
        });
    }

    // -------------------- Khối tiêu đề --------------------

    public static XRControl[] KhoiTieuDe(float w, string tieuDe, string? bieuThucPhu = null, float y = 0)
    {
        var list = new List<XRControl>
        {
            new XRLabel { BoundsF = new RectangleF(0, y, w, 20), Text = "CÔNG TY TNHH BÍ KÍP VÕ LÂM", Font = F(9, DXFontStyle.Bold), ForeColor = Color.DimGray },
            new XRLabel { BoundsF = new RectangleF(0, y + 25, w, 30), Text = tieuDe, StyleName = "TieuDe" }
        };
        if (bieuThucPhu is not null)
            list.Add(Nhan(new RectangleF(0, y + 55, w, 20), bieuThucPhu, "TieuDePhu"));
        return list.ToArray();
    }

    /// <summary>Label hiển thị theo biểu thức (Expression Binding).</summary>
    public static XRLabel Nhan(RectangleF bounds, string bieuThuc, string? style = null, string? dinhDang = null)
    {
        var lb = new XRLabel { BoundsF = bounds, StyleName = style ?? "", TextFormatString = dinhDang ?? "", Multiline = true, WordWrap = true };
        lb.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", bieuThuc));
        return lb;
    }

    // -------------------- Bảng --------------------

    public static XRTable BangTieuDe(float w, IEnumerable<Cot> cots, float cao = 28)
        => Bang(w, cao, cots.Select(c => new XRTableCell { Text = c.TieuDe, Weight = c.TyLe, StyleName = "HeaderBang", Multiline = true }));

    public static XRTable BangDuLieu(float w, IEnumerable<Cot> cots, float cao = 24, string style = "DongDuLieu", bool chanLe = true)
    {
        var t = Bang(w, cao, cots.Select(c => O(c, style)));
        if (chanLe) t.EvenStyleName = "DongChan";
        return t;
    }

    public static XRTableCell O(Cot c, string style)
    {
        var cell = new XRTableCell
        {
            Weight = c.TyLe,
            StyleName = style,
            TextAlignment = c.Canh,
            TextFormatString = c.DinhDang ?? "",
            CanGrow = true,
            WordWrap = true
        };
        if (c.TongHop is { } running)
            cell.Summary = new XRSummary { Running = running };
        if (!string.IsNullOrEmpty(c.BieuThuc))
            cell.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", c.BieuThuc));
        return cell;
    }

    public static XRTable Bang(float w, float cao, IEnumerable<XRTableCell> cells)
    {
        var t = new XRTable { LocationF = new PointF(0, 0), WidthF = w, HeightF = cao };
        t.BeginInit();
        var row = new XRTableRow { HeightF = cao };
        row.Cells.AddRange(cells.ToArray());
        t.Rows.Add(row);
        t.EndInit();
        return t;
    }

    /// <summary>Khối chữ ký cuối báo cáo (Người lập - Kế toán trưởng - Giám đốc).</summary>
    public static XRControl[] KhoiChuKy(float w, float y, params string[] chucDanh)
    {
        var ngay = Nhan(new RectangleF(w * 2 / 3, y, w / 3, 20),
            "'Ngày ' + FormatString('{0:dd}', Today()) + ' tháng ' + FormatString('{0:MM}', Today()) + ' năm ' + FormatString('{0:yyyy}', Today())",
            "TieuDePhu");
        var t = Bang(w, 60, chucDanh.Select(c => new XRTableCell
        {
            Text = c + "\r\n(Ký, họ tên)",
            Multiline = true,
            Weight = 1,
            StyleName = "KyTen"
        }));
        t.LocationF = new PointF(0, y + 22);
        return new XRControl[] { ngay, t };
    }
}
