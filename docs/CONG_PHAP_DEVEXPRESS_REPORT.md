# ☯ CỬU TRỌNG THIÊN BÁO BIỂU CHÂN KINH
## Bí kíp DevExpress Reporting cho C# Web (ASP.NET Core)

> *"Báo cáo đẹp không nhờ kéo thả nhanh, mà nhờ nội công vững: dữ liệu đúng, biểu thức gọn, kiến trúc sạch."*

Bí kíp này gồm **9 tầng**, mỗi tầng có **tâm pháp** (nguyên lý), **chiêu thức** (code chạy được) và **cấm kỵ** (lỗi hay gặp).
Toàn bộ code mẫu nằm trong dự án luyện công: **`03.WEB/Report_CongPhap`**.

| Tầng | Cảnh giới | Nội dung | Chiêu thức trong dự án |
|---|---|---|---|
| 1 | Luyện Khí | Cài đặt, NuGet, npm, Program.cs, 3 controller | `Program.cs`, `Controllers/ReportingControllers.cs` |
| 2 | Trúc Cơ | Giải phẫu XtraReport: band, control, style | `Reports/ReportKit.cs`, `R01_DanhSachKhachHang.cs` |
| 3 | Kết Đan | Nguồn dữ liệu: Object, SQL, EF, JSON, Federation | `Data/DuLieuMau.cs` |
| 4 | Nguyên Anh | Tham số, lọc, nhóm, tổng, master-detail, subreport | `R02_HopDongTheoChiNhanh.cs` |
| 5 | Hóa Thần | Biểu thức, calculated field, hàm tự chế, định dạng có điều kiện | `R03_PhieuThu.cs`, `Services/DocSoTien.cs` |
| 6 | Luyện Hư | Biểu đồ, cross-tab, mã vạch/QR, watermark, mục lục, drill-down | `R04_BieuDoDoanhThu.cs` |
| 7 | Hợp Thể | Web Viewer, Report Designer, kho lưu, JS API, Blazor | `Views/Home/*.cshtml`, `Services/FileReportStorage.cs`, `wwwroot/js/congphap.js` |
| 8 | Đại Thừa | Xuất file qua API, hiệu năng, cache, Linux/Docker | `Services/ReportExportService.cs`, `Controllers/ExportController.cs` |
| 9 | Độ Kiếp | Bảo mật, tẩu hỏa nhập ma (bắt bệnh), checklist production | toàn bộ |

---

## TẦNG 1 · LUYỆN KHÍ — Khai mở kinh mạch

### 1.1 Tâm pháp: hiểu kiến trúc trước khi gõ code

```
 Trình duyệt                                   ASP.NET Core Server
┌──────────────────────────┐   AJAX POST    ┌───────────────────────────────────────┐
│ Web Document Viewer (JS) │ ─────────────► │ /DXXRDV  WebDocumentViewerController  │
│ Report Designer (JS)     │ ─────────────► │ /DXXRD   ReportDesignerController     │
│  └ Query Builder (JS)    │ ─────────────► │ /DXXQB   QueryBuilderController       │
└──────────────────────────┘                │        │                              │
        ▲  npm: devexpress-reporting,       │        ▼                              │
        │       @devexpress/analytics-core, │ ReportStorageWebExtension (lấy/lưu    │
        │       devextreme-dist             │   layout .repx)                       │
        │                                   │        │                              │
        │                                   │        ▼                              │
        └──── HTML + trang PNG/SVG ◄─────── │ XtraReport + DataSource → Document    │
                                            └───────────────────────────────────────┘
```

* **Phía server** (NuGet `DevExpress.AspNetCore.Reporting`): dựng tài liệu, phân trang, xuất file.
* **Phía client** (npm): chỉ hiển thị và gửi lệnh. Mọi dữ liệu được xử lý ở server → an toàn.
* **XtraReport** là "chiêu thức"; **.repx** là bản ghi chiêu thức dạng XML (layout), có thể lưu DB và sửa trong Designer.

### 1.2 Chuẩn bị binh khí

1. **License DevExpress** (Reporting hoặc Universal/DXperience). Không có license vẫn chạy được nhưng hiện cảnh báo trial.
2. **NuGet feed riêng của DevExpress**: lấy key ở trang *nuget.devexpress.com* (đăng nhập tài khoản DevExpress) rồi:
   ```bash
   dotnet nuget add source https://nuget.devexpress.com/<FEED_KEY>/api/v3/index.json -n DevExpress
   ```
   Hoặc dùng thư mục cài đặt offline (như `NuGet.config` ở gốc repo đang trỏ tới `C:\Program Files\DevExpress 22.1\...`).
   ⚠️ **Đừng commit feed key lên git** — để trong `%AppData%\NuGet\NuGet.Config` của máy.
3. **Node.js ≥ 18** để `npm install` các gói client.
4. **.NET 8 SDK** (dự án mẫu nhắm `net8.0`).

### 1.3 Khai báo dự án (`Report_CongPhap.csproj`)

```xml
<PropertyGroup>
  <TargetFramework>net8.0</TargetFramework>
  <DevExpressVersion>24.2.3</DevExpressVersion>   <!-- ĐỔI Ở MỘT CHỖ -->
</PropertyGroup>
<ItemGroup>
  <PackageReference Include="DevExpress.AspNetCore.Reporting" Version="$(DevExpressVersion)" />
  <PackageReference Include="BuildBundlerMinifier" Version="3.2.449" />
</ItemGroup>
<ItemGroup Condition="!$([MSBuild]::IsOSPlatform('Windows'))">
  <PackageReference Include="DevExpress.Drawing.Skia" Version="$(DevExpressVersion)" />
</ItemGroup>
```

> **Nguyên tắc vàng:** số phiên bản NuGet `DevExpress.*` **phải trùng tuyệt đối** với npm `devexpress-reporting`, `@devexpress/analytics-core`, `devextreme-dist` trong `package.json`. Lệch 1 số → giao diện trắng trơn hoặc lỗi JS khó hiểu.

> Repo hiện có bản cài **22.1**. Nếu chỉ có 22.1: đặt `DevExpressVersion=22.1.x`, `package.json` cũng `22.1.x`, và trong `ReportKit.cs` đổi `DXFont` → `System.Drawing.Font`, `DXPaperKind` → `System.Drawing.Printing.PaperKind` (các kiểu `DX*` đa nền tảng có từ những bản 22.2/23.1 trở đi).

### 1.4 `Program.cs` — 5 huyệt đạo phải đả thông

