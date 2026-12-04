using System;
using System.Collections.Generic;
using System.Data;
using DAL;
using DTO;

namespace BUS
{
    public class BanBidaBUS
    {
        private BanBidaDAL dal = new BanBidaDAL();

        public List<BanBidaDTO> GetDanhSachBan() => dal.GetDanhSachBan();

        public bool ChuyenBan(int maHD, BanBidaDTO banCu, BanBidaDTO banMoi)
        {
            if (banCu.TrangThai != "Đang chơi")
                throw new Exception("Chỉ có thể chuyển từ bàn đang chơi!");
            if (banMoi.TrangThai != "Trống")
                throw new Exception("Bàn đích phải là bàn đang trống!");

            return dal.ChuyenBan(maHD, banCu.MaBan, banMoi.MaBan);
        }

        public bool DoiTrangThaiBaoTri(BanBidaDTO ban)
        {
            if (ban.TrangThai == "Đang chơi")
                throw new Exception("Không thể chuyển bàn đang có khách sang trạng thái bảo trì!");

            string trangThaiMoi = (ban.TrangThai == "Trống") ? "Bảo trì" : "Trống";
            return dal.UpdateTrangThaiBan(ban.MaBan, trangThaiMoi);
        }
    }

    public class MenuDichVuBUS
    {
        private MenuDichVuDAL dal = new MenuDichVuDAL();

        public List<MenuDichVuDTO> GetAllMenu() => dal.GetAllMenu();
        public DataTable GetMenuDataTable() => dal.GetMenuDataTable();

        public bool ThemDichVu(MenuDichVuDTO dv)
        {
            if (string.IsNullOrWhiteSpace(dv.TenDV))
                throw new Exception("Tên dịch vụ không được để trống!");
            if (dv.DonGia < 0)
                throw new Exception("Đơn giá không hợp lệ!");
            return dal.ThemDichVu(dv);
        }

        public bool CapNhatDichVu(MenuDichVuDTO dv)
        {
            if (string.IsNullOrWhiteSpace(dv.TenDV))
                throw new Exception("Tên dịch vụ không được để trống!");
            return dal.CapNhatDichVu(dv);
        }

        public bool XoaDichVu(int maDV) => dal.XoaDichVu(maDV);
    }

    public class HoaDonBUS
    {
        private HoaDonDAL dal = new HoaDonDAL();

        public HoaDonDTO GetHoaDonChuaThanhToan(int maBan) => dal.GetHoaDonChuaThanhToan(maBan);

        public bool MoBan(BanBidaDTO ban)
        {
            if (ban.TrangThai != "Trống")
                throw new Exception("Chỉ có thể mở bàn đang ở trạng thái Trống!");
            return dal.MoBan(ban.MaBan);
        }

        public DataTable GetChiTietHoaDon(int maHD) => dal.GetChiTietHoaDon_Disconnected(maHD);

        public bool GoiDichVu(int maHD, MenuDichVuDTO dv, int soLuongThem, int soLuongDaCoTrongBill)
        {
            if (soLuongThem == 0)
                throw new Exception("Số lượng thay đổi phải khác 0!");

            if (dv.LoaiDV != "Phụ kiện" && soLuongThem > 0)
            {
                int tongCanDung = soLuongDaCoTrongBill + soLuongThem;
                if (tongCanDung > dv.TonKho)
                {
                    throw new Exception($"Không đủ hàng trong kho! '{dv.TenDV}' chỉ còn {dv.TonKho} (hiện đã gọi {soLuongDaCoTrongBill}).");
                }
            }

            return dal.ThemHoacCapNhatMon(maHD, dv.MaDV, soLuongThem, dv.DonGia);
        }

        public bool XoaMon(int maHD, int maDV) => dal.XoaMonKhoiHoaDon(maHD, maDV);

        public decimal TinhTienGioChoi(DateTime gioBatDau, DateTime gioKetThuc, decimal giaTheoGio, out double soGioLamTron, out double tongPhutThucTe)
        {
            TimeSpan duration = gioKetThuc - gioBatDau;
            tongPhutThucTe = Math.Max(1, duration.TotalMinutes);

            int soBlock15Phut = (int)Math.Ceiling(tongPhutThucTe / 15.0);
            if (soBlock15Phut < 1) soBlock15Phut = 1;

            soGioLamTron = soBlock15Phut * 0.25;
            return (decimal)soGioLamTron * giaTheoGio;
        }

        public bool ThanhToan(HoaDonDTO hd)
        {
            if (hd.GiamGia < 0)
                throw new Exception("Tiền giảm giá không được âm!");
            if (hd.GiamGia > (hd.TienGioChoi + hd.TienDichVu))
                throw new Exception("Tiền giảm giá không được lớn hơn tổng hóa đơn!");

            return dal.ThanhToanHoaDon(hd);
        }
    }

    public class ThongKeBUS
    {
        private ThongKeDAL dal = new ThongKeDAL();

        public DataTable GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            if (tuNgay > denNgay)
                throw new Exception("Ngày bắt đầu không được lớn hơn ngày kết thúc!");
            return dal.GetDoanhThuTheoNgay(tuNgay, denNgay);
        }

        public DataTable GetHieuSuatBan(DateTime tuNgay, DateTime denNgay) => dal.GetHieuSuatBan(tuNgay, denNgay);
        public DataTable GetKhungGioVang(DateTime tuNgay, DateTime denNgay) => dal.GetKhungGioVang(tuNgay, denNgay);
        public DataTable GetTop5DichVu(DateTime tuNgay, DateTime denNgay) => dal.GetTop5DichVu(tuNgay, denNgay);
        public DataTable GetCanhBaoTonKho() => dal.GetCanhBaoTonKho();
    }
}