using System.Drawing;
using System.Windows.Forms;

namespace BankAtmMdiSystem.GUI
{
    partial class frmBankAtmMain
    {
        private System.ComponentModel.IContainer components = null;

        private MenuStrip menuStripMain;
        private ToolStripMenuItem mnuHeThong;
        private ToolStripMenuItem mnuDangXuat;
        private ToolStripMenuItem mnuKhoaManHinh;
        private ToolStripMenuItem mnuThoat;

        private ToolStripMenuItem mnuQuanLyAtm;
        private ToolStripMenuItem mnuDanhSachTram;
        private ToolStripMenuItem mnuDoiSoatCuoiNgay;

        private ToolStripMenuItem mnuCuaSo;
        private ToolStripMenuItem mnuXepTang;
        private ToolStripMenuItem mnuXepNgang;
        private ToolStripMenuItem mnuXepDoc;
        private ToolStripMenuItem mnuDongTatCa;

        private StatusStrip statusStripMain;
        private ToolStripStatusLabel lblGiaoDichVien;
        private ToolStripStatusLabel lblCoreBanking;
        private ToolStripStatusLabel lblTienTrinhText;
        private ToolStripProgressBar prgMainStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.IsMdiContainer = true;
            this.Text = "Hệ thống MDI Điều hành Mạng lưới Cây ATM Ngân hàng (3-Tier & Async/Await)";
            this.Size = new Size(1340, 800);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Font = new Font("Segoe UI", 9.5F);

            menuStripMain = new MenuStrip();

            // 1. Hệ thống
            mnuHeThong = new ToolStripMenuItem("Hệ thống");
            mnuDangXuat = new ToolStripMenuItem("Đăng xuất");
            mnuKhoaManHinh = new ToolStripMenuItem("Khóa màn hình");
            mnuThoat = new ToolStripMenuItem("Thoát");

            mnuDangXuat.Click += mnuDangXuat_Click;
            mnuKhoaManHinh.Click += mnuKhoaManHinh_Click;
            mnuThoat.Click += mnuThoat_Click;
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuDangXuat, mnuKhoaManHinh, new ToolStripSeparator(), mnuThoat });

            // 2. Quản lý ATM
            mnuQuanLyAtm = new ToolStripMenuItem("Quản lý ATM");
            mnuDanhSachTram = new ToolStripMenuItem("Danh sách Trạm ATM & Tồn quỹ");
            mnuDoiSoatCuoiNgay = new ToolStripMenuItem("Đối soát Giao dịch Cuối ngày");

            mnuDanhSachTram.Click += mnuDanhSachTram_Click;
            mnuDoiSoatCuoiNgay.Click += mnuDoiSoatCuoiNgay_Click;
            mnuQuanLyAtm.DropDownItems.AddRange(new ToolStripItem[] { mnuDanhSachTram, mnuDoiSoatCuoiNgay });

            // 3. Cửa sổ
            mnuCuaSo = new ToolStripMenuItem("Cửa sổ");
            mnuXepTang = new ToolStripMenuItem("Xếp tầng (Cascade)");
            mnuXepNgang = new ToolStripMenuItem("Xếp ngang (Tile Horizontal)");
            mnuXepDoc = new ToolStripMenuItem("Xếp dọc (Tile Vertical)");
            mnuDongTatCa = new ToolStripMenuItem("Đóng tất cả");

            mnuXepTang.Click += (s, e) => this.LayoutMdi(MdiLayout.Cascade);
            mnuXepNgang.Click += (s, e) => this.LayoutMdi(MdiLayout.TileHorizontal);
            mnuXepDoc.Click += (s, e) => this.LayoutMdi(MdiLayout.TileVertical);
            mnuDongTatCa.Click += mnuDongTatCa_Click;
            mnuCuaSo.DropDownItems.AddRange(new ToolStripItem[] { mnuXepTang, mnuXepNgang, mnuXepDoc, new ToolStripSeparator(), mnuDongTatCa });

            menuStripMain.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuQuanLyAtm, mnuCuaSo });
            menuStripMain.MdiWindowListItem = mnuCuaSo;
            this.MainMenuStrip = menuStripMain;

            // StatusStrip
            statusStripMain = new StatusStrip();
            lblGiaoDichVien = new ToolStripStatusLabel
            {
                Text = "GDV trực: Hoàng Minh Vũ (ID: GDV-0252)",
                BorderSides = ToolStripStatusLabelBorderSides.Right,
                Padding = new Padding(5, 0, 10, 0)
            };

            lblCoreBanking = new ToolStripStatusLabel
            {
                Text = "Core Banking: Đã kết nối (Online)",
                ForeColor = Color.DarkGreen,
                BorderSides = ToolStripStatusLabelBorderSides.Right,
                Padding = new Padding(8, 0, 10, 0)
            };

            lblTienTrinhText = new ToolStripStatusLabel
            {
                Text = "Sẵn sàng",
                Spring = true,
                TextAlign = ContentAlignment.MiddleRight,
                Padding = new Padding(0, 0, 8, 0)
            };

            prgMainStatus = new ToolStripProgressBar
            {
                Minimum = 0,
                Maximum = 100,
                Value = 0,
                Size = new Size(180, 18)
            };

            statusStripMain.Items.AddRange(new ToolStripItem[] { lblGiaoDichVien, lblCoreBanking, lblTienTrinhText, prgMainStatus });

            this.Controls.Add(menuStripMain);
            this.Controls.Add(statusStripMain);
            this.Load += frmBankAtmMain_Load;
        }
    }
}
