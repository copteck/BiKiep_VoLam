// =====================================================================
//  TẦNG 5 - HÓA THẦN · Chiêu 3: "Lăng Ba Vi Bộ" - chứng từ kế toán
//  Học được:
//   - Khổ A5 ngang, mỗi bản ghi = 1 trang (PageBreak.AfterBandExceptLastEntry)
//   - Hàm tự chế DocSoThanhChu([SoTien]) đăng ký trong Program.cs
//   - CalculatedField ghép chuỗi ngày kiểu "Ngày 05 tháng 03 năm 2026"
//   - QR code chứa dữ liệu chứng từ (đối soát bằng điện thoại)
// =====================================================================
using System.Drawing;
using DevExpress.DataAccess;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.BarCode;
using DevExpress.XtraReports.Parameters;
using DevExpress.XtraReports.UI;
using Report_CongPhap.Data;
using Report_CongPhap.Services;
using OdsParameter = DevExpress.DataAccess.ObjectBinding.Parameter;

namespace Report_CongPhap.Reports;

public class R03_PhieuThu : XtraReport
{
    public R03_PhieuThu()
    {
        ReportKit.KhoiTao(this, "Phiếu thu", ngang: true, kho: DXPaperKind.A5);
        float w = ReportKit.RongTrang(this);

        Parameters.Add(new Parameter
        {
            Name = "pSoPhieu",
            Description = "Số phiếu (* = tất cả)",
            Type = typeof(string),
            Value = DuLieuMau.TatCa
        });

        var ods = ReportKit.Ods("odsPhieuThu", nameof(DuLieuMau.LayPhieuThu));
        ods.Parameters.Add(new OdsParameter("soPhieu", typeof(Expression), new Expression("?pSoPhieu")));
        DataSource = ods;

        CalculatedFields.Add(new CalculatedField
        {
            Name = "NgayChu",
            FieldType = FieldType.String,
            Expression = "'Ngày ' + FormatString('{0:dd}', [NgayThu]) + ' tháng ' + FormatString('{0:MM}', [NgayThu]) + ' năm ' + FormatString('{0:yyyy}', [NgayThu])"
        });

        var d = new DetailBand { HeightF = 430, PageBreak = PageBreak.AfterBandExceptLastEntry };

        // --- Góc trái: đơn vị; góc phải: mẫu số ---
        d.Controls.Add(new XRLabel { BoundsF = new RectangleF(0, 0, w * 0.55f, 18), Text = "CÔNG TY TNHH BÍ KÍP VÕ LÂM", Font = ReportKit.F(10, DXFontStyle.Bold) });
        d.Controls.Add(new XRLabel { BoundsF = new RectangleF(0, 18, w * 0.55f, 18), Text = "Địa chỉ: Số 1 đường Thiếu Lâm, quận Tung Sơn", Font = ReportKit.F(9) });
        d.Controls.Add(new XRLabel
        {
            BoundsF = new RectangleF(w * 0.55f, 0, w * 0.45f, 36),
            Text = "Mẫu số 01 - TT\r\n(Ban hành theo Thông tư số 200/2014/TT-BTC)",
            Multiline = true,
            Font = ReportKit.F(8.5f, DXFontStyle.Italic),
            TextAlignment = TextAlignment.TopCenter
        });

        // --- Tiêu đề ---
        d.Controls.Add(new XRLabel { BoundsF = new RectangleF(0, 45, w, 30), Text = "PHIẾU THU", StyleName = "TieuDe", Font = ReportKit.F(18, DXFontStyle.Bold) });
        d.Controls.Add(ReportKit.Nhan(new RectangleF(0, 75, w, 18), "[NgayChu]", "TieuDePhu"));
        d.Controls.Add(ReportKit.Nhan(new RectangleF(0, 93, w, 18), "'Số: ' + [SoPhieu]", "TieuDePhu"));

        // --- QR code đối soát ---
        var qr = new XRBarCode
        {
            BoundsF = new RectangleF(w - 90, 45, 90, 90),
            Symbology = new QRCodeGenerator { CompactionMode = QRCodeCompactionMode.Byte, ErrorCorrectionLevel = QRCodeErrorCorrectionLevel.M },
            AutoModule = true,
            ShowText = false,
            Padding = new PaddingInfo(2, 2, 2, 2)
        };
        qr.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text",
            "'PT|' + [SoPhieu] + '|' + FormatString('{0:yyyyMMdd}', [NgayThu]) + '|' + ToStr([SoTien])"));
        d.Controls.Add(qr);

        // --- Nội dung ---
        float y = 145, h = 22;
        void Dong(string bieuThuc, DXFontStyle kieu = DXFontStyle.Regular)
        {
            var lb = ReportKit.Nhan(new RectangleF(0, y, w, h), bieuThuc);
            lb.Font = ReportKit.F(10.5f, kieu);
            lb.CanGrow = true;
            d.Controls.Add(lb);
            y += h;
        }
        Dong("'Họ và tên người nộp tiền: ' + [NguoiNop]");
        Dong("'Địa chỉ: ' + [DiaChi]");
        Dong("'Lý do nộp: ' + [LyDo]");
        Dong("'Số tiền: ' + FormatString('{0:#,##0}', [SoTien]) + ' đồng'", DXFontStyle.Bold);
        Dong($"'Viết bằng chữ: ' + {DocSoThanhChuFunction.TenHam}([SoTien])", DXFontStyle.Italic);
        Dong("'Kèm theo: ........ chứng từ gốc.'");

        // --- Chữ ký 5 bên ---
        d.Controls.AddRange(ReportKit.KhoiChuKy(w, y + 8, "Giám đốc", "Kế toán trưởng", "Người nộp tiền", "Người lập phiếu", "Thủ quỹ"));
        var tenKy = ReportKit.Bang(w, 20, new[]
        {
            new XRTableCell { Weight = 1 }, new XRTableCell { Weight = 1 },
            KyTen("[NguoiNop]"), KyTen("[NguoiLap]"), new XRTableCell { Weight = 1 }
        });
        tenKy.LocationF = new PointF(0, y + 8 + 22 + 60 + 20);
        d.Controls.Add(tenKy);

        Bands.Add(d);
    }

    private static XRTableCell KyTen(string bieuThuc)
    {
        var c = new XRTableCell { Weight = 1, TextAlignment = TextAlignment.MiddleCenter, Font = ReportKit.F(10, DXFontStyle.Bold) };
        c.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", bieuThuc));
        return c;
    }
}