```csharp
builder.Services.AddControllersWithViews();
builder.Services.AddDevExpressControls();                                   // ① HtmlHelper Html.DevExpress()
builder.Services.AddScoped<ReportStorageWebExtension, FileReportStorage>(); // ② Kho lưu báo cáo
builder.Services.ConfigureReportingServices(c =>                            // ③ Cấu hình reporting
{
    if (builder.Environment.IsDevelopment()) c.UseDevelopmentMode();
    c.ConfigureReportDesigner(d => d.RegisterDataSourceWizardConfigFileConnectionStringsProvider());
    c.ConfigureWebDocumentViewer(v => v.UseCachedReportSourceBuilder());
});
var app = builder.Build();
DeserializationSettings.RegisterTrustedClass(typeof(DuLieuMau));            // ④ Tin tưởng kiểu dữ liệu
app.UseDevExpressControls();                                                 // ⑤ Middleware tài nguyên
```

### 1.5 Ba controller "huyệt đạo" (bắt buộc)

```csharp
public class CustomWebDocumentViewerController : WebDocumentViewerController {
    public CustomWebDocumentViewerController(IWebDocumentViewerMvcControllerService s) : base(s) { }
}
public class CustomReportDesignerController : ReportDesignerController { /* tương tự */ }
public class CustomQueryBuilderController  : QueryBuilderController  { /* tương tự */ }
```
Thiếu → `404 /DXXRDV` hoặc `/DXXRD`. Đây cũng là nơi gắn `[Authorize]`.

### 1.6 Tài nguyên client

`package.json` + `bundleconfig.json` (BuildBundlerMinifier gộp lúc build) tạo ra:

| Bundle | Dùng cho |
|---|---|
| `css/thirdparty.bundle.css`, `js/reporting.thirdparty.bundle.js` | jQuery, knockout, ace editor, theme DevExtreme |
| `css/viewer.part.bundle.css`, `js/viewer.part.bundle.js` | Web Document Viewer |
| `css/designer.part.bundle.css`, `js/designer.part.bundle.js` | Report Designer (cần cả bundle viewer) |

Thứ tự nạp: **thirdparty → viewer → designer**, đặt trong `<head>`.

### 1.7 Chạy thử

```bash
cd 03.WEB/Report_CongPhap
npm install          # csproj cũng tự chạy nếu chưa có node_modules
dotnet run
# mở https://localhost:7177
```

---

## TẦNG 2 · TRÚC CƠ — Giải phẫu một báo cáo

### 2.1 Band — kinh mạch của báo cáo

```
TopMargin          ← lề trên (header in trên lề)
ReportHeader       ← 1 lần đầu báo cáo: tên công ty, tiêu đề, tham số
PageHeader         ← mỗi trang: tiêu đề cột
  GroupHeader      ← đầu mỗi nhóm (lồng được nhiều cấp, Level 0 là ngoài cùng)
    Detail         ← mỗi bản ghi
      DetailReport ← bảng con (master-detail) với Detail riêng
  GroupFooter      ← tổng nhóm
ReportFooter       ← 1 lần cuối: tổng cộng, chữ ký
PageFooter         ← mỗi trang
BottomMargin       ← số trang, ngày in
```

### 2.2 Control hay dùng

| Control | Công dụng | Mẹo |
|---|---|---|
| `XRLabel` | Văn bản | `CanGrow`, `WordWrap`, `Multiline` cho nội dung dài |
| `XRTable/Row/Cell` | Bảng — **luôn dùng thay vì nhiều label rời** | `Weight` của cell là tỉ lệ độ rộng; cột thẳng hàng giữa các band |
| `XRPageInfo` | Số trang, ngày in, người dùng | `PageInfo.NumberOfTotal` + `"Trang {0}/{1}"` |
| `XRPictureBox` | Logo, ảnh | Bind `ImageSource` hoặc `ImageUrl` |
| `XRRichText` | HTML/RTF | Nặng, chỉ dùng khi cần |
| `XRSubreport` | Nhúng báo cáo khác | `ReportSourceUrl` hoặc `ReportSource` |
| `XRChart`, `XRCrossTab`, `XRBarCode`, `XRGauge`, `XRSparkline` | Xem Tầng 6 | |
| `XRCheckBox`, `XRShape`, `XRLine`, `XRPanel` | Trang trí, nhóm control | `XRPanel` có `CanGrow` cho khối liền |

### 2.3 Hai con đường luyện công

| | Thiết kế bằng **Visual Studio Designer** (.cs + .Designer.cs) hoặc **.repx** | Viết bằng **code** (như dự án mẫu) |
|---|---|---|
| Ưu | Kéo thả trực quan, người không lập trình cũng sửa được | Tái sử dụng (ReportKit), review được qua git diff, sinh động theo cấu hình |
| Nhược | Diff XML khó đọc | Mất thời gian căn vị trí |
| Khi nào | Chứng từ có layout cố định, cần sửa thường xuyên | Báo cáo dạng bảng hàng loạt, cột động |

> **Tâm pháp kết hợp:** viết bằng code → lưu ra `.repx` (qua `ReportStorageWebExtension`) → người dùng tinh chỉnh trong Web Designer → file đã sửa được ưu tiên (xem `FileReportStorage.TaiBaoCao`).

### 2.4 Chiêu 1: Danh sách khách hàng (`R01_DanhSachKhachHang.cs`)

```csharp
public class R01_DanhSachKhachHang : XtraReport
{
    public R01_DanhSachKhachHang()
    {
        ReportKit.KhoiTao(this, "Danh sách khách hàng");          // khổ giấy, style, số trang
        DataSource = ReportKit.Ods("odsKhachHang", nameof(DuLieuMau.LayKhachHang));
        var cots = new[] {
            new Cot("STT", "sumRecordNumber()", 0.5f, TextAlignment.MiddleCenter, TongHop: SummaryRunning.Report),
            new Cot("Họ và tên", "[HoTen]", 2f),
            new Cot("Ngày sinh", "[NgaySinh]", 1f, TextAlignment.MiddleCenter, "{0:dd/MM/yyyy}"),
            ...
        };
        pageHeader.Controls.Add(ReportKit.BangTieuDe(w, cots));    // cùng mảng cột →
        detail.Controls.Add(ReportKit.BangDuLieu(w, cots));         // tiêu đề & dữ liệu luôn thẳng hàng
        detail.SortFields.Add(new GroupField("HoTen", XRColumnSortOrder.Ascending));
    }
}
```

**Bí quyết ReportKit:** định nghĩa cột **một lần** (`record Cot`) rồi sinh cả hàng tiêu đề, hàng dữ liệu, hàng tổng → không bao giờ lệch cột.

### 2.5 Style — áo giáp đồng bộ

```csharp
r.StyleSheet.Add(new XRControlStyle { Name = "HeaderBang", Font = F(10, DXFontStyle.Bold),
                                      ForeColor = Color.White, BackColor = MauChuDao, Borders = BorderSide.All });
cell.StyleName = "HeaderBang";
table.EvenStyleName = "DongChan";   // tô nền xen kẽ dòng chẵn
```
Đổi màu toàn hệ thống = sửa 1 chỗ trong `ReportKit.ThemStyle`.

### 2.6 Đơn vị đo

Mặc định `ReportUnit.HundredthsOfAnInch` (1/100 inch). A4 dọc rộng ≈ 827, ngang ≈ 1169. Vùng in = `PageWidth - Margins.Left - Margins.Right` (`ReportKit.RongTrang`). **Control vượt vùng in → trang trắng xen kẽ khi xuất PDF** (xem Tầng 9).

---

## TẦNG 3 · KẾT ĐAN — Nguồn dữ liệu

### 3.1 Bảng chọn nguồn

| Nguồn | Lớp | Khi nào dùng |
|---|---|---|
| **ObjectDataSource** | `DevExpress.DataAccess.ObjectBinding.ObjectDataSource` | ✅ **Mặc định cho web**: tái dùng repository/EF/Dapper/service có sẵn, kiểm soát bảo mật & phân quyền dữ liệu trong C# |
| SqlDataSource | `DevExpress.DataAccess.Sql.SqlDataSource` | Báo cáo do người dùng cuối tự tạo trong Designer, truy vấn SQL/Stored Procedure |
| EFDataSource | `DevExpress.DataAccess.EntityFramework.EFDataSource` | Gắn thẳng DbContext (EF6/EF Core) |
| JsonDataSource | `DevExpress.DataAccess.Json.JsonDataSource` | Dữ liệu từ REST API / file JSON |
| ExcelDataSource | `DevExpress.DataAccess.Excel.ExcelDataSource` | Đọc trực tiếp xlsx/csv |
| FederationDataSource | `DevExpress.DataAccess.DataFederation.FederationDataSource` | Join dữ liệu từ nhiều nguồn khác nhau (SQL + JSON + Excel) |
| List/DataTable gán trực tiếp | `report.DataSource = list` | Nhanh gọn khi chỉ xuất file từ code (**không** lưu vào .repx được) |

### 3.2 Chiêu: ObjectDataSource có tham số — lọc tại nguồn

```csharp
[DataObject, DisplayName("Dữ liệu mẫu Bí Kíp")]
public class DuLieuMau
{
    [DataObjectMethod(DataObjectMethodType.Select)]
    public List<HopDong> LayHopDong(string maChiNhanh, DateTime tuNgay, DateTime denNgay) { ... }
}

var ods = new ObjectDataSource {
    DataSource = typeof(DuLieuMau),
    DataMember = nameof(DuLieuMau.LayHopDong),
    Constructor = new ObjectConstructorInfo()      // lớp có constructor rỗng
};
// Nối tham số HÀM ← tham số BÁO CÁO bằng Expression
ods.Parameters.Add(new Parameter("maChiNhanh", typeof(Expression), new Expression("?pChiNhanh")));
```

> **Tâm pháp:** *Lọc ở nguồn, không lọc ở báo cáo.* `report.FilterString = "[MaChiNhanh] = ?pChiNhanh"` vẫn chạy nhưng kéo **toàn bộ bảng** lên RAM rồi mới lọc. Với 1 triệu dòng → sập server.

**Dependency Injection trong ObjectDataSource:** nếu lớp dữ liệu cần `DbContext`/service từ DI, triển khai `IObjectDataSourceInjector` (đăng ký qua `ConfigureReportingServices`) hoặc dùng mẫu "constructor rỗng + `IServiceProvider` tĩnh". Cách gọn nhất: lớp dữ liệu nhận `IServiceProvider` qua một factory được đăng ký khi khởi động — tham khảo tài liệu *"Register Services in the Document Viewer / ObjectDataSource with Dependency Injection"* của DevExpress cho đúng phiên bản bạn dùng.

### 3.3 Chiêu: SqlDataSource bằng code

```csharp
var sql = new SqlDataSource("BiKiepDb");                // tên trong ConnectionStrings
var q = new CustomSqlQuery("HopDong", @"
    SELECT so_hopdong, ngay_ky, ma_chinhanh, phi_baohiem
    FROM bh_hopdongbaohiem_g
    WHERE ma_chinhanh = @ma AND ngay_ky BETWEEN @tu AND @den");
q.Parameters.Add(new QueryParameter("ma",  typeof(Expression), new Expression("?pChiNhanh")));
q.Parameters.Add(new QueryParameter("tu",  typeof(Expression), new Expression("?pTuNgay")));
q.Parameters.Add(new QueryParameter("den", typeof(Expression), new Expression("?pDenNgay")));
sql.Queries.Add(q);
sql.RebuildResultSchema();
report.DataSource = sql; report.DataMember = "HopDong";
```

* Chuỗi kết nối dạng `XpoProvider=MSSqlServer;Data Source=...` (xem `appsettings.json`).
* Ưu tiên `SelectQuery` (dựng bằng `SelectQueryFluentBuilder`) hoặc **Stored Procedure** (`StoredProcQuery`) hơn `CustomSqlQuery`. Custom SQL bị chặn mặc định trong Designer vì lý do bảo mật (Tầng 9).

### 3.4 Chiêu: JSON từ API

```csharp
var json = new JsonDataSource {
    JsonSource = new UriJsonSource(new Uri("https://api.noibo.vn/hopdong?nam=2026"))
};
json.Fill();
```
Cần header xác thực → tạo `UriJsonSource` với `HeaderParameters`, hoặc tự gọi `HttpClient` rồi dùng `CustomJsonSource(jsonString)`.

### 3.5 Kết nối với EF6 có sẵn trong repo

Repo đã có `WEB_Database/Database/Model.Context.cs` (EF6, .NET Framework). Đối với ASP.NET Core:
1. Tách entity/DbContext sang thư viện `netstandard2.1`/`net8.0` dùng **EF6.4+** hoặc chuyển sang **EF Core**.
2. Viết lớp `BaoCaoRepository` trả `List<Dto>` → dùng ObjectDataSource như 3.2. **Không** trả `IQueryable` chưa materialize ra báo cáo nếu context bị dispose sớm.

---

## TẦNG 4 · NGUYÊN ANH — Tham số, nhóm, tổng, master-detail

### 4.1 Tham số

```csharp
var p = new Parameter { Name = "pChiNhanh", Description = "Chi nhánh", Type = typeof(string), Value = "*" };
var lookup = new StaticListLookUpSettings();
lookup.LookUpValues.Add(new LookUpValue("*",  "— Tất cả —"));
lookup.LookUpValues.Add(new LookUpValue("HN", "Hà Nội"));
p.ValueSourceSettings = lookup;
report.Parameters.Add(p);
```

| Loại | Cách làm |
|---|---|
| Danh sách cố định | `StaticListLookUpSettings` |
| Danh sách từ DB | `DynamicListLookUpSettings { DataSource, DataMember, ValueMember, DisplayMember }` |
| **Tham số phụ thuộc** (Tỉnh → Huyện) | `DynamicListLookUpSettings.FilterString = "[MaTinh] = ?pTinh"` |
| Chọn nhiều | `p.MultiValue = true` → lọc: `[MaChiNhanh] In (?pChiNhanh)`; tham số SQL truyền dạng mảng |
| Khoảng ngày | `p.ValueSourceSettings = new RangeParametersSettings()` hoặc 2 tham số Từ/Đến |
| Mặc định động | `p.ExpressionBindings.Add(new BasicExpressionBinding("Value", "AddDays(Today(), -30)"))` |
| Ẩn khỏi panel | `p.Visible = false` (truyền từ code/URL) |
| Không hỏi tham số | `report.RequestParameters = false` |
| Cho phép rỗng | `p.AllowNull = true` |

**Tham số bool điều khiển giao diện** (R02): `band.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Visible", "?pHienChiTiet"))`.

### 4.2 Nhóm & sắp xếp

```csharp
var gh = new GroupHeaderBand { RepeatEveryPage = true };       // lặp tên nhóm khi sang trang
gh.GroupFields.Add(new GroupField("TenChiNhanh"));
detail.SortFields.Add(new GroupField("NgayKy", XRColumnSortOrder.Ascending));
```
* Nhiều cấp nhóm: thêm nhiều `GroupHeaderBand`, `Level` nhỏ = nhóm ngoài.
* `GroupUnion = GroupUnion.WithFirstDetail` để tiêu đề nhóm không mồ côi cuối trang.
* `KeepTogether = true` trên band để không bị cắt ngang.
* `PageBreak = PageBreak.BeforeBand` trên GroupHeader → mỗi chi nhánh một trang. Kết hợp `PageInfo` + `ResetPageNumber` để đánh số trang riêng từng nhóm.

### 4.3 Tổng hợp (Summary)

Cú pháp hiện đại: **summary nằm trong biểu thức**, `XRSummary` chỉ quy định phạm vi:

```csharp
cell.Summary = new XRSummary { Running = SummaryRunning.Group };   // None | Group | Page | Report
cell.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "sumSum([PhiBaoHiem])"));
```

| Hàm | Ý nghĩa |
|---|---|
| `sumSum`, `sumAvg`, `sumMin`, `sumMax`, `sumCount` | Tổng, TB, nhỏ nhất, lớn nhất, đếm |
| `sumDCount`, `sumDSum` | Đếm/tổng giá trị **khác nhau** |
| `sumRecordNumber()` | Số thứ tự (STT) |
| `sumRunningSum([X])` | Lũy kế |
| `sumMedian`, `sumStdDev`, `sumVar`, `sumPercentage([X])` | Thống kê, tỷ trọng |

Kết hợp được: `'Cộng: ' + ToStr(sumCount([SoHD])) + ' HĐ'`, `sumSum([Thu]) - sumSum([Chi])`, `sumCount(Iif([GioiTinh]='Nữ', 1, null))`.

### 4.4 Master-Detail (R02)

```csharp
var detailReport = new DetailReportBand {
    DataSource = ods,                        // cùng nguồn với master
    DataMember = nameof(HopDong.KyThuPhi)    // collection lồng hoặc tên Relation (SQL)
};
detailReport.Bands.Add(new DetailBand { ... });
report.Bands.Add(detailReport);
```
* SQL: tạo `MasterDetailInfo` giữa 2 query rồi `DataMember = "HopDong.HopDongKyPhi"` (tên relation).
* Detail cấp 2, 3: lồng `DetailReportBand` trong `DetailReportBand`.

### 4.5 Subreport

```csharp
var sub = new XRSubreport { ReportSourceUrl = "R05_ThongTinKhachHang", BoundsF = ... };
sub.ParameterBindings.Add(new ParameterBinding("pMaKH", null, "MaKH"));   // truyền MaKH của dòng hiện tại
```
Dùng khi phần con là báo cáo độc lập dùng lại được nhiều nơi. Nhược điểm: chạy truy vấn riêng cho **mỗi dòng** → N+1 query. Ưu tiên DetailReportBand nếu được.

---

## TẦNG 5 · HÓA THẦN — Biểu thức là tất cả

### 5.1 Tâm pháp tối thượng: *Biểu thức thay sự kiện*

Code sự kiện C# (`BeforePrint += ...`) **không được lưu vào .repx** → mở báo cáo trong Web Designer là mất logic. Hãy dùng **Expression Binding** cho mọi thứ: Text, Visible, ForeColor, BackColor, Font.Bold, ImageSource...

```csharp
cell.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "ForeColor",
    "Iif([ConLai] > 0, 'Firebrick', 'ForestGreen')"));
cell.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Font.Bold", "[PhiBaoHiem] > 30000000"));
band.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Visible", "?pHienChiTiet"));
```

### 5.2 Bảng tra hàm biểu thức

| Nhóm | Hàm thường dùng |
|---|---|
| Logic | `Iif(đk, a, b)` (nhiều nhánh: `Iif(đk1, a, đk2, b, c)`), `IsNull(x, macDinh)`, `IsNullOrEmpty`, `In`, `Between` |
| Chuỗi | `Concat`, `+`, `Substring`, `Len`, `Upper`, `Lower`, `Trim`, `Replace`, `PadLeft`, `Contains`, `StartsWith`, `ToStr`, `FormatString('{0:#,##0}', x)` |
| Ngày | `Today()`, `Now()`, `AddDays/AddMonths/AddYears`, `GetYear/GetMonth/GetDay`, `DateDiffDay(a,b)`, `LocalDateTimeThisMonth()`, `GetDate(x)` |
| Số | `Round(x, 0)`, `Floor`, `Ceiling`, `Abs`, `Max`, `Min`, `ToDecimal`, `ToInt` |
| Tham số | `?TenThamSo` |
| Collection lồng | `[KyThuPhi][[DaThu] = True].Sum([SoTien])`, `[KyThuPhi][].Count()`, `.Max()`, `.Exists()` |
| Toàn cục | `[Arguments.TenThamSo]` (trong nguồn), `[ReportItems.xrLabel1.Text]` |

