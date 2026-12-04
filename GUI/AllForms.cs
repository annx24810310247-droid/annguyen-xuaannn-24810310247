using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using BUS;
using DTO;

namespace GUI
{
    // =========================================================================
    // 1. FORM CHÍNH: SƠ ĐỒ BÀN ĐỘNG + ĐẾM GIỜ + GỌI MÓN + CHUYỂN BÀN
    // =========================================================================
    public class frmMain : Form
    {
        private BanBidaBUS banBUS = new BanBidaBUS();
        private HoaDonBUS hdBUS = new HoaDonBUS();
        private MenuDichVuBUS menuBUS = new MenuDichVuBUS();

        private BanBidaDTO selectedBan = null;
        private HoaDonDTO currentHoaDon = null;
        private Dictionary<int, DateTime> dictGioBatDau = new Dictionary<int, DateTime>();

        private FlowLayoutPanel flpBanBida;
        private Timer timerClock;
        private Label lblTenBanDangChon, lblGioBatDau, lblThoiGianChoi, lblTamTinhTienGio, lblTongTienDichVu;
        private Button btnMoBan, btnThanhToan, btnChuyenBan, btnBaoTri, btnQuanLyMenu, btnThongKe;
        private ComboBox cboDichVu, cboBanChuyenDen;
        private NumericUpDown nudSoLuong;
        private Button btnThemMon, btnXoaMon;
        private DataGridView dgvChiTietHD;

        public frmMain()
        {
            SetupCustomUI();
            LoadDanhSachBan();
            LoadComboBoxMenu();
        }

        private void SetupCustomUI()
        {
            this.Text = "HỆ THỐNG QUẢN LÝ BÀN BIDA & DỊCH VỤ GIẢI TRÍ";
            this.Size = new Size(1280, 760);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 10F);

            Panel pnlTop = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.FromArgb(33, 37, 41), Padding = new Padding(10) };
            Label lblTitle = new Label { Text = "🎱 BILLIARDS CLUB MANAGER", ForeColor = Color.White, Font = new Font("Segoe UI", 14F, FontStyle.Bold), AutoSize = true, Location = new Point(15, 13) };

