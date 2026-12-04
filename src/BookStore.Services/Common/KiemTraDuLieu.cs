using System.Text.RegularExpressions;

namespace BookStore.Services.Common;

/// <summary>
/// Quy tac kiem tra du lieu nhap, dung chung cho Web va Web API (ung dung quan tri)
/// de hai phia khong lech nhau. Cac mau (pattern) cung duoc gan len o nhap cua trang Web
/// de bao loi ngay tren trinh duyet; may chu van la noi kiem tra quyet dinh.
/// </summary>
public static class KiemTraDuLieu
{
    /// <summary>So di dong Viet Nam: 10 chu so, dau so 03, 05, 07, 08 hoac 09.</summary>
    public const string MauSoDiDong = "0[35789][0-9]{8}";

    /// <summary>So cua to chuc (nha cung cap, nha xuat ban): di dong, hoac so ban 11 so dau 02.</summary>
    public const string MauSoToChuc = "0([35789][0-9]{8}|2[0-9]{9})";

    /// <summary>Email dang ten@mien.xxx.</summary>
    public const string MauEmail = @"[^@\s]+@[^@\s]+\.[^@\s]{2,}";

    /// <summary>Ho ten nguoi khong chua chu so.</summary>
    public const string MauHoTen = "[^0-9]+";

    public const string LoiSoDiDong = "Số điện thoại phải là số di động Việt Nam: 10 chữ số, bắt đầu bằng 03, 05, 07, 08 hoặc 09.";
    public const string LoiSoToChuc = "Số điện thoại phải là số Việt Nam: di động 10 chữ số hoặc số bàn 11 chữ số bắt đầu bằng 02.";
    public const string LoiEmail = "Email không hợp lệ (ví dụ đúng: ten@gmail.com).";
    public const string LoiHoTen = "Họ tên không được chứa chữ số.";

    public static bool LaSoDiDong(string? s) => Khop(s, MauSoDiDong);

    public static bool LaSoToChuc(string? s) => Khop(s, MauSoToChuc);

    public static bool LaEmail(string? s) => Khop(s, MauEmail);

    public static bool LaHoTen(string? s) => Khop(s, MauHoTen);

    // Khop ca chuoi (giong thuoc tinh pattern cua HTML); bo khoang trang o hai dau.
    private static bool Khop(string? s, string mau)
        => !string.IsNullOrWhiteSpace(s) && Regex.IsMatch(s.Trim(), $@"\A(?:{mau})\z");
}