**Định dạng chuẩn Việt** (khi culture là `vi-VN`, xem `Program.cs`):

| Format | Kết quả |
|---|---|
| `{0:#,##0}` | 1.250.000 |
| `{0:#,##0.00}` | 1.250.000,50 |
| `{0:dd/MM/yyyy}` | 05/03/2026 |
| `{0:P1}` | 12,5% |
| `{0:#,##0;(#,##0);-}` | số âm trong ngoặc, 0 thành “-” (chuẩn kế toán) |

### 5.3 Calculated Field

```csharp
report.CalculatedFields.Add(new CalculatedField {
    Name = "ConLai", FieldType = FieldType.Decimal,
    Expression = "[PhiBaoHiem] - [DaThuTien]"        // tham chiếu được calculated field khác
});
```
Dùng như cột thật: hiển thị, nhóm, sắp xếp, summary. Lưu vào .repx, sửa được trong Designer.

### 5.4 Tuyệt kỹ: hàm tự chế `DocSoThanhChu`

Chứng từ Việt Nam luôn cần *"Viết bằng chữ"*. Ta luyện một hàm dùng được ngay trong Expression Editor:

```csharp
public class DocSoThanhChuFunction : ICustomFunctionOperatorBrowsable
{
    public string Name => "DocSoThanhChu";
    public object Evaluate(params object[] o) => DocSoTien.Doc(Convert.ToDecimal(o[0]));
    public Type ResultType(params Type[] _) => typeof(string);
    public FunctionCategory Category => FunctionCategory.Text;
    public string Description => "Đọc số tiền thành chữ tiếng Việt";
    // MinOperandCount, MaxOperandCount, IsValidOperandCount, IsValidOperandType ...
}
// Program.cs
CustomFunctions.Register(new DocSoThanhChuFunction());
```
Dùng: `'Viết bằng chữ: ' + DocSoThanhChu([SoTien])` → *“Viết bằng chữ: Một triệu hai trăm năm mươi nghìn đồng”*.

Thuật toán (`Services/DocSoTien.cs`) xử lý đủ: *mười/mươi, mốt, lăm, linh, không trăm*, nhóm *nghìn/triệu/tỷ* lồng nhau (`1.234.567.891.234` → “một nghìn hai trăm ba mươi bốn tỷ năm trăm sáu mươi bảy triệu…”).

Hàm tự chế cũng là chỗ để đặt: tra cứu danh mục, quy đổi tỷ giá, mã hóa/che số điện thoại `0912***678`...

### 5.5 Định dạng có điều kiện kiểu cũ (Formatting Rules)

```csharp
var rule = new FormattingRule { Name = "QuaHan", Condition = "[NgayDenHan] < Today() And Not [DaThu]" };
rule.Formatting.ForeColor = Color.Red;
report.FormattingRuleSheet.Add(rule);
cell.FormattingRules.Add(rule);
```
Vẫn hỗ trợ, nhưng Expression Binding linh hoạt hơn — dùng rule khi cùng một điều kiện áp cho nhiều control.

---

## TẦNG 6 · LUYỆN HƯ — Biểu đồ, Cross-tab và các tuyệt kỹ hiển thị

### 6.1 XRChart (R04)

```csharp
var chart = new XRChart { DataSource = ods, SeriesDataMember = "TenChiNhanh" };  // series tự sinh theo chi nhánh
chart.SeriesTemplate.ArgumentDataMember = "Thang";
chart.SeriesTemplate.ValueDataMembers.AddRange("DoanhThu");
chart.SeriesTemplate.View = new SideBySideBarSeriesView();
chart.Legend.AlignmentVertical = LegendAlignmentVertical.TopOutside;
```
* Series cố định: `new Series("Doanh thu", ViewType.Line)` rồi `chart.Series.Add(...)`.
* Chart trong GroupHeader + `chart.DataSource` = nguồn chính → mỗi nhóm một biểu đồ (lọc theo nhóm bằng `Series.FilterString`/`chart.Parameters`).
* Định dạng trục: `((XYDiagram)chart.Diagram).AxisY.Label.TextPattern = "{V:#,##0,,} tr"` (chia triệu) — chỉ truy cập `Diagram` sau khi chart đã có series/view.

### 6.2 XRCrossTab — bảng chéo (pivot)

```csharp
var ct = new XRCrossTab { DataSource = ods };
ct.RowFields.Add(new CrossTabRowField { FieldName = "TenChiNhanh" });
ct.ColumnFields.Add(new CrossTabColumnField { FieldName = "Thang" });
ct.DataFields.Add(new CrossTabDataField { FieldName = "DoanhThu" });   // mặc định Sum
ct.GenerateLayout();                                                   // tự tạo ô, tổng hàng/cột
reportHeader.Controls.Add(ct);
```
Bảng chéo tự nở theo dữ liệu (số cột không cố định), tự có Grand Total. Thay thế cho mọi kiểu "pivot bằng SQL rồi gán cột cứng". Tinh chỉnh định dạng ô trong Designer cho nhanh.

### 6.3 Mã vạch & QR (R03)

```csharp
var qr = new XRBarCode {
    Symbology = new QRCodeGenerator { CompactionMode = QRCodeCompactionMode.Byte },
    AutoModule = true, ShowText = false
};
qr.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "Text", "'PT|' + [SoPhieu] + '|' + ToStr([SoTien])"));
```
Có sẵn: Code128, EAN-13, QR, DataMatrix, PDF417, GS1... Dùng QR để in **link tra cứu hợp đồng**, **mã VietQR** chuyển khoản (chuỗi payload theo chuẩn EMVCo của NAPAS).

### 6.4 Watermark "BẢN NHÁP" / "MẬT"

```csharp
var wm = new XRWatermark { Id = "Nhap", Text = "BẢN NHÁP", TextTransparency = 200, ShowBehind = true };
report.Watermarks.Add(wm);
report.ExpressionBindings.Add(new ExpressionBinding("BeforePrint", "WatermarkId",
    "Iif([TrangThai] = 'Chưa duyệt', 'Nhap', '')"));
```
(Bộ sưu tập `Watermarks` + `WatermarkId` theo biểu thức có từ v21.x; bản cũ dùng `report.Watermark.Text`.)

### 6.5 Tuyệt kỹ khác