            btnQuanLyMenu = new Button { Text = "📋 Quản lý Menu & Kho", Size = new Size(180, 36), Location = new Point(850, 9), BackColor = Color.FromArgb(23, 162, 184), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnQuanLyMenu.Click += (s, e) => { new frmQuanLyMenu().ShowDialog(); LoadComboBoxMenu(); };

            btnThongKe = new Button { Text = "📊 Báo cáo & Thống kê", Size = new Size(180, 36), Location = new Point(1045, 9), BackColor = Color.FromArgb(255, 193, 7), ForeColor = Color.Black, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnThongKe.Click += (s, e) => { new frmStatistics().ShowDialog(); };

            pnlTop.Controls.AddRange(new Control[] { lblTitle, btnQuanLyMenu, btnThongKe });
            this.Controls.Add(pnlTop);

            GroupBox grpSoDo = new GroupBox { Text = "SƠ ĐỒ BÀN BIDA TRỰC QUAN", Location = new Point(12, 65), Size = new Size(630, 640), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            flpBanBida = new FlowLayoutPanel { Dock = DockStyle.Fill, AutoScroll = true, Padding = new Padding(10) };
            grpSoDo.Controls.Add(flpBanBida);
            this.Controls.Add(grpSoDo);

            GroupBox grpChiTiet = new GroupBox { Text = "CHI TIẾT BÀN & GỌI DỊCH VỤ", Location = new Point(655, 65), Size = new Size(595, 640), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

            lblTenBanDangChon = new Label { Text = "Chưa chọn bàn", Location = new Point(15, 30), AutoSize = true, Font = new Font("Segoe UI", 13F, FontStyle.Bold), ForeColor = Color.DarkBlue };
            lblGioBatDau = new Label { Text = "Giờ bắt đầu: --:--", Location = new Point(15, 62), AutoSize = true, Font = new Font("Segoe UI", 10F) };
            lblThoiGianChoi = new Label { Text = "Thời gian chơi: 00:00:00", Location = new Point(280, 62), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold), ForeColor = Color.Crimson };
            lblTamTinhTienGio = new Label { Text = "Tạm tính tiền giờ: 0 VNĐ", Location = new Point(15, 88), AutoSize = true, Font = new Font("Segoe UI", 10F) };

            btnMoBan = new Button { Text = "▶ Mở bàn", Location = new Point(15, 120), Size = new Size(120, 38), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnMoBan.Click += BtnMoBan_Click;

            btnThanhToan = new Button { Text = "💰 Thanh toán", Location = new Point(145, 120), Size = new Size(135, 38), BackColor = Color.FromArgb(220, 53, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThanhToan.Click += BtnThanhToan_Click;

            btnBaoTri = new Button { Text = "🔧 Bảo trì", Location = new Point(290, 120), Size = new Size(100, 38), BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnBaoTri.Click += BtnBaoTri_Click;

            cboBanChuyenDen = new ComboBox { Location = new Point(400, 125), Size = new Size(105, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 9.5F) };
            btnChuyenBan = new Button { Text = "Chuyển", Location = new Point(510, 120), Size = new Size(70, 38), BackColor = Color.RoyalBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnChuyenBan.Click += BtnChuyenBan_Click;

            Panel pnlOrder = new Panel { Location = new Point(15, 170), Size = new Size(565, 50), BackColor = Color.WhiteSmoke };
            cboDichVu = new ComboBox { Location = new Point(10, 11), Size = new Size(270, 28), DropDownStyle = ComboBoxStyle.DropDownList, Font = new Font("Segoe UI", 10F) };
            nudSoLuong = new NumericUpDown { Location = new Point(290, 11), Size = new Size(65, 28), Minimum = -50, Maximum = 100, Value = 1, Font = new Font("Segoe UI", 10F) };
            btnThemMon = new Button { Text = "+ Thêm/Cập nhật", Location = new Point(365, 9), Size = new Size(125, 32), BackColor = Color.FromArgb(0, 123, 255), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            btnThemMon.Click += BtnThemMon_Click;

            btnXoaMon = new Button { Text = "Xóa", Location = new Point(495, 9), Size = new Size(60, 32), BackColor = Color.DarkOrange, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            btnXoaMon.Click += BtnXoaMon_Click;

            pnlOrder.Controls.AddRange(new Control[] { cboDichVu, nudSoLuong, btnThemMon, btnXoaMon });

            dgvChiTietHD = new DataGridView
            {
                Location = new Point(15, 230),
                Size = new Size(565, 355),
                AutoGenerateColumns = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White,
                RowHeadersVisible = false,
                Font = new Font("Segoe UI", 9.5F)
            };
            dgvChiTietHD.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Mã DV", DataPropertyName = "MaDV", Name = "MaDV", Width = 60 });
            dgvChiTietHD.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Tên dịch vụ", DataPropertyName = "TenDV", Name = "TenDV", Width = 200 });
            dgvChiTietHD.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "SL", DataPropertyName = "SoLuong", Name = "SoLuong", Width = 60 });
            dgvChiTietHD.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Đơn giá", DataPropertyName = "DonGia", Name = "DonGia", Width = 110, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });
            dgvChiTietHD.Columns.Add(new DataGridViewTextBoxColumn { HeaderText = "Thành tiền", DataPropertyName = "ThanhTien", Name = "ThanhTien", Width = 130, DefaultCellStyle = new DataGridViewCellStyle { Format = "N0" } });

            lblTongTienDichVu = new Label { Text = "Tổng tiền dịch vụ: 0 VNĐ", Location = new Point(15, 598), AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.DarkGreen };

            grpChiTiet.Controls.AddRange(new Control[] {
                lblTenBanDangChon, lblGioBatDau, lblThoiGianChoi, lblTamTinhTienGio,
                btnMoBan, btnThanhToan, btnBaoTri, cboBanChuyenDen, btnChuyenBan,
                pnlOrder, dgvChiTietHD, lblTongTienDichVu
            });
            this.Controls.Add(grpChiTiet);

            timerClock = new Timer { Interval = 1000 };
            timerClock.Tick += TimerClock_Tick;
            timerClock.Start();
        }

        private void LoadDanhSachBan()
        {
            flpBanBida.Controls.Clear();
            dictGioBatDau.Clear();
            List<BanBidaDTO> dsBan = banBUS.GetDanhSachBan();

            cboBanChuyenDen.DataSource = dsBan.Where(b => b.TrangThai == "Trống").ToList();
            cboBanChuyenDen.DisplayMember = "TenBan";
            cboBanChuyenDen.ValueMember = "MaBan";

            foreach (var ban in dsBan)
            {
                Button btn = new Button
                {
                    Width = 140,
                    Height = 115,
                    Margin = new Padding(6),
                    Tag = ban,
                    FlatStyle = FlatStyle.Flat,
                    ForeColor = Color.White,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                btn.FlatAppearance.BorderSize = 0;

                if (ban.TrangThai == "Trống")
                {
                    btn.BackColor = ColorTranslator.FromHtml("#28A745");
                    btn.Text = $"{ban.TenBan}\n({ban.LoaiBan})\n{ban.GiaTheoGio:N0}đ/h\n[TRỐNG]";
                }
                else if (ban.TrangThai == "Đang chơi")
                {
                    btn.BackColor = ColorTranslator.FromHtml("#DC3545");
                    HoaDonDTO hd = hdBUS.GetHoaDonChuaThanhToan(ban.MaBan);
                    if (hd != null)
                    {
                        dictGioBatDau[ban.MaBan] = hd.GioBatDau;
                        TimeSpan ts = DateTime.Now - hd.GioBatDau;
                        btn.Text = $"{ban.TenBan}\n({ban.LoaiBan})\nĐANG CHƠI\n{ts:hh\\:mm\\:ss}";
                    }
                }
                else
                {
                    btn.BackColor = ColorTranslator.FromHtml("#6C757D");
                    btn.Text = $"{ban.TenBan}\n({ban.LoaiBan})\n[BẢO TRÌ]";
                }

                btn.Click += BtnBan_Click;
                flpBanBida.Controls.Add(btn);
            }

            if (selectedBan != null)
            {
                selectedBan = dsBan.FirstOrDefault(b => b.MaBan == selectedBan.MaBan);
                HienThiThongTinBanDangChon();
            }
        }

        private void TimerClock_Tick(object sender, EventArgs e)
        {
            foreach (Control ctrl in flpBanBida.Controls)
            {
                if (ctrl is Button btn && btn.Tag is BanBidaDTO ban && ban.TrangThai == "Đang chơi")
                {
                    if (dictGioBatDau.ContainsKey(ban.MaBan))
                    {
                        TimeSpan ts = DateTime.Now - dictGioBatDau[ban.MaBan];
                        btn.Text = $"{ban.TenBan}\n({ban.LoaiBan})\nĐANG CHƠI\n{ts:hh\\:mm\\:ss}";
                    }
                }
            }

            if (selectedBan != null && selectedBan.TrangThai == "Đang chơi" && currentHoaDon != null)
            {
                TimeSpan ts = DateTime.Now - currentHoaDon.GioBatDau;
                lblThoiGianChoi.Text = $"Thời gian chơi: {ts:hh\\:mm\\:ss}";
                decimal tamTinh = hdBUS.TinhTienGioChoi(currentHoaDon.GioBatDau, DateTime.Now, selectedBan.GiaTheoGio, out double soGio, out _);
                lblTamTinhTienGio.Text = $"Tạm tính tiền giờ ({soGio}h): {tamTinh:N0} VNĐ";
            }
        }

        private void BtnBan_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            selectedBan = btn.Tag as BanBidaDTO;
            HienThiThongTinBanDangChon();
        }

        private void HienThiThongTinBanDangChon()
        {
            if (selectedBan == null) return;

            lblTenBanDangChon.Text = $"{selectedBan.TenBan} - {selectedBan.LoaiBan} ({selectedBan.GiaTheoGio:N0}đ/giờ)";

            if (selectedBan.TrangThai == "Trống")
            {
                currentHoaDon = null;
                lblGioBatDau.Text = "Giờ bắt đầu: Chưa mở bàn";
                lblThoiGianChoi.Text = "Thời gian chơi: 00:00:00";
                lblTamTinhTienGio.Text = "Tạm tính tiền giờ: 0 VNĐ";
                lblTongTienDichVu.Text = "Tổng tiền dịch vụ: 0 VNĐ";
                dgvChiTietHD.DataSource = null;

                btnMoBan.Enabled = true;
                btnThanhToan.Enabled = false;
                btnChuyenBan.Enabled = false;
                btnThemMon.Enabled = false;
                btnXoaMon.Enabled = false;
                btnBaoTri.Enabled = true;
                btnBaoTri.Text = "🔧 Bảo trì";
            }
            else if (selectedBan.TrangThai == "Đang chơi")
            {
                currentHoaDon = hdBUS.GetHoaDonChuaThanhToan(selectedBan.MaBan);
                if (currentHoaDon != null)
                {
                    lblGioBatDau.Text = $"Giờ bắt đầu: {currentHoaDon.GioBatDau:HH:mm:ss dd/MM/yyyy}";
                    LoadChiTietHoaDon(currentHoaDon.MaHD);
                }

                btnMoBan.Enabled = false;
                btnThanhToan.Enabled = true;
                btnChuyenBan.Enabled = true;
                btnThemMon.Enabled = true;
                btnXoaMon.Enabled = true;
                btnBaoTri.Enabled = false;
            }
            else
            {
                currentHoaDon = null;
                lblGioBatDau.Text = "Trạng thái: ĐANG BẢO TRÌ";
                lblThoiGianChoi.Text = "";
                lblTamTinhTienGio.Text = "";
                dgvChiTietHD.DataSource = null;

                btnMoBan.Enabled = false;
                btnThanhToan.Enabled = false;
                btnChuyenBan.Enabled = false;
                btnThemMon.Enabled = false;
                btnXoaMon.Enabled = false;
                btnBaoTri.Enabled = true;
                btnBaoTri.Text = "✅ Mở lại";
            }
        }

        private void LoadComboBoxMenu()
        {
            cboDichVu.DataSource = menuBUS.GetAllMenu();
            cboDichVu.DisplayMember = "TenDV";
            cboDichVu.ValueMember = "MaDV";
        }

        private void LoadChiTietHoaDon(int maHD)
        {
            DataTable dt = hdBUS.GetChiTietHoaDon(maHD);
            dgvChiTietHD.DataSource = dt;

            decimal tongDV = 0;
            foreach (DataRow row in dt.Rows)
            {
                tongDV += Convert.ToDecimal(row["ThanhTien"]);
            }
            lblTongTienDichVu.Text = $"Tổng tiền dịch vụ: {tongDV:N0} VNĐ";
        }

        private void BtnMoBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedBan == null) return;
                if (hdBUS.MoBan(selectedBan)) LoadDanhSachBan();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnBaoTri_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedBan == null) return;
                if (banBUS.DoiTrangThaiBaoTri(selectedBan)) LoadDanhSachBan();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnChuyenBan_Click(object sender, EventArgs e)
        {
            try
            {
                if (selectedBan == null || currentHoaDon == null || cboBanChuyenDen.SelectedItem == null) return;
                BanBidaDTO banMoi = cboBanChuyenDen.SelectedItem as BanBidaDTO;

                if (MessageBox.Show($"Chuyển khách từ {selectedBan.TenBan} sang {banMoi.TenBan}?", "Xác nhận chuyển bàn", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    if (banBUS.ChuyenBan(currentHoaDon.MaHD, selectedBan, banMoi))
                    {
                        selectedBan = banMoi;
                        LoadDanhSachBan();
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void BtnThemMon_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentHoaDon == null || cboDichVu.SelectedItem == null) return;
                MenuDichVuDTO dv = cboDichVu.SelectedItem as MenuDichVuDTO;
                int soLuongThem = (int)nudSoLuong.Value;

                int soLuongDaCo = 0;
                if (dgvChiTietHD.DataSource is DataTable dt)
                {
                    DataRow existing = dt.AsEnumerable().FirstOrDefault(r => Convert.ToInt32(r["MaDV"]) == dv.MaDV);
                    if (existing != null) soLuongDaCo = Convert.ToInt32(existing["SoLuong"]);
                }

                if (hdBUS.GoiDichVu(currentHoaDon.MaHD, dv, soLuongThem, soLuongDaCo))
                {
                    LoadChiTietHoaDon(currentHoaDon.MaHD);
                    nudSoLuong.Value = 1;
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Cảnh báo tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        }

        private void BtnXoaMon_Click(object sender, EventArgs e)
        {
            if (currentHoaDon == null || dgvChiTietHD.CurrentRow == null) return;
            int maDV = Convert.ToInt32(dgvChiTietHD.CurrentRow.Cells["MaDV"].Value);
            string tenDV = dgvChiTietHD.CurrentRow.Cells["TenDV"].Value.ToString();

            if (MessageBox.Show($"Xóa '{tenDV}' khỏi hóa đơn?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                hdBUS.XoaMon(currentHoaDon.MaHD, maDV);
                LoadChiTietHoaDon(currentHoaDon.MaHD);
            }
        }

        private void BtnThanhToan_Click(object sender, EventArgs e)
        {
            if (selectedBan == null || currentHoaDon == null) return;
            DataTable dtChiTiet = hdBUS.GetChiTietHoaDon(currentHoaDon.MaHD);

            frmThanhToan frm = new frmThanhToan(selectedBan, currentHoaDon, dtChiTiet);
            if (frm.ShowDialog() == DialogResult.OK)
            {
                LoadDanhSachBan();
                LoadComboBoxMenu();
            }
        }
    }

    // =========================================================================
    // 2. FORM THANH TOÁN: XÁC NHẬN CHI TIẾT + GIẢM GIÁ + SqlTransaction
    // =========================================================================
    public class frmThanhToan : Form
    {
        private BanBidaDTO ban;
        private HoaDonDTO hoaDon;
        private DataTable dtChiTiet;
        private HoaDonBUS hdBUS = new HoaDonBUS();

        private decimal tienGioChoi = 0;
        private decimal tienDichVu = 0;
        private DateTime gioKetThuc;

        private NumericUpDown nudGiamGia;
        private Label lblTongThanhToan;

        public frmThanhToan(BanBidaDTO ban, HoaDonDTO hoaDon, DataTable dtChiTiet)
        {
            this.ban = ban;
            this.hoaDon = hoaDon;
            this.dtChiTiet = dtChiTiet;
            this.gioKetThuc = DateTime.Now;
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = $"THANH TOÁN HÓA ĐƠN - {ban.TenBan}";
            this.Size = new Size(520, 560);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Font = new Font("Segoe UI", 10F);

            tienGioChoi = hdBUS.TinhTienGioChoi(hoaDon.GioBatDau, gioKetThuc, ban.GiaTheoGio, out double soGio, out double tongPhut);
            foreach (DataRow r in dtChiTiet.Rows)
            {
                tienDichVu += Convert.ToDecimal(r["ThanhTien"]);
            }

            Label lblHeader = new Label { Text = $"HÓA ĐƠN THANH TOÁN #{hoaDon.MaHD}", Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.DarkBlue, Location = new Point(20, 15), AutoSize = true };
            Label lblInfo = new Label
            {
                Location = new Point(20, 55),
                Size = new Size(460, 115),
                Text = $"Bàn chơi: {ban.TenBan} ({ban.LoaiBan}) - Đơn giá: {ban.GiaTheoGio:N0} VNĐ/giờ\n" +
                       $"Giờ vào: {hoaDon.GioBatDau:HH:mm dd/MM/yyyy}   |   Giờ ra: {gioKetThuc:HH:mm dd/MM/yyyy}\n" +
                       $"Thời gian thực tế: {tongPhut:N0} phút  -->  Làm tròn (Block 15p): {soGio} giờ\n" +
                       $"1. Tiền giờ chơi: {tienGioChoi:N0} VNĐ\n" +
                       $"2. Tiền dịch vụ:  {tienDichVu:N0} VNĐ"
            };

            DataGridView dgv = new DataGridView
            {
                Location = new Point(20, 175),
                Size = new Size(465, 180),
                DataSource = dtChiTiet,
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            Label lblGiam = new Label { Text = "Giảm giá (VNĐ):", Location = new Point(20, 372), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            nudGiamGia = new NumericUpDown { Location = new Point(160, 370), Size = new Size(180, 28), Maximum = 10000000, Increment = 5000, ThousandsSeparator = true };
            nudGiamGia.ValueChanged += (s, e) => CapNhatTongTien();

            lblTongThanhToan = new Label { Location = new Point(20, 415), AutoSize = true, Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.Crimson };
            CapNhatTongTien();

            Button btnXacNhan = new Button { Text = "✔ XÁC NHẬN THANH TOÁN", Location = new Point(20, 460), Size = new Size(290, 42), BackColor = Color.FromArgb(40, 167, 69), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 11F, FontStyle.Bold) };
            btnXacNhan.Click += BtnXacNhan_Click;

            Button btnHuy = new Button { Text = "Hủy bỏ", Location = new Point(325, 460), Size = new Size(160, 42), BackColor = Color.Gray, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnHuy.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] { lblHeader, lblInfo, dgv, lblGiam, nudGiamGia, lblTongThanhToan, btnXacNhan, btnHuy });
        }

        private void CapNhatTongTien()
        {
            decimal tong = tienGioChoi + tienDichVu - nudGiamGia.Value;
            if (tong < 0) tong = 0;
            lblTongThanhToan.Text = $"TỔNG KHÁCH CẦN TRẢ: {tong:N0} VNĐ";
        }

        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            try
            {
                hoaDon.GioKetThuc = gioKetThuc;
                hoaDon.TienGioChoi = tienGioChoi;
                hoaDon.TienDichVu = tienDichVu;
                hoaDon.GiamGia = nudGiamGia.Value;

                if (hdBUS.ThanhToan(hoaDon))
                {
                    MessageBox.Show("Thanh toán thành công! Đã cập nhật kho hàng và trả bàn trống.", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Giao dịch thất bại (Đã Rollback dữ liệu):\n" + ex.Message, "Lỗi thanh toán", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    // =========================================================================
    // 3. FORM BÁO CÁO & THỐNG KÊ VẬN HÀNH: KPI + BIỂU ĐỒ + CẢNH BÁO KHO + CSV
    // =========================================================================
    public class frmStatistics : Form
    {
        private ThongKeBUS tkBUS = new ThongKeBUS();

        private DateTimePicker dtpTuNgay, dtpDenNgay;
        private Label lblKpiTongDT, lblKpiTienGio, lblKpiTienDV, lblKpiSoLuot;
        private DataGridView dgvDoanhThuNgay, dgvHieuSuatBan, dgvKhungGio, dgvTopDichVu, dgvCanhBaoKho;
        private Chart chartCoCau;

        public frmStatistics()
        {
            SetupUI();
            LoadAllReports();
        }

        private void SetupUI()
        {
            this.Text = "BÁO CÁO & THỐNG KÊ VẬN HÀNH KINH DOANH";
            this.Size = new Size(1320, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5F);

            Panel pnlFilter = new Panel { Dock = DockStyle.Top, Height = 55, BackColor = Color.WhiteSmoke, Padding = new Padding(15, 12, 15, 10) };
            Label lbl1 = new Label { Text = "Từ ngày:", Location = new Point(15, 16), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            dtpTuNgay = new DateTimePicker { Location = new Point(85, 13), Width = 140, Format = DateTimePickerFormat.Short, Value = DateTime.Now.AddDays(-30) };

            Label lbl2 = new Label { Text = "Đến ngày:", Location = new Point(245, 16), AutoSize = true, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            dtpDenNgay = new DateTimePicker { Location = new Point(325, 13), Width = 140, Format = DateTimePickerFormat.Short, Value = DateTime.Now };

            Button btnLoc = new Button { Text = "🔍 Xem báo cáo", Location = new Point(485, 10), Size = new Size(140, 32), BackColor = Color.FromArgb(0, 123, 255), ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 10F, FontStyle.Bold) };
            btnLoc.Click += (s, e) => LoadAllReports();

            pnlFilter.Controls.AddRange(new Control[] { lbl1, dtpTuNgay, lbl2, dtpDenNgay, btnLoc });
            this.Controls.Add(pnlFilter);

            lblKpiTongDT = CreateKpiCard("TỔNG DOANH THU", "0 VNĐ", Color.FromArgb(40, 167, 69), 15, 65);
            lblKpiTienGio = CreateKpiCard("DOANH THU TIỀN GIỜ", "0 VNĐ", Color.FromArgb(23, 162, 184), 340, 65);
            lblKpiTienDV = CreateKpiCard("DOANH THU DỊCH VỤ", "0 VNĐ", Color.FromArgb(255, 193, 7), 665, 65);
            lblKpiSoLuot = CreateKpiCard("TỔNG LƯỢT KHÁCH", "0 lượt", Color.FromArgb(111, 66, 193), 990, 65);

            TabControl tabReports = new TabControl { Location = new Point(15, 165), Size = new Size(1275, 580), Font = new Font("Segoe UI", 10F, FontStyle.Bold) };

            // TAB 1
            TabPage tab1 = new TabPage("1. Cơ cấu Doanh thu (Giờ vs. Dịch vụ)");
            dgvDoanhThuNgay = new DataGridView { Location = new Point(10, 15), Size = new Size(760, 515), ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };

            chartCoCau = new Chart { Location = new Point(785, 15), Size = new Size(470, 515) };
            ChartArea ca = new ChartArea("MainArea");
            chartCoCau.ChartAreas.Add(ca);
            chartCoCau.Legends.Add(new Legend("Legend") { Docking = Docking.Bottom });
            chartCoCau.Titles.Add("Tỷ trọng Doanh thu Tiền giờ & Dịch vụ");
            Series series = new Series("CoCau") { ChartType = SeriesChartType.Pie, IsValueShownAsLabel = true, LabelFormat = "#,##0 VNĐ" };
            chartCoCau.Series.Add(series);

            tab1.Controls.AddRange(new Control[] { dgvDoanhThuNgay, chartCoCau });

            // TAB 2
            TabPage tab2 = new TabPage("2. Hiệu suất Khai thác Bàn & Khung Giờ Vàng");
            Label lblSub1 = new Label { Text = "Hiệu suất theo từng Bàn Bida:", Location = new Point(10, 10), AutoSize = true };
            dgvHieuSuatBan = new DataGridView { Location = new Point(10, 35), Size = new Size(740, 495), ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };

            Label lblSub2 = new Label { Text = "Thống kê theo Khung Giờ Vàng:", Location = new Point(770, 10), AutoSize = true };
            dgvKhungGio = new DataGridView { Location = new Point(770, 35), Size = new Size(485, 495), ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };

            tab2.Controls.AddRange(new Control[] { lblSub1, dgvHieuSuatBan, lblSub2, dgvKhungGio });

            // TAB 3
            TabPage tab3 = new TabPage("3. Top Dịch vụ Bán chạy & Cảnh báo Tồn kho");
            Label lblTop = new Label { Text = "TOP 5 DỊCH VỤ BÁN CHẠY NHẤT:", Location = new Point(10, 12), AutoSize = true, ForeColor = Color.DarkBlue };
            dgvTopDichVu = new DataGridView { Location = new Point(10, 40), Size = new Size(600, 490), ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };

            Label lblKho = new Label { Text = "CẢNH BÁO SẮP HẾT HÀNG (Tồn kho <= 10):", Location = new Point(630, 12), AutoSize = true, ForeColor = Color.Crimson };
            Button btnExportCSV = new Button { Text = "📥 Xuất CSV Nhập hàng", Location = new Point(1060, 6), Size = new Size(195, 30), BackColor = Color.DarkGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            btnExportCSV.Click += BtnExportCSV_Click;

            dgvCanhBaoKho = new DataGridView { Location = new Point(630, 40), Size = new Size(625, 490), ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false };
            dgvCanhBaoKho.CellFormatting += DgvCanhBaoKho_CellFormatting;

            tab3.Controls.AddRange(new Control[] { lblTop, dgvTopDichVu, lblKho, btnExportCSV, dgvCanhBaoKho });

            tabReports.TabPages.AddRange(new TabPage[] { tab1, tab2, tab3 });
            this.Controls.Add(tabReports);
        }

        private Label CreateKpiCard(string title, string defaultValue, Color bgColor, int x, int y)
        {
            Panel pnl = new Panel { Location = new Point(x, y), Size = new Size(305, 85), BackColor = bgColor };
            Label lblT = new Label { Text = title, ForeColor = Color.White, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold), Location = new Point(12, 10), AutoSize = true };
            Label lblV = new Label { Text = defaultValue, ForeColor = Color.White, Font = new Font("Segoe UI", 15F, FontStyle.Bold), Location = new Point(12, 38), AutoSize = true };
            pnl.Controls.AddRange(new Control[] { lblT, lblV });
            this.Controls.Add(pnl);
            return lblV;
        }

        private void LoadAllReports()
        {
            try
            {
                DateTime tu = dtpTuNgay.Value;
                DateTime den = dtpDenNgay.Value;

                DataTable dtDT = tkBUS.GetDoanhThuTheoNgay(tu, den);
                dgvDoanhThuNgay.DataSource = dtDT;

                decimal tongDT = 0, tongGio = 0, tongDV = 0;
                int tongLuot = 0;
                foreach (DataRow r in dtDT.Rows)
                {
                    tongDT += Convert.ToDecimal(r["TongDoanhThu"]);
                    tongGio += Convert.ToDecimal(r["TongTienGio"]);
                    tongDV += Convert.ToDecimal(r["TongTienDichVu"]);
                    tongLuot += Convert.ToInt32(r["SoLuotKhach"]);
                }

                lblKpiTongDT.Text = $"{tongDT:N0} VNĐ";
                lblKpiTienGio.Text = $"{tongGio:N0} VNĐ";
                lblKpiTienDV.Text = $"{tongDV:N0} VNĐ";
                lblKpiSoLuot.Text = $"{tongLuot} hóa đơn";

                chartCoCau.Series["CoCau"].Points.Clear();
                if (tongGio > 0 || tongDV > 0)
                {
                    chartCoCau.Series["CoCau"].Points.AddXY("Tiền giờ bàn", tongGio);
                    chartCoCau.Series["CoCau"].Points.AddXY("Dịch vụ ăn uống", tongDV);
                }

                dgvHieuSuatBan.DataSource = tkBUS.GetHieuSuatBan(tu, den);
                dgvKhungGio.DataSource = tkBUS.GetKhungGioVang(tu, den);
                dgvTopDichVu.DataSource = tkBUS.GetTop5DichVu(tu, den);
                dgvCanhBaoKho.DataSource = tkBUS.GetCanhBaoTonKho();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message, "Lỗi tải báo cáo"); }
        }

        private void DgvCanhBaoKho_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvCanhBaoKho.Rows[e.RowIndex].DataBoundItem != null)
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 220, 220);
                e.CellStyle.ForeColor = Color.DarkRed;
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            }
        }

        private void BtnExportCSV_Click(object sender, EventArgs e)
        {
            if (dgvCanhBaoKho.Rows.Count == 0)
            {
                MessageBox.Show("Không có mặt hàng nào sắp hết kho để xuất!", "Thông báo");
                return;
            }

            SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV file (*.csv)|*.csv", FileName = $"DeXuatNhapHang_{DateTime.Now:yyyyMMdd}.csv" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("MaDV,TenDV,LoaiDV,DonGia,TonKhoHienTai");

                foreach (DataGridViewRow row in dgvCanhBaoKho.Rows)
                {
                    sb.AppendLine($"{row.Cells["MaDV"].Value},\"{row.Cells["TenDV"].Value}\",\"{row.Cells["LoaiDV"].Value}\",{row.Cells["DonGia"].Value},{row.Cells["TonKho"].Value}");
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                MessageBox.Show("Xuất báo cáo nhập hàng CSV thành công!", "Hoàn tất", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }

    // =========================================================================
    // 4. FORM QUẢN LÝ MENU & TỒN KHO: THÊM / SỬA / XÓA DỊCH VỤ
    // =========================================================================
    public class frmQuanLyMenu : Form
    {
        private MenuDichVuBUS menuBUS = new MenuDichVuBUS();
        private DataGridView dgvMenu;
        private TextBox txtMaDV, txtTenDV;
        private ComboBox cboLoaiDV;
        private NumericUpDown nudDonGia, nudTonKho;

        public frmQuanLyMenu()
        {
            SetupUI();
            LoadData();
        }

        private void SetupUI()
        {
            this.Text = "QUẢN LÝ MENU DỊCH VỤ & TỒN KHO";
            this.Size = new Size(850, 500);
            this.StartPosition = FormStartPosition.CenterParent;
            this.Font = new Font("Segoe UI", 10F);

            dgvMenu = new DataGridView { Location = new Point(15, 15), Size = new Size(500, 430), ReadOnly = true, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, SelectionMode = DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible = false };
            dgvMenu.CellClick += DgvMenu_CellClick;

            Panel pnlInput = new Panel { Location = new Point(530, 15), Size = new Size(290, 430), BackColor = Color.WhiteSmoke, Padding = new Padding(10) };

            txtMaDV = new TextBox { Location = new Point(15, 35), Width = 255, ReadOnly = true };
            txtTenDV = new TextBox { Location = new Point(15, 95), Width = 255 };
            cboLoaiDV = new ComboBox { Location = new Point(15, 155), Width = 255, DropDownStyle = ComboBoxStyle.DropDownList };
            cboLoaiDV.Items.AddRange(new string[] { "Đồ uống", "Đồ ăn", "Phụ kiện" });
            cboLoaiDV.SelectedIndex = 0;

            nudDonGia = new NumericUpDown { Location = new Point(15, 215), Width = 255, Maximum = 10000000, Increment = 5000, ThousandsSeparator = true };
            nudTonKho = new NumericUpDown { Location = new Point(15, 275), Width = 255, Maximum = 10000 };

            Button btnThem = new Button { Text = "Thêm mới", Location = new Point(15, 325), Size = new Size(120, 38), BackColor = Color.SeaGreen, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnThem.Click += BtnThem_Click;

            Button btnSua = new Button { Text = "Cập nhật", Location = new Point(150, 325), Size = new Size(120, 38), BackColor = Color.RoyalBlue, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnSua.Click += BtnSua_Click;

            Button btnXoa = new Button { Text = "Xóa dịch vụ", Location = new Point(15, 375), Size = new Size(255, 38), BackColor = Color.Crimson, ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            btnXoa.Click += BtnXoa_Click;

            pnlInput.Controls.AddRange(new Control[] {
                new Label { Text = "Mã DV:", Location = new Point(15, 12), AutoSize = true }, txtMaDV,
                new Label { Text = "Tên dịch vụ:", Location = new Point(15, 72), AutoSize = true }, txtTenDV,
                new Label { Text = "Loại dịch vụ:", Location = new Point(15, 132), AutoSize = true }, cboLoaiDV,
                new Label { Text = "Đơn giá (VNĐ):", Location = new Point(15, 192), AutoSize = true }, nudDonGia,
                new Label { Text = "Số lượng tồn kho:", Location = new Point(15, 252), AutoSize = true }, nudTonKho,
                btnThem, btnSua, btnXoa
            });

            this.Controls.AddRange(new Control[] { dgvMenu, pnlInput });
        }

        private void LoadData() => dgvMenu.DataSource = menuBUS.GetMenuDataTable();

        private void DgvMenu_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvMenu.CurrentRow == null) return;
            txtMaDV.Text = dgvMenu.CurrentRow.Cells["MaDV"].Value.ToString();
            txtTenDV.Text = dgvMenu.CurrentRow.Cells["TenDV"].Value.ToString();
            cboLoaiDV.SelectedItem = dgvMenu.CurrentRow.Cells["LoaiDV"].Value.ToString();
            nudDonGia.Value = Convert.ToDecimal(dgvMenu.CurrentRow.Cells["DonGia"].Value);
            nudTonKho.Value = Convert.ToInt32(dgvMenu.CurrentRow.Cells["TonKho"].Value);
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            try
            {
                MenuDichVuDTO dv = new MenuDichVuDTO { TenDV = txtTenDV.Text.Trim(), LoaiDV = cboLoaiDV.Text, DonGia = nudDonGia.Value, TonKho = (int)nudTonKho.Value };
                if (menuBUS.ThemDichVu(dv)) { LoadData(); MessageBox.Show("Thêm thành công!"); }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMaDV.Text)) return;
                MenuDichVuDTO dv = new MenuDichVuDTO { MaDV = int.Parse(txtMaDV.Text), TenDV = txtTenDV.Text.Trim(), LoaiDV = cboLoaiDV.Text, DonGia = nudDonGia.Value, TonKho = (int)nudTonKho.Value };
                if (menuBUS.CapNhatDichVu(dv)) { LoadData(); MessageBox.Show("Cập nhật thành công!"); }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txtMaDV.Text)) return;
                if (MessageBox.Show("Xóa dịch vụ này?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    if (menuBUS.XoaDichVu(int.Parse(txtMaDV.Text))) { LoadData(); }
                }
            }
            catch (Exception ex) { MessageBox.Show("Không thể xóa dịch vụ đã có trong hóa đơn lịch sử!\n" + ex.Message); }
        }
    }
}