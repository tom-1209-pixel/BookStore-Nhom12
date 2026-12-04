using BookStore.Domain.Enums;
using BookStore.Services.Common;
using BookStore.Services.Dtos;

namespace BookStore.Tests;

/// <summary>Kiem thu rang buoc du lieu nhap: so dien thoai, email, ho ten, gia ban.</summary>
public class KiemTraDuLieuTests : CoSoKiemThu
{
    [Theory]
    [InlineData("0901234567", true)]
    [InlineData(" 0901234567 ", true)]
    [InlineData("09012345678", false)]   // 11 so
    [InlineData("090123456", false)]     // 9 so
    [InlineData("1901234567", false)]    // khong bat dau bang 0
    [InlineData("090123456a", false)]
    [InlineData("0123456789", false)]    // dau so 01 khong con dung
    [InlineData("0201234567", false)]    // dau so 02 la so ban
    [InlineData("0351234567", true)]
    [InlineData("0561234567", true)]
    [InlineData("0701234567", true)]
    [InlineData("0861234567", true)]
    [InlineData("", false)]
    public void SoDiDong(string so, bool hopLe) => Assert.Equal(hopLe, KiemTraDuLieu.LaSoDiDong(so));

    [Theory]
    [InlineData("ten@gmail.com", true)]
    [InlineData("khach01@test.local", true)]
    [InlineData("ten@", false)]
    [InlineData("@gmail.com", false)]
    [InlineData("ten@gmail", false)]
    [InlineData("ten gmail@x.com", false)]
    public void Email_(string email, bool hopLe) => Assert.Equal(hopLe, KiemTraDuLieu.LaEmail(email));

    [Theory]
    [InlineData("Người Mới", "09112223334", "moi@test.local")]
    [InlineData("Người Mới", "abc", "moi@test.local")]
    [InlineData("Người Mới", "", "moi@test.local")]          // so dien thoai bat buoc
    [InlineData("Người Mới", "0123456789", "moi@test.local")]
    [InlineData("Người Mới", "0911222333", "moi@")]
    [InlineData("Người 2", "0911222333", "moi@test.local")]
    public async Task DangKy_DuLieuSai_KhongTaoTaiKhoan(string hoTen, string sdt, string email)
    {
        var kq = await TaiKhoanService.DangKyAsync(new DangKyDto
        {
            TenDangNhap = "nguoimoi", HoTen = hoTen, SoDienThoai = sdt, Email = email,
            MatKhau = "123456", XacNhanMatKhau = "123456"
        });

        Assert.False(kq.ThanhCong);
        Assert.DoesNotContain(Db.TaiKhoan, t => t.TenDangNhap == "nguoimoi");
    }

    [Theory]
    [InlineData("Người Nhận", "09012345678")]
    [InlineData("Người Nhận", "khong-phai-so")]
    [InlineData("12345", "0901234567")]
    public async Task DatHang_NguoiNhanSai_KhongTaoDonVaKhongTruTon(string hoTen, string sdt)
    {
        await GioHangService.ThemVaoGioAsync(MaKhachHang, MaSachA, 1);

        var kq = await DonHangService.DatHangAsync(MaKhachHang, new DatHangDto
        {
            HoTenNguoiNhan = hoTen, SoDienThoaiNhan = sdt,
            DiaChiGiao = "1 Đường A, Quận 5", HinhThucThanhToan = HinhThucThanhToan.COD
        });

        Assert.False(kq.ThanhCong);
        Assert.Empty(Db.DonHang);
        Assert.Equal(10, LayTonKho(MaSachA));
    }

    [Fact]
    public async Task SoDiaChi_SoDienThoai11So_BiTuChoi()
    {
        var kq = await TaiKhoanService.LuuDiaChiAsync(MaKhachHang, new DiaChiGiaoHangDto
        {
            HoTenNguoiNhan = "Người Nhận", SoDienThoai = "09012345678", DiaChiChiTiet = "1 Nguyen Trai",
            PhuongXa = "Phuong 1", QuanHuyen = "Quan 5", TinhThanh = "TP Ho Chi Minh"
        });

        Assert.False(kq.ThanhCong);
        Assert.Equal(KiemTraDuLieu.LoiSoDiDong, kq.ThongBao);
    }

    [Theory]
    [InlineData("02838225796", true)]    // so ban 11 so cua to chuc
    [InlineData("0901234567", true)]
    [InlineData("12345", false)]
    [InlineData("028382257961", false)]
    [InlineData("09012345678", false)]   // 11 so nhung khong phai so ban 02
    public async Task NhaCungCap_KiemTraSoDienThoai(string sdt, bool hopLe)
    {
        var kq = await DanhMucService.LuuAsync(LoaiDanhMuc.NhaCungCap,
            new DanhMucDto { Ten = "NCC mới", SoDienThoai = sdt });

        Assert.Equal(hopLe, kq.ThanhCong);
    }

    [Fact]
    public async Task ThemSach_GiaBanBangKhong_BiTuChoi()
    {
        var maLoai = Db.LoaiSach.First().MaLoaiSach;

        var kq = await SachService.ThemAsync(new SachLuuDto { TenSach = "Sách 0 đồng", MaLoaiSach = maLoai, GiaBan = 0 });

        Assert.False(kq.ThanhCong);
    }
}