| Tuyệt kỹ | Cách |
|---|---|
| **Mục lục / Document Map** | `control.Bookmark = "[TenChiNhanh]"` (expression) + `ParentBookmark` → panel trái của viewer; `XRTableOfContents` in mục lục ra trang |
| **Drill-down** (bấm để mở/đóng nhóm) | `groupHeader.DrillDownControl = labelTieuDe; detail.DrillDownExpanded = false` |
| **Sắp xếp tương tác** | `cell.InteractiveSorting.TargetBand = detail; FieldName = "PhiBaoHiem"` → bấm tiêu đề cột để sort |
| **Ký số PDF** | `XRPdfSignature` + `PdfExportOptions.SignatureOptions` với chứng thư số (USB token phải qua middleware) |
| **Ghép nhiều báo cáo** | `report1.CreateDocument(); report1.ModifyDocument(x => x.AddPages(report2.Pages))` (hoặc `Pages.AddRange`) |
| **Sparkline/Gauge** | KPI mini trong từng dòng |
| **Hyperlink** | `label.NavigateUrl` (expression) → link sang báo cáo chi tiết, kèm `Target = "_blank"` |
| **Cột động theo dữ liệu** | Sinh `Cot[]` từ cấu hình/DB rồi gọi `ReportKit.BangTieuDe/BangDuLieu` — sức mạnh của báo cáo viết bằng code |

---

## TẦNG 7 · HỢP THỂ — Hợp nhất với Web

### 7.1 Web Document Viewer (`Views/Home/Viewer.cshtml`)

```cshtml
@{
    var viewer = Html.DevExpress().WebDocumentViewer("DocumentViewer")
        .Height("calc(100vh - 64px)")
        .ClientSideEvents(e => e
            .CustomizeLocalization("CongPhap.customizeLocalization")
            .CustomizeMenuActions("CongPhap.customizeViewerMenu")
            .DocumentReady("CongPhap.onDocumentReady"))
        .Bind(Model);          // chuỗi URL → ReportStorageWebExtension.GetData(url)
}
@viewer
```
`Bind()` nhận **string** (đi qua storage) hoặc **instance XtraReport** (dựng sẵn trong controller — tiện nhưng không cache/serialize lại được phía designer).

### 7.2 Report Designer (`Views/Home/Designer.cshtml`)

```cshtml
Html.DevExpress().ReportDesigner("reportDesigner")
    .DataSources(ds => ds.Add("Khách hàng", objectDataSource))   // nguồn có sẵn cho người dùng kéo thả
    .Bind(Model.ReportUrl)
```
Người dùng nghiệp vụ tự sửa câu chữ, logo, thêm cột... **không cần deploy lại**. Nút Save gọi `SetData`/`SetNewData` của storage.

### 7.3 Kho lưu báo cáo (`Services/FileReportStorage.cs`)

| Phương thức | Ai gọi | Việc |
|---|---|---|
| `GetData(url)` | Viewer, Designer | Trả layout `byte[]` |
| `GetUrls()` | Designer (Open/Save As) | Danh sách báo cáo |
| `SetData(report, url)` | Designer – Save | Lưu đè |
| `SetNewData(report, defaultUrl)` | Designer – Save As | Lưu mới, trả url |
| `IsValidUrl`, `CanSetData` | Cả hai | Kiểm tra quyền/hợp lệ |

**Tuyệt kỹ deep-link:** `GetData` tách `url = "R02_HopDongTheoChiNhanh?pChiNhanh=HN&pTuNgay=2026-03-01"` và gán sẵn tham số (nhớ `ExpressionBindings.Clear()` để giá trị mặc định động không ghi đè). Từ email, dashboard, Zalo OA... chỉ cần một link là mở đúng báo cáo, đúng bộ lọc.

**Production:** lưu vào bảng SQL:
```sql
CREATE TABLE ht_baocao_layout (
  ten        NVARCHAR(100) PRIMARY KEY,
  ten_hienthi NVARCHAR(255),
  layout     VARBINARY(MAX) NOT NULL,
  nguoisua   NVARCHAR(50), ngaysua DATETIME2 DEFAULT SYSDATETIME(),
  phienban   INT NOT NULL DEFAULT 1        -- lưu lịch sử để rollback khi người dùng sửa hỏng
);
```

### 7.4 JavaScript API (`wwwroot/js/congphap.js`)

| Sự kiện | Dùng để |
|---|---|
| `CustomizeMenuActions` | Thêm/ẩn nút toolbar (`e.Actions.push`, `e.GetById(ActionId.Print)`) |
| `CustomizeExportOptions` | Ẩn định dạng xuất (chỉ cho PDF, XLSX) |
| `CustomizeParameterEditors` | Đổi editor tham số (vd. DateBox có format dd/MM/yyyy) |
| `ParametersSubmitted`, `ParametersReset` | Kiểm tra/ghi log tham số |
| `DocumentReady` | Sau khi dựng xong (`e.PageCount`) |
| `PreviewClick` | Bắt click vào ô → mở chi tiết/drill-through |
| `CustomizeLocalization` | Việt hóa (`e.UpdateLocalization({...})` hoặc `e.LoadMessages(json)`) |

Gọi lệnh từ ngoài: `DocumentViewer.OpenReport("R02_HopDongTheoChiNhanh?pChiNhanh=DN")`, `.ExportTo("pdf")`, `.Print()`, `.GetParametersModel()`.

**Việt hóa đầy đủ:** tải file JSON ngôn ngữ `vi` từ *DevExpress Localization Service* (localization.devexpress.com) cho `analytics-core` + `reporting`, đặt trong `wwwroot/localization/` rồi trong `customizeLocalization` gọi `e.LoadMessages($.get("/localization/dx-analytics-core.vi.json"))` (cũng làm với file reporting).

### 7.5 Blazor (dự án chính `BiKiep_VoLam` là Blazor Server)

Hai con đường:
1. **Native Blazor Viewer** – gói `DevExpress.Blazor.Reporting.Viewer`:
   ```csharp
   builder.Services.AddDevExpressServerSideBlazorReportViewer();
   ```
   ```razor
   @using DevExpress.Blazor.Reporting
   <DxReportViewer @ref="viewer" Report="@report" />
   @code { XtraReport report = new R02_HopDongTheoChiNhanh(); DxReportViewer viewer; }
   ```
   Nhẹ, thuần Blazor, không cần npm. Chỉ có viewer.
2. **JS-based** – gói `DevExpress.Blazor.Reporting.JSBasedControls`: `<DxDocumentViewer ReportName="..."/>`, `<DxReportDesigner ReportName="..."/>` — đủ cả Designer, dùng chung 3 controller + storage như Tầng 1/7.

Lớp `Reports/*`, `Services/*`, `Data/*` của dự án mẫu **dùng lại nguyên vẹn** cho Blazor — đó là lý do tách báo cáo khỏi tầng giao diện.

Angular / React / Vue: dùng npm `devexpress-reporting-angular`, `devexpress-reporting-react`..., server vẫn là ASP.NET Core ở trên (bật CORS cho các route `DXXRDV/DXXRD/DXXQB`).

