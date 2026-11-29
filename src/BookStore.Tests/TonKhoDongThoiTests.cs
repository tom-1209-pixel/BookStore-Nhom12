using BookStore.Domain.Enums;
using BookStore.Services.Dtos;
using Microsoft.EntityFrameworkCore;

namespace BookStore.Tests;

/// <summary>
/// Ton kho bi thay doi boi mot giao dich khac sau khi dich vu da doc: viec tru / cong ton
/// phai tinh tren gia tri dang co trong CSDL (BR02, BR03, BR08), khong tren gia tri da doc.
/// </summary>
public class TonKhoDongThoiTests : CoSoKiemThu
{
    /// <summary>
    /// Doc sach vao DbContext (gia tri se cu di), roi sua ton thang trong CSDL
    /// nhu mot nguoi dung khac vua lam.
    /// </summary>
    private async Task NguoiKhacDoiTon(int maSach, int tonMoi)
    {
        _ = await Db.Sach.FirstAsync(s => s.MaSach == maSach);
        await Db.Sach.Where(s => s.MaSach == maSach)
            .ExecuteUpdateAsync(u => u.SetProperty(s => s.SoLuongTon, tonMoi));
    }

    [Fact]
    public async Task DatHang_NguoiKhacVuaMuaHet_BiTuChoiVaKhongTaoDon()
    {
        await GioHangService.ThemVaoGioAsync(MaKhachHang, MaSachA, 1);
        await GioHangService.ThemVaoGioAsync(MaKhachHang, MaSachB, 5);
        await NguoiKhacDoiTon(MaSachB, 0);

        var kq = await DonHangService.DatHangAsync(MaKhachHang, new DatHangDto
        {
            HoTenNguoiNhan = "Người Nhận",
            SoDienThoaiNhan = "0900000000",
            DiaChiGiao = "1 Đường Thử",
            HinhThucThanhToan = HinhThucThanhToan.COD
        });

        Assert.False(kq.ThanhCong);
        Assert.Contains("chỉ còn 0", kq.ThongBao);
        Assert.Equal(0, LayTonKho(MaSachB));
        Assert.Equal(10, LayTonKho(MaSachA));   // sach da tru truoc do duoc hoan tac
        Assert.Equal(0, await Db.DonHang.CountAsync());
        Assert.Equal(2, await Db.CTGioHang.CountAsync());   // gio hang con nguyen
    }

    [Fact]
    public async Task HuyDon_TonVuaThayDoi_CongThemVaoTonHienTai()
    {
        var maDon = await DatDonAsync(HinhThucThanhToan.COD, (MaSachA, 2));
        await NguoiKhacDoiTon(MaSachA, 3);

        var kq = await DonHangService.ChuyenTrangThaiAsync(maDon, TrangThaiDonHang.DaHuy, "Quản lý", MaQuanLy);

        Assert.True(kq.ThanhCong, kq.ThongBao);
        Assert.Equal(5, LayTonKho(MaSachA));   // 3 + 2
    }

    [Fact]
    public async Task HoanThanhPhieuNhap_TonVuaThayDoi_CongThemVaoTonHienTai()
    {
        var ma = (await KhoService.TaoPhieuNhapAsync(MaQuanLy, new PhieuNhapLuuDto
        {
            MaNCC = MaNhaCungCap,
            Dong = { new DongPhieuNhapDto { MaSach = MaSachA, SoLuong = 20, DonGiaNhap = 60_000m } }
        })).DuLieu;
        await NguoiKhacDoiTon(MaSachA, 3);

        var kq = await KhoService.HoanThanhPhieuNhapAsync(ma);

        Assert.True(kq.ThanhCong, kq.ThongBao);
        Assert.Equal(23, LayTonKho(MaSachA));   // 3 + 20
    }
}
