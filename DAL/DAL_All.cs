using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using DTO;

namespace DAL
{
    public class DBConnection
    {
        private static readonly string strConn = @"Data Source=.;Initial Catalog=BilliardsDB;Integrated Security=True;TrustServerCertificate=True";

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(strConn);
        }
    }

    public class BanBidaDAL
    {
        public List<BanBidaDTO> GetDanhSachBan()
        {
            List<BanBidaDTO> list = new List<BanBidaDTO>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = "SELECT MaBan, TenBan, LoaiBan, GiaTheoGio, TrangThai FROM BanBida";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new BanBidaDTO
                    {
                        MaBan = Convert.ToInt32(dr["MaBan"]),
                        TenBan = dr["TenBan"].ToString(),
                        LoaiBan = dr["LoaiBan"].ToString(),
                        GiaTheoGio = Convert.ToDecimal(dr["GiaTheoGio"]),
                        TrangThai = dr["TrangThai"].ToString()
                    });
                }
            }
            return list;
        }

        public bool UpdateTrangThaiBan(int maBan, string trangThai)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = "UPDATE BanBida SET TrangThai = @TrangThai WHERE MaBan = @MaBan";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TrangThai", trangThai);
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ChuyenBan(int maHD, int maBanCu, int maBanMoi)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    SqlCommand cmd1 = new SqlCommand("UPDATE HoaDon SET MaBan = @MaBanMoi WHERE MaHD = @MaHD", conn, tran);
                    cmd1.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                    cmd1.Parameters.AddWithValue("@MaHD", maHD);
                    cmd1.ExecuteNonQuery();

                    SqlCommand cmd2 = new SqlCommand("UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBanCu", conn, tran);
                    cmd2.Parameters.AddWithValue("@MaBanCu", maBanCu);
                    cmd2.ExecuteNonQuery();

                    SqlCommand cmd3 = new SqlCommand("UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBanMoi", conn, tran);
                    cmd3.Parameters.AddWithValue("@MaBanMoi", maBanMoi);
                    cmd3.ExecuteNonQuery();

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }
    }

    public class MenuDichVuDAL
    {
        public List<MenuDichVuDTO> GetAllMenu()
        {
            List<MenuDichVuDTO> list = new List<MenuDichVuDTO>();
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = "SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho FROM MenuDichVu";
                SqlCommand cmd = new SqlCommand(sql, conn);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    list.Add(new MenuDichVuDTO
                    {
                        MaDV = Convert.ToInt32(dr["MaDV"]),
                        TenDV = dr["TenDV"].ToString(),
                        LoaiDV = dr["LoaiDV"].ToString(),
                        DonGia = Convert.ToDecimal(dr["DonGia"]),
                        TonKho = Convert.ToInt32(dr["TonKho"])
                    });
                }
            }
            return list;
        }

        public DataTable GetMenuDataTable()
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM MenuDichVu", conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool ThemDichVu(MenuDichVuDTO dv)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = "INSERT INTO MenuDichVu (TenDV, LoaiDV, DonGia, TonKho) VALUES (@TenDV, @LoaiDV, @DonGia, @TonKho)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenDV", dv.TenDV);
                cmd.Parameters.AddWithValue("@LoaiDV", dv.LoaiDV);
                cmd.Parameters.AddWithValue("@DonGia", dv.DonGia);
                cmd.Parameters.AddWithValue("@TonKho", dv.TonKho);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CapNhatDichVu(MenuDichVuDTO dv)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = "UPDATE MenuDichVu SET TenDV=@TenDV, LoaiDV=@LoaiDV, DonGia=@DonGia, TonKho=@TonKho WHERE MaDV=@MaDV";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@TenDV", dv.TenDV);
                cmd.Parameters.AddWithValue("@LoaiDV", dv.LoaiDV);
                cmd.Parameters.AddWithValue("@DonGia", dv.DonGia);
                cmd.Parameters.AddWithValue("@TonKho", dv.TonKho);
                cmd.Parameters.AddWithValue("@MaDV", dv.MaDV);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaDichVu(int maDV)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = "DELETE FROM MenuDichVu WHERE MaDV=@MaDV";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaDV", maDV);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }

    public class HoaDonDAL
    {
        public HoaDonDTO GetHoaDonChuaThanhToan(int maBan)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = "SELECT TOP 1 * FROM HoaDon WHERE MaBan = @MaBan AND TrangThai = 0";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaBan", maBan);
                conn.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    return new HoaDonDTO
                    {
                        MaHD = Convert.ToInt32(dr["MaHD"]),
                        MaBan = Convert.ToInt32(dr["MaBan"]),
                        GioBatDau = Convert.ToDateTime(dr["GioBatDau"]),
                        TrangThai = Convert.ToBoolean(dr["TrangThai"])
                    };
                }
            }
            return null;
        }

        public bool MoBan(int maBan)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction tran = conn.BeginTransaction();
                try
                {
                    string sqlHD = "INSERT INTO HoaDon (MaBan, GioBatDau, TrangThai) VALUES (@MaBan, GETDATE(), 0)";
                    SqlCommand cmdHD = new SqlCommand(sqlHD, conn, tran);
                    cmdHD.Parameters.AddWithValue("@MaBan", maBan);
                    cmdHD.ExecuteNonQuery();

                    string sqlBan = "UPDATE BanBida SET TrangThai = N'Đang chơi' WHERE MaBan = @MaBan";
                    SqlCommand cmdBan = new SqlCommand(sqlBan, conn, tran);
                    cmdBan.Parameters.AddWithValue("@MaBan", maBan);
                    cmdBan.ExecuteNonQuery();

                    tran.Commit();
                    return true;
                }
                catch
                {
                    tran.Rollback();
                    throw;
                }
            }
        }

        public DataTable GetChiTietHoaDon_Disconnected(int maHD)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = @"SELECT ct.MaHD, ct.MaDV, dv.TenDV, dv.LoaiDV, ct.SoLuong, ct.DonGia, 
                                      (ct.SoLuong * ct.DonGia) AS ThanhTien
                               FROM ChiTietHoaDon ct
                               INNER JOIN MenuDichVu dv ON ct.MaDV = dv.MaDV
                               WHERE ct.MaHD = @MaHD";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@MaHD", maHD);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public bool ThemHoacCapNhatMon(int maHD, int maDV, int soLuongThem, decimal donGia)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                string sqlCheck = "SELECT SoLuong FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
                SqlCommand cmdCheck = new SqlCommand(sqlCheck, conn);
                cmdCheck.Parameters.AddWithValue("@MaHD", maHD);
                cmdCheck.Parameters.AddWithValue("@MaDV", maDV);
                object result = cmdCheck.ExecuteScalar();

                if (result != null)
                {
                    int soLuongMoi = Convert.ToInt32(result) + soLuongThem;
                    if (soLuongMoi <= 0)
                    {
                        SqlCommand cmdDel = new SqlCommand("DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV", conn);
                        cmdDel.Parameters.AddWithValue("@MaHD", maHD);
                        cmdDel.Parameters.AddWithValue("@MaDV", maDV);
                        return cmdDel.ExecuteNonQuery() > 0;
                    }
                    else
                    {
                        SqlCommand cmdUpd = new SqlCommand("UPDATE ChiTietHoaDon SET SoLuong = @SoLuong WHERE MaHD = @MaHD AND MaDV = @MaDV", conn);
                        cmdUpd.Parameters.AddWithValue("@SoLuong", soLuongMoi);
                        cmdUpd.Parameters.AddWithValue("@MaHD", maHD);
                        cmdUpd.Parameters.AddWithValue("@MaDV", maDV);
                        return cmdUpd.ExecuteNonQuery() > 0;
                    }
                }
                else if (soLuongThem > 0)
                {
                    SqlCommand cmdIns = new SqlCommand("INSERT INTO ChiTietHoaDon (MaHD, MaDV, SoLuong, DonGia) VALUES (@MaHD, @MaDV, @SoLuong, @DonGia)", conn);
                    cmdIns.Parameters.AddWithValue("@MaHD", maHD);
                    cmdIns.Parameters.AddWithValue("@MaDV", maDV);
                    cmdIns.Parameters.AddWithValue("@SoLuong", soLuongThem);
                    cmdIns.Parameters.AddWithValue("@DonGia", donGia);
                    return cmdIns.ExecuteNonQuery() > 0;
                }
                return false;
            }
        }

        public bool XoaMonKhoiHoaDon(int maHD, int maDV)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = "DELETE FROM ChiTietHoaDon WHERE MaHD = @MaHD AND MaDV = @MaDV";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@MaHD", maHD);
                cmd.Parameters.AddWithValue("@MaDV", maDV);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool ThanhToanHoaDon(HoaDonDTO hd)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();
                try
                {
                    string sqlUpdateHD = @"UPDATE HoaDon 
                                           SET GioKetThuc = @GioKetThuc, 
                                               TienGioChoi = @TienGioChoi, 
                                               TienDichVu = @TienDichVu, 
                                               GiamGia = @GiamGia, 
                                               TrangThai = 1 
                                           WHERE MaHD = @MaHD";
                    SqlCommand cmdHD = new SqlCommand(sqlUpdateHD, conn, transaction);
                    cmdHD.Parameters.AddWithValue("@GioKetThuc", hd.GioKetThuc);
                    cmdHD.Parameters.AddWithValue("@TienGioChoi", hd.TienGioChoi);
                    cmdHD.Parameters.AddWithValue("@TienDichVu", hd.TienDichVu);
                    cmdHD.Parameters.AddWithValue("@GiamGia", hd.GiamGia);
                    cmdHD.Parameters.AddWithValue("@MaHD", hd.MaHD);
                    cmdHD.ExecuteNonQuery();

                    string sqlGetCT = @"SELECT ct.MaDV, ct.SoLuong, dv.LoaiDV, dv.TonKho, dv.TenDV
                                        FROM ChiTietHoaDon ct
                                        INNER JOIN MenuDichVu dv ON ct.MaDV = dv.MaDV
                                        WHERE ct.MaHD = @MaHD";
                    SqlCommand cmdGetCT = new SqlCommand(sqlGetCT, conn, transaction);
                    cmdGetCT.Parameters.AddWithValue("@MaHD", hd.MaHD);

                    DataTable dtCT = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmdGetCT))
                    {
                        da.Fill(dtCT);
                    }

                    foreach (DataRow row in dtCT.Rows)
                    {
                        string loaiDV = row["LoaiDV"].ToString();
                        if (loaiDV != "Phụ kiện")
                        {
                            int maDV = Convert.ToInt32(row["MaDV"]);
                            int soLuongBan = Convert.ToInt32(row["SoLuong"]);
                            int tonKhoHienTai = Convert.ToInt32(row["TonKho"]);

                            if (tonKhoHienTai < soLuongBan)
                            {
                                throw new Exception($"Mặt hàng '{row["TenDV"]}' không đủ tồn kho (Còn: {tonKhoHienTai}, Cần: {soLuongBan})!");
                            }

                            string sqlTruKho = "UPDATE MenuDichVu SET TonKho = TonKho - @SoLuong WHERE MaDV = @MaDV";
                            SqlCommand cmdTruKho = new SqlCommand(sqlTruKho, conn, transaction);
                            cmdTruKho.Parameters.AddWithValue("@SoLuong", soLuongBan);
                            cmdTruKho.Parameters.AddWithValue("@MaDV", maDV);
                            cmdTruKho.ExecuteNonQuery();
                        }
                    }

                    string sqlResetBan = "UPDATE BanBida SET TrangThai = N'Trống' WHERE MaBan = @MaBan";
                    SqlCommand cmdResetBan = new SqlCommand(sqlResetBan, conn, transaction);
                    cmdResetBan.Parameters.AddWithValue("@MaBan", hd.MaBan);
                    cmdResetBan.ExecuteNonQuery();

                    transaction.Commit();
                    return true;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }

    public class ThongKeDAL
    {
        public DataTable GetDoanhThuTheoNgay(DateTime tuNgay, DateTime denNgay)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = @"SELECT CAST(GioKetThuc AS DATE) AS Ngay,
                                      COUNT(MaHD) AS SoLuotKhach,
                                      SUM(TienGioChoi) AS TongTienGio,
                                      SUM(TienDichVu) AS TongTienDichVu,
                                      SUM(GiamGia) AS TongGiamGia,
                                      SUM(TienGioChoi + TienDichVu - GiamGia) AS TongDoanhThu
                               FROM HoaDon
                               WHERE TrangThai = 1 AND CAST(GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                               GROUP BY CAST(GioKetThuc AS DATE)
                               ORDER BY Ngay ASC";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                da.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetHieuSuatBan(DateTime tuNgay, DateTime denNgay)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = @"SELECT b.MaBan, b.TenBan, b.LoaiBan,
                                      COUNT(h.MaHD) AS SoLuotMo,
                                      ISNULL(SUM(DATEDIFF(MINUTE, h.GioBatDau, h.GioKetThuc)) / 60.0, 0) AS TongSoGio,
                                      ISNULL(SUM(h.TienGioChoi + h.TienDichVu - h.GiamGia), 0) AS DoanhThu
                               FROM BanBida b
                               LEFT JOIN HoaDon h ON b.MaBan = h.MaBan 
                                    AND h.TrangThai = 1 
                                    AND CAST(h.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                               GROUP BY b.MaBan, b.TenBan, b.LoaiBan
                               ORDER BY DoanhThu DESC";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                da.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetKhungGioVang(DateTime tuNgay, DateTime denNgay)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = @"SELECT 
                                CASE 
                                    WHEN DATEPART(HOUR, GioBatDau) >= 8 AND DATEPART(HOUR, GioBatDau) < 12 THEN N'Sáng (08h - 12h)'
                                    WHEN DATEPART(HOUR, GioBatDau) >= 12 AND DATEPART(HOUR, GioBatDau) < 18 THEN N'Chiều (12h - 18h)'
                                    WHEN DATEPART(HOUR, GioBatDau) >= 18 AND DATEPART(HOUR, GioBatDau) <= 23 THEN N'Tối (18h - 24h)'
                                    ELSE N'Khuya (00h - 08h)'
                                END AS KhungGio,
                                COUNT(MaHD) AS SoLuotKhach,
                                SUM(TienGioChoi + TienDichVu - GiamGia) AS DoanhThu
                               FROM HoaDon
                               WHERE TrangThai = 1 AND CAST(GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                               GROUP BY 
                                CASE 
                                    WHEN DATEPART(HOUR, GioBatDau) >= 8 AND DATEPART(HOUR, GioBatDau) < 12 THEN N'Sáng (08h - 12h)'
                                    WHEN DATEPART(HOUR, GioBatDau) >= 12 AND DATEPART(HOUR, GioBatDau) < 18 THEN N'Chiều (12h - 18h)'
                                    WHEN DATEPART(HOUR, GioBatDau) >= 18 AND DATEPART(HOUR, GioBatDau) <= 23 THEN N'Tối (18h - 24h)'
                                    ELSE N'Khuya (00h - 08h)'
                                END";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                da.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetTop5DichVu(DateTime tuNgay, DateTime denNgay)
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = @"SELECT TOP 5 dv.MaDV, dv.TenDV, dv.LoaiDV,
                                      SUM(ct.SoLuong) AS TongSoLuongBan,
                                      SUM(ct.SoLuong * ct.DonGia) AS TongDoanhThu
                               FROM ChiTietHoaDon ct
                               INNER JOIN HoaDon h ON ct.MaHD = h.MaHD
                               INNER JOIN MenuDichVu dv ON ct.MaDV = dv.MaDV
                               WHERE h.TrangThai = 1 AND CAST(h.GioKetThuc AS DATE) BETWEEN @TuNgay AND @DenNgay
                               GROUP BY dv.MaDV, dv.TenDV, dv.LoaiDV
                               ORDER BY TongSoLuongBan DESC, TongDoanhThu DESC";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@TuNgay", tuNgay.Date);
                da.SelectCommand.Parameters.AddWithValue("@DenNgay", denNgay.Date);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public DataTable GetCanhBaoTonKho()
        {
            using (SqlConnection conn = DBConnection.GetConnection())
            {
                string sql = @"SELECT MaDV, TenDV, LoaiDV, DonGia, TonKho 
                               FROM MenuDichVu 
                               WHERE LoaiDV IN (N'Đồ ăn', N'Đồ uống') AND TonKho <= 10
                               ORDER BY TonKho ASC";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}