// =====================================================================
//  Ba "huyệt đạo" mà client JS của DevExpress gọi về:
//    /DXXRDV  - Web Document Viewer
//    /DXXRD   - Report Designer
//    /DXXQB   - Query Builder (trong Designer)
//  Thiếu một trong ba -> lỗi 404 khi mở viewer/designer.
//  Muốn bắt đăng nhập: gắn [Authorize] lên các class này (xem Tầng 9).
// =====================================================================
using DevExpress.AspNetCore.Reporting.QueryBuilder;
using DevExpress.AspNetCore.Reporting.QueryBuilder.Native.Services;
using DevExpress.AspNetCore.Reporting.ReportDesigner;
using DevExpress.AspNetCore.Reporting.ReportDesigner.Native.Services;
using DevExpress.AspNetCore.Reporting.WebDocumentViewer;
using DevExpress.AspNetCore.Reporting.WebDocumentViewer.Native.Services;

namespace Report_CongPhap.Controllers;

public class CustomWebDocumentViewerController : WebDocumentViewerController
{
    public CustomWebDocumentViewerController(IWebDocumentViewerMvcControllerService controllerService)
        : base(controllerService) { }
}

public class CustomReportDesignerController : ReportDesignerController
{
    public CustomReportDesignerController(IReportDesignerMvcControllerService controllerService)
        : base(controllerService) { }
}

public class CustomQueryBuilderController : QueryBuilderController
{
    public CustomQueryBuilderController(IQueryBuilderMvcControllerService controllerService)
        : base(controllerService) { }
}
