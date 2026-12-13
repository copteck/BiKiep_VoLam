# Report_CongPhap — Dự án luyện công DevExpress Reporting (ASP.NET Core 8)

Đọc bí kíp đầy đủ: [`docs/CONG_PHAP_DEVEXPRESS_REPORT.md`](../../docs/CONG_PHAP_DEVEXPRESS_REPORT.md)

## Chạy

```bash
# 1. Thêm NuGet feed DevExpress (một lần, KHÔNG commit key)
dotnet nuget add source https://nuget.devexpress.com/<FEED_KEY>/api/v3/index.json -n DevExpress

# 2. Chạy
cd 03.WEB/Report_CongPhap
npm install
dotnet run          # https://localhost:7177
```

Đổi phiên bản DevExpress: sửa `DevExpressVersion` trong `.csproj` **và** 3 gói trong `package.json` cho trùng nhau.

## Bản đồ

| Đường dẫn | Nội dung |
|---|---|
| `/` | Mục lục chiêu thức |
| `/Home/Viewer?id=R02_HopDongTheoChiNhanh&pChiNhanh=HN` | Viewer, gán sẵn tham số qua URL |
| `/Home/Designer?id=R03_PhieuThu` | Thiết kế trên web (lưu vào `ReportsStore/*.repx`) |
| `/api/baocao/{ten}/{pdf\|xlsx\|docx\|csv}?thamSo=...` | Xuất file không cần viewer |

| Thư mục | Vai trò |
|---|---|
| `Reports/` | `ReportKit` (nội công nền) + 4 báo cáo R01–R04 viết bằng code |
| `Data/` | Model + `DuLieuMau` (ObjectDataSource, dữ liệu sinh sẵn, không cần SQL) |
| `Services/` | `FileReportStorage` (kho .repx), `ReportExportService`, hàm `DocSoThanhChu` |
| `Controllers/` | 3 controller reporting bắt buộc, Home, Export API |
| `wwwroot/js/congphap.js` | Tùy biến viewer/designer phía client |
