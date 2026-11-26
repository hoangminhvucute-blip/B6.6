using System;
using System.Drawing;
using System.Windows.Forms;

namespace BankAtmMdiSystem.GUI
{
    public partial class frmBankAtmMain : Form
    {
        private bool _isLocked = false;

        public frmBankAtmMain()
        {
            InitializeComponent();
        }

        private void frmBankAtmMain_Load(object sender, EventArgs e)
        {
            OpenOrActivateChildForm<frmAtmStations>();
        }

        // Điều hướng MDI chuẩn mực: duyệt MdiChildren chống mở trùng Form con
        private void OpenOrActivateChildForm<T>() where T : Form, new()
        {
            if (_isLocked)
            {
                MessageBox.Show("Màn hình đang bị khóa. Vui lòng mở khóa trước khi thao tác.", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            foreach (Form child in this.MdiChildren)
            {
                if (child is T)
                {
                    if (child.WindowState == FormWindowState.Minimized)
                        child.WindowState = FormWindowState.Normal;
                    child.Activate();
                    return;
                }
            }

            T newForm = new T
            {
                MdiParent = this
            };
            newForm.Show();
        }

        public void UpdateStatusProgress(int percent, string statusText)
        {
            if (this.InvokeRequired)
            {
                this.BeginInvoke(new Action(() => UpdateStatusProgress(percent, statusText)));
                return;
            }

            int safeVal = Math.Max(0, Math.Min(100, percent));
            prgMainStatus.Value = safeVal;
            lblTienTrinhText.Text = statusText;
        }

        private void mnuDanhSachTram_Click(object sender, EventArgs e)
        {
            OpenOrActivateChildForm<frmAtmStations>();
        }

        private void mnuDoiSoatCuoiNgay_Click(object sender, EventArgs e)
        {
            OpenOrActivateChildForm<frmAtmReconciliation>();
        }

        private void mnuDongTatCa_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }

        private void mnuKhoaManHinh_Click(object sender, EventArgs e)
        {
            _isLocked = !_isLocked;
            if (_isLocked)
            {
                mnuKhoaManHinh.Text = "Mở khóa màn hình";
                mnuQuanLyAtm.Enabled = false;
                mnuCuaSo.Enabled = false;
                lblCoreBanking.Text = "Core Banking: Tạm khóa phiên làm việc";
                lblCoreBanking.ForeColor = Color.DarkOrange;
                MessageBox.Show("Đã khóa phiên làm việc giao dịch viên.", "Khóa màn hình",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                mnuKhoaManHinh.Text = "Khóa màn hình";
                mnuQuanLyAtm.Enabled = true;
                mnuCuaSo.Enabled = true;
                lblCoreBanking.Text = "Core Banking: Đã kết nối (Online)";
                lblCoreBanking.ForeColor = Color.DarkGreen;
            }
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            var res = MessageBox.Show("Bạn có chắc muốn đăng xuất phiên giao dịch viên hiện tại?", "Đăng xuất",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                foreach (Form child in this.MdiChildren)
                    child.Close();

                lblGiaoDichVien.Text = "GDV trực: Chưa đăng nhập";
                lblCoreBanking.Text = "Core Banking: Ngắt kết nối";
                lblCoreBanking.ForeColor = Color.Crimson;
                MessageBox.Show("Đã đăng xuất. Nhấn Khóa/Mở khóa hoặc khởi động lại để đăng nhập ca mới.", "Thông báo");
            }
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