---

## TẦNG 8 · ĐẠI THỪA — Xuất file, hiệu năng, triển khai

### 8.1 Xuất file không cần viewer (`ReportExportService`)

```
GET /api/baocao/R02_HopDongTheoChiNhanh/pdf?pChiNhanh=HN&pTuNgay=2026-01-01
GET /api/baocao/R03_PhieuThu/pdf?pSoPhieu=PT2026-0001
GET /api/baocao/R01_DanhSachKhachHang/xlsx
```

```csharp
using var report = storage.TaiBaoCao(ten);
FileReportStorage.GanThamSo(report, thamSo);
report.CreateDocument();
report.ExportToXlsx(ms, new XlsxExportOptions { ExportMode = XlsxExportMode.SingleFile, TextExportMode = TextExportMode.Value });
```

| Tùy chọn | Ý nghĩa |
|---|---|
| `XlsxExportMode.SingleFile` | Gộp mọi trang thành 1 sheet liền (kế toán thích) |
| `TextExportMode.Value` | Xuất **số là số** (Excel tính SUM được), không phải chuỗi đã format |
| `PdfExportOptions.PdfACompatibility` | PDF/A lưu trữ lâu dài |
| `XlsxExportOptions.RawDataMode = true` | Xuất dữ liệu thô, bỏ layout — cho file Excel cực lớn |

**Ứng dụng:** gửi báo cáo định kỳ qua email bằng `BackgroundService`/Hangfire/Quartz; đính kèm vào Zalo OA (repo đã có `Pages/Zalo_api`); lưu PDF hóa đơn vào kho tài liệu.

### 8.2 Hiệu năng — 10 yếu quyết

1. **Lọc tại nguồn** (tham số hàm/SQL), không dùng `FilterString` cho dữ liệu lớn.
2. **Chỉ SELECT cột cần** — DTO gọn, không trả entity đầy đủ navigation.
3. **Tránh subreport trong Detail** (N+1). Dùng DetailReportBand / join sẵn.
4. `UseCachedReportSourceBuilder()` cho viewer; với web farm/nhiều instance dùng **storage dùng chung** (`UseFileDocumentStorage`, `UseFileExportedDocumentStorage`, `UseFileReportStorage` trỏ thư mục mạng, hoặc tự cài storage trên Redis/DB) + sticky session.
5. Giới hạn số báo cáo dựng đồng thời (`SemaphoreSlim` trong `ReportExportService`) — mỗi báo cáo lớn ăn hàng trăm MB.
6. `XRRichText`, ảnh lớn, chart phức tạp → rất nặng; resize ảnh trước, cache logo.
7. Báo cáo > 10.000 trang: cân nhắc xuất **CSV/XLSX data-aware** thay vì PDF, hoặc tách theo kỳ.
8. `CanGrow`/`CanShrink` hợp lý; tránh `KeepTogether` trên band quá cao (gây trang trống).
9. Dispose report (`using var report = ...`) khi tự tạo trong code.
10. Đặt thời hạn sống cho tài liệu đã dựng: `CacheCleanerSettings`/`StorageCleanerSettings` (DI) — tránh tràn RAM/ổ đĩa.

### 8.3 Linux / Docker

```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0
RUN apt-get update && apt-get install -y --no-install-recommends \
        libfontconfig1 fontconfig fonts-dejavu fonts-liberation \
    && rm -rf /var/lib/apt/lists/*
# Font Times New Roman/Arial để hiển thị tiếng Việt giống Windows:
COPY fonts/*.ttf /usr/share/fonts/truetype/custom/
RUN fc-cache -f
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false
WORKDIR /app
COPY publish/ .
ENTRYPOINT ["dotnet", "Report_CongPhap.dll"]
```
* Gói **`DevExpress.Drawing.Skia`** bắt buộc trên Linux (thay GDI+/libgdiplus).
* **Chữ Việt vỡ/ô vuông** = thiếu font. Hoặc nạp font ngay từ app: `DXFontRepository.Instance.AddFont("fonts/times.ttf")` khi khởi động — báo cáo hiển thị giống hệt mọi môi trường.
* `InvariantGlobalization=true` (mặc định ở một số image Alpine) làm `vi-VN` mất hiệu lực → số in thành `1,200,000`.
* Publish từ Windows cho Linux: thêm `DevExpress.Drawing.Skia` **không điều kiện** hoặc `dotnet publish -r linux-x64` trên máy/CI Linux.

---

## TẦNG 9 · ĐỘ KIẾP — Bảo mật & bắt bệnh

### 9.1 Thiên kiếp bảo mật

| Kiếp nạn | Hóa giải |
|---|---|
| Ai cũng mở được `/DXXRD` sửa báo cáo | `[Authorize(Roles = "BaoCao.ThietKe")]` lên `CustomReportDesignerController`, `CustomQueryBuilderController`; `[Authorize]` lên viewer controller; tắt Designer ở production bằng cấu hình (`CongPhap:ChoPhepDesigner`) |
| **Path traversal** trong storage (`url = "../../appsettings"`) | Whitelist tên bằng regex `^[A-Za-z0-9_\-]+$` (đã làm trong `FileReportStorage`) |
| .repx độc hại tạo kiểu .NET tùy ý khi deserialize | Chỉ `DeserializationSettings.RegisterTrustedClass` các kiểu dữ liệu của bạn; không nạp .repx từ nguồn không tin cậy |
| Người dùng gõ SQL tùy ý trong Designer | Mặc định Custom SQL bị chặn — **đừng bật** (`ConfigureReportDesigner(d => d.EnableCustomSql())`) trừ khi tài khoản DB chỉ có quyền đọc view cho phép |
| Người dùng sửa tham số để xem dữ liệu chi nhánh khác | **Phân quyền ở tầng dữ liệu**: hàm `LayHopDong` tự lấy chi nhánh của user hiện tại (qua `IHttpContextAccessor`) và giao với tham số; không tin giá trị client gửi lên |
| Lộ chi tiết lỗi/connection string | Không gọi `UseDevelopmentMode()` ở production; connection string để trong secret/biến môi trường |
| Báo cáo khổng lồ làm DoS server | Giới hạn khoảng ngày tối đa trong hàm dữ liệu, `SemaphoreSlim`, timeout `CancellationToken` |

### 9.2 Tẩu hỏa nhập ma — bảng bắt bệnh

| Triệu chứng | Nguyên nhân | Chữa |
|---|---|---|
| Viewer trắng, console báo `dx is not defined` / `DevExpress.Reporting is undefined` | Thiếu bundle hoặc sai thứ tự script | Nạp thirdparty → viewer → designer trong `<head>`; kiểm tra `wwwroot/js/*.bundle.js` có được sinh ra (npm install + build) |
| Lỗi JS lạ, giao diện vỡ sau nâng cấp | **Lệch phiên bản** npm vs NuGet | Đồng bộ `DevExpressVersion` và `package.json`, xóa `node_modules` + cache trình duyệt |
| `404 /DXXRDV` hoặc `/DXXRD` | Thiếu 3 controller kế thừa | Thêm `Controllers/ReportingControllers.cs` |
| “The report 'X' was not found” | `GetData` không tìm thấy url | Kiểm tra tên, `IsValidUrl`, file trong `ReportsStore` |
| “Type ... is not trusted / Unsafe type” khi mở báo cáo | ObjectDataSource trỏ kiểu chưa đăng ký | `DeserializationSettings.RegisterTrustedClass(typeof(...))` |
| Xuất PDF thừa **trang trắng xen kẽ** | Control vượt vùng in (rộng hơn `PageWidth - Margins`) | Dùng `ReportKit.RongTrang`; trong Designer bật cảnh báo *“controls outside printable area”* |
| Chữ Việt thành `□□□` hoặc lỗi dấu (Linux) | Thiếu font | Cài font / `DXFontRepository.AddFont` |
| Số hiển thị `1,200,000` thay vì `1.200.000` | Culture server là en-US/Invariant | `CultureInfo.DefaultThreadCurrentCulture = vi-VN` (đã có trong `Program.cs`) |
| Summary ra 0 hoặc sai | Thiếu `Summary.Running` hoặc đặt sai band | Đặt `XRSummary { Running = Group/Report }`; summary nhóm phải nằm trong GroupHeader/Footer |
| STT không reset theo nhóm | `Running = Report` | Đổi `Running = Group` |
| Logic biến mất sau khi sửa trong Designer | Dùng event C# (`BeforePrint +=`) | Chuyển sang Expression Binding (Tầng 5) |
| Tham số truyền qua URL không có tác dụng | Biểu thức mặc định của tham số ghi đè | `p.ExpressionBindings.Clear()` trước khi gán `Value` |
| Excel xuất ra toàn ô bị merge | Control không thẳng cột | Dùng **XRTable**, cột thẳng hàng giữa các band; `XlsxExportMode.SingleFile` |
| Excel không SUM được | Xuất số dưới dạng text | `TextExportMode.Value` |
| Viewer chậm với dữ liệu lớn | Kéo cả bảng rồi lọc, subreport trong Detail | Tầng 8.2 |
| `OutOfMemoryException` khi nhiều người xuất cùng lúc | Không giới hạn đồng thời, không dispose | `SemaphoreSlim`, `using`, giới hạn khoảng ngày |
| Trial banner dù đã mua | Chưa chạy license tool / `licenses.licx` / thiếu key trên máy build CI | Đăng ký license trên máy build theo hướng dẫn của DevExpress cho phiên bản đang dùng |

### 9.3 Checklist trước khi xuất sơn (production)

- [ ] Phiên bản NuGet = npm, đã build trên môi trường giống production (Linux?)
- [ ] `UseDevelopmentMode()` chỉ bật ở Development
- [ ] `[Authorize]` trên 3 controller reporting và API export
- [ ] Designer tắt hoặc giới hạn role
- [ ] Storage có whitelist tên, có lịch sử phiên bản layout
- [ ] Chỉ trust đúng các kiểu dữ liệu cần thiết
- [ ] Hàm dữ liệu tự áp quyền theo user, giới hạn khoảng thời gian
- [ ] Font tiếng Việt có mặt trên server; culture `vi-VN`
- [ ] Đã thử xuất PDF/XLSX với tập dữ liệu lớn nhất dự kiến (đo RAM, thời gian)
- [ ] Log lỗi reporting (`ILogger`, category `DevExpress`) được thu thập
- [ ] Không commit NuGet feed key / connection string thật

---

## PHỤ LỤC A · Lộ trình luyện công 30 ngày

| Tuần | Mục tiêu | Bài tập trên dự án mẫu |
|---|---|---|
| 1 (Tầng 1–2) | Chạy được dự án, hiểu band/control | Thêm cột "Địa chỉ" vào R01; đổi màu chủ đạo trong `ReportKit` |
| 2 (Tầng 3–4) | Dữ liệu & tham số | Thêm tham số `pSanPham` (multi-value) vào R02, lọc tại `LayHopDong`; viết R05 dùng SqlDataSource đọc bảng thật `bh_hopdongbaohiem_g` |
| 3 (Tầng 5–6) | Biểu thức & hiển thị | Tô nền vàng HĐ phí > 40 triệu; thêm Cross-tab chi nhánh × sản phẩm; thêm VietQR vào phiếu thu |
| 4 (Tầng 7–9) | Web, hiệu năng, bảo mật | Chuyển `FileReportStorage` sang SQL; thêm `[Authorize]`; build Docker chạy trên Linux có font Việt; gửi PDF R02 qua email mỗi sáng thứ Hai |

## PHỤ LỤC B · Mẫu "khẩu quyết" hay dùng

```text
STT theo nhóm ............ sumRecordNumber()                       [Running=Group]
Lũy kế ................... sumRunningSum([SoTien])                 [Running=Report]
Tỷ trọng trong nhóm ...... sumPercentage([SoTien])                 [Running=Group]
Đếm có điều kiện ......... sumCount(Iif([DaThu], 1, null))
Tổng con lồng ............ [KyThuPhi][[DaThu]].Sum([SoTien])
Tuổi ...................... DateDiffYear([NgaySinh], Today())
Ngày kiểu Việt ............ 'Ngày ' + FormatString('{0:dd}', [Ngay]) + ' tháng ' + FormatString('{0:MM}', [Ngay]) + ' năm ' + FormatString('{0:yyyy}', [Ngay])
Che số điện thoại ......... Substring([DienThoai], 0, 4) + '***' + Substring([DienThoai], Len([DienThoai]) - 3)
Rỗng thì gạch ............. Iif(IsNullOrEmpty([GhiChu]), '-', [GhiChu])
Chẵn/lẻ trang ............. [PageIndex] % 2 = 0   (dùng trong PageHeader/Footer)
Đọc số thành chữ .......... DocSoThanhChu([SoTien])
```

---

> *“Học chiêu dễ, luyện tâm khó. Chiêu thức là API, tâm pháp là: lọc ở nguồn, biểu thức thay sự kiện, cột định nghĩa một lần, bảo mật từ tầng dữ liệu.”*
> — Hết quyển —
