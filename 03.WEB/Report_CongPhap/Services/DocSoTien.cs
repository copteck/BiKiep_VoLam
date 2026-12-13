// =====================================================================
//  TẦNG 5 - HÓA THẦN: tự chế hàm cho Expression của báo cáo.
//  Sau khi đăng ký (Program.cs), trong Designer gõ: DocSoThanhChu([SoTien])
//  -> "Một triệu hai trăm nghìn đồng"
// =====================================================================
using System.Globalization;
using DevExpress.Data.Filtering;

namespace Report_CongPhap.Services;

/// <summary>Đọc số tiền VNĐ thành chữ theo văn phong chứng từ kế toán.</summary>
public static class DocSoTien
{
    private static readonly string[] So = { "không", "một", "hai", "ba", "bốn", "năm", "sáu", "bảy", "tám", "chín" };

    public static string Doc(decimal soTien, string donVi = "đồng")
    {
        var n = (long)Math.Round(Math.Abs(soTien), MidpointRounding.AwayFromZero);
        var chu = n == 0 ? "không" : DocSo(n, day: false);
        if (soTien < 0 && n != 0) chu = "âm " + chu;
        chu = $"{chu} {donVi}".Trim();
        return char.ToUpper(chu[0], CultureInfo.GetCultureInfo("vi-VN")) + chu[1..];
    }

    /// <param name="day">true = nhóm không đứng đầu, phải đọc đủ "không trăm", "linh".</param>
    private static string DocSo(long n, bool day)
    {
        (long chia, string ten)[] bac = { (1_000_000_000, "tỷ"), (1_000_000, "triệu"), (1_000, "nghìn") };
        foreach (var (chia, ten) in bac)
        {
            if (n < chia) continue;
            var cao = n / chia;
            var thap = n % chia;
            var s = $"{DocSo(cao, day)} {ten}";
            return thap > 0 ? $"{s} {DocSo(thap, true)}" : s;
        }
        return DocBaSo((int)n, day);
    }

    private static string DocBaSo(int n, bool day)
    {
        int tram = n / 100, chuc = n % 100 / 10, dv = n % 10;
        var w = new List<string>();

        if (day || tram > 0) { w.Add(So[tram]); w.Add("trăm"); }

        if (chuc == 0) { if (dv > 0 && (day || tram > 0)) w.Add("linh"); }
        else if (chuc == 1) w.Add("mười");
        else { w.Add(So[chuc]); w.Add("mươi"); }

        if (dv > 0)
        {
            if (dv == 1 && chuc > 1) w.Add("mốt");
            else if (dv == 5 && chuc > 0) w.Add("lăm");
            else w.Add(So[dv]);
        }
        return string.Join(' ', w);
    }
}

/// <summary>Cầu nối để Expression Engine của DevExpress gọi được DocSoTien.</summary>
public class DocSoThanhChuFunction : ICustomFunctionOperatorBrowsable
{
    public const string TenHam = "DocSoThanhChu";

    public string Name => TenHam;

    public object Evaluate(params object[] operands)
    {
        if (operands.Length == 0 || operands[0] is null || operands[0] is DBNull) return string.Empty;
        var donVi = operands.Length > 1 && operands[1] is string s ? s : "đồng";
        return DocSoTien.Doc(Convert.ToDecimal(operands[0], CultureInfo.InvariantCulture), donVi);
    }

    public Type ResultType(params Type[] operands) => typeof(string);

    public int MinOperandCount => 1;
    public int MaxOperandCount => 2;
    public bool IsValidOperandCount(int count) => count is 1 or 2;
    public bool IsValidOperandType(int operandIndex, int operandCount, Type type) => true;
    public FunctionCategory Category => FunctionCategory.Text;
    public string Description =>
        "DocSoThanhChu(SoTien [, DonVi])\r\nĐọc số tiền thành chữ tiếng Việt. Ví dụ: DocSoThanhChu([SoTien]) -> 'Một trăm nghìn đồng'";
}
