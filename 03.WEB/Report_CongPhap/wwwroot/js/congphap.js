// =====================================================================
//  TẦNG 7 - HỢP THỂ: nội công phía client (JavaScript API của Viewer/Designer)
// =====================================================================
window.CongPhap = {
    tenBaoCao: "",

    // Việt hóa một số chuỗi giao diện. Bản đầy đủ: tải file JSON tiếng Việt
    // từ DevExpress Localization Service rồi gọi e.LoadMessages(...)
    customizeLocalization: function (s, e) {
        e.UpdateLocalization({
            "Search": "Tìm kiếm",
            "Submit": "Xem báo cáo",
            "Reset": "Đặt lại",
            "Preview": "Xem trước",
            "Export To": "Xuất ra",
            "Parameters": "Tham số",
            "Document Map": "Mục lục",
            "Print": "In",
            "Print Page": "In trang này",
            "First Page": "Trang đầu",
            "Last Page": "Trang cuối",
            "Next Page": "Trang sau",
            "Previous Page": "Trang trước",
            "Zoom Out": "Thu nhỏ",
            "Zoom In": "Phóng to",
            "Save": "Lưu",
            "Save As": "Lưu thành...",
            "Open": "Mở",
            "New": "Tạo mới",
            "Exit": "Thoát"
        });
    },

    // Thêm nút "PDF qua API" + ẩn nút In trang lẻ
    customizeViewerMenu: function (s, e) {
        var printPage = e.GetById(DevExpress.Reporting.Viewer.ActionId.PrintPage);
        if (printPage) printPage.visible = false;

        e.Actions.push({
            text: "Tải PDF qua API",
            imageClassName: "cp-icon-download",
            hasSeparator: true,
            disabled: false,
            visible: true,
            clickAction: function () {
                // Gửi kèm giá trị tham số người dùng đang chọn
                var query = CongPhap.thamSoHienTai(s);
                window.open("/api/baocao/" + encodeURIComponent(CongPhap.tenBaoCao) + "/pdf" + query, "_blank");
            }
        });
    },

    customizeDesignerMenu: function (s, e) {
        // Ví dụ: ẩn lệnh "Mở báo cáo" nếu không muốn người dùng duyệt kho
        // var open = e.GetById(DevExpress.Reporting.Designer.Actions.ActionId.OpenReport);
        // if (open) open.visible = false;
    },

    onDocumentReady: function (s, e) {
        console.log("[Bí Kíp] Đã dựng xong " + e.PageCount + " trang.");
    },

    onParametersSubmitted: function (s, e) {
        console.log("[Bí Kíp] Tham số:", e.Parameters.map(function (p) { return p.path + "=" + p.value; }));
    },

    thamSoHienTai: function (s) {
        try {
            var model = s.GetParametersModel();
            var parts = [];
            Object.keys(model).forEach(function (k) {
                if (k.charAt(0) === "_") return;
                var v = typeof model[k] === "function" ? model[k]() : model[k];
                if (v === undefined || v === null || typeof v === "object" && !(v instanceof Date)) return;
                if (v instanceof Date) v = v.toISOString().substring(0, 10);
                parts.push(encodeURIComponent(k) + "=" + encodeURIComponent(v));
            });
            return parts.length ? "?" + parts.join("&") : "";
        } catch (err) {
            return "";
        }
    }
};
