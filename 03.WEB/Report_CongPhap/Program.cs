// =====================================================================
//  TẦNG 1 - LUYỆN KHÍ: khai mở kinh mạch cho DevExpress Reporting
//  Đọc kèm: docs/CONG_PHAP_DEVEXPRESS_REPORT.md
// =====================================================================
using System.Globalization;
using DevExpress.AspNetCore;
using DevExpress.AspNetCore.Reporting;
using DevExpress.XtraReports.Web.Extensions;
using Report_CongPhap.Data;
using Report_CongPhap.Services;

var builder = WebApplication.CreateBuilder(args);

// 0) Văn hóa vi-VN: {0:#,##0} -> 1.200.000 ; {0:dd/MM/yyyy} đúng kiểu Việt
var vi = new CultureInfo("vi-VN");
CultureInfo.DefaultThreadCurrentCulture = vi;
CultureInfo.DefaultThreadCurrentUICulture = vi;

// 1) MVC + DevExpress controls (cung cấp HtmlHelper Html.DevExpress()...)
builder.Services.AddControllersWithViews();
builder.Services.AddDevExpressControls();

// 2) Kho lưu báo cáo: Viewer & Designer đều đi qua lớp này để lấy/lưu file .repx
builder.Services.AddScoped<ReportStorageWebExtension, FileReportStorage>();
builder.Services.AddSingleton<ReportExportService>();

// 3) Cấu hình dịch vụ Reporting
builder.Services.ConfigureReportingServices(configurator =>
{
    if (builder.Environment.IsDevelopment())
    {
        // Hiện lỗi chi tiết phía client - TUYỆT ĐỐI tắt ở production
        configurator.UseDevelopmentMode();
    }

    configurator.ConfigureReportDesigner(designer =>
    {
        // Data Source Wizard trong Designer sẽ liệt kê ConnectionStrings trong appsettings.json
        designer.RegisterDataSourceWizardConfigFileConnectionStringsProvider();
    });

    configurator.ConfigureWebDocumentViewer(viewer =>
    {
        // Cache report đã dựng -> chuyển trang/xuất file nhanh hơn
        viewer.UseCachedReportSourceBuilder();
    });
});

var app = builder.Build();

// 4) Tâm pháp bảo mật: chỉ cho phép deserialize các kiểu dữ liệu ta tin tưởng
//    (ObjectDataSource trong file .repx trỏ tới DuLieuMau)
DevExpress.Utils.DeserializationSettings.RegisterTrustedClass(typeof(DuLieuMau));

// 5) Đăng ký hàm tự chế dùng được trong Expression Editor: DocSoThanhChu([SoTien])
DevExpress.XtraReports.Expressions.CustomFunctions.Register(new DocSoThanhChuFunction());

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseDevExpressControls();
app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
