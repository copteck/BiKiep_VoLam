// =====================================================================
//  TẦNG 6 - LUYỆN HƯ · Chiêu 4: "Thiên Ngoại Phi Tiên" - biểu đồ
//  Học được:
//   - XRChart với series sinh động theo dữ liệu (SeriesDataMember)
//   - Chart và bảng dùng chung 1 nguồn dữ liệu
//   - Nhóm theo tháng + tổng nhóm
// =====================================================================
using System.Drawing;
using DevExpress.XtraCharts;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using Report_CongPhap.Data;

namespace Report_CongPhap.Reports;

public class R04_BieuDoDoanhThu : XtraReport
{
    public R04_BieuDoDoanhThu()
    {
        ReportKit.KhoiTao(this, "Biểu đồ doanh thu", ngang: true);
        float w = ReportKit.RongTrang(this);

        var ods = ReportKit.Ods("odsDoanhThu", nameof(DuLieuMau.LayDoanhThuThang));
        DataSource = ods;

        // ---------- Chart ----------
        var chart = new XRChart
        {
            BoundsF = new RectangleF(0, 85, w, 330),
            DataSource = ods,
            SeriesDataMember = nameof(DoanhThuThang.TenChiNhanh)   // mỗi chi nhánh 1 series, tự sinh
        };
        chart.SeriesTemplate.ArgumentDataMember = nameof(DoanhThuThang.Thang);
        chart.SeriesTemplate.ValueDataMembers.AddRange(nameof(DoanhThuThang.DoanhThu));
        chart.SeriesTemplate.View = new SideBySideBarSeriesView();
        chart.Legend.AlignmentHorizontal = LegendAlignmentHorizontal.Center;
        chart.Legend.AlignmentVertical = LegendAlignmentVertical.TopOutside;
        chart.Legend.Direction = LegendDirection.LeftToRight;
        chart.Titles.Add(new ChartTitle { Text = $"Doanh thu thu phí theo tháng năm {DuLieuMau.NamMau} (VNĐ)" });

        var reportHeader = new ReportHeaderBand { HeightF = 430 };
        reportHeader.Controls.AddRange(ReportKit.KhoiTieuDe(w, "BÁO CÁO DOANH THU THU PHÍ"));
        // Summary đặt ở ReportHeader vẫn tính được tổng toàn báo cáo
        var tongDau = ReportKit.Nhan(new RectangleF(0, 55, w, 20),
            "'Tổng doanh thu cả năm: ' + FormatString('{0:#,##0}', sumSum([DoanhThu])) + ' đồng'", "TieuDePhu");
        tongDau.Summary = new XRSummary { Running = SummaryRunning.Report };
        reportHeader.Controls.Add(tongDau);
        reportHeader.Controls.Add(chart);

        // ---------- Bảng số liệu ----------
        const string tien = "{0:#,##0}";
        var cots = new[]
        {
            new Cot("Tháng", "[Thang]", 1f, TextAlignment.MiddleCenter),
            new Cot("Chi nhánh", "[TenChiNhanh]", 3f),
            new Cot("Doanh thu", "[DoanhThu]", 2f, TextAlignment.MiddleRight, tien),
        };

        var pageHeader = new PageHeaderBand { HeightF = 28 };
        pageHeader.Controls.Add(ReportKit.BangTieuDe(w, cots));

        var groupHeader = new GroupHeaderBand { HeightF = 0 };
        groupHeader.GroupFields.Add(new GroupField(nameof(DoanhThuThang.ThangSo)));

        var detail = new DetailBand { HeightF = 22 };
        detail.Controls.Add(ReportKit.BangDuLieu(w, cots, cao: 22));

        var groupFooter = new GroupFooterBand { HeightF = 24 };
        groupFooter.Controls.Add(ReportKit.Bang(w, 24, new[]
        {
            ReportKit.O(new Cot("", "'Cộng ' + [Thang]", 4f), "Tong"),
            ReportKit.O(new Cot("", "sumSum([DoanhThu])", 2f, TextAlignment.MiddleRight, tien, SummaryRunning.Group), "Tong"),
        }));

        Bands.AddRange(new Band[] { reportHeader, pageHeader, groupHeader, detail, groupFooter });
    }
}
