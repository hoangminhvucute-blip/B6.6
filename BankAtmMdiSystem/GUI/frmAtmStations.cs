using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using BankAtmMdiSystem.BUS;
using BankAtmMdiSystem.DTO;

namespace BankAtmMdiSystem.GUI
{
    public partial class frmAtmStations : Form
    {
        private readonly AtmStationBUS _bus = new AtmStationBUS();

        public frmAtmStations()
        {
            InitializeComponent();
        }

        private void frmAtmStations_Load(object sender, EventArgs e)
        {
            LoadStationsGrid();
        }

        private void LoadStationsGrid()
        {
            try
            {
                var list = _bus.LayDanhSachTram();
                dgvStations.DataSource = null;
                dgvStations.DataSource = list;

                if (dgvStations.Columns["TonQuyHienTai"] != null)
                {
                    dgvStations.Columns["TonQuyHienTai"].HeaderText = "Tồn quỹ hiện tại (VNĐ)";
                    dgvStations.Columns["TonQuyHienTai"].DefaultCellStyle.Format = "N0";
                }
                if (dgvStations.Columns["MaTram"] != null) dgvStations.Columns["MaTram"].HeaderText = "Mã trạm";
                if (dgvStations.Columns["DiaChi"] != null) dgvStations.Columns["DiaChi"].HeaderText = "Địa chỉ đặt máy";
                if (dgvStations.Columns["TrangThai"] != null) dgvStations.Columns["TrangThai"].HeaderText = "Trạng thái";
                if (dgvStations.Columns["DuongDanAnh"] != null) dgvStations.Columns["DuongDanAnh"].HeaderText = "Ảnh hiện trường";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL BankAtmDB. Hãy chạy Database/ScriptDB.sql và kiểm tra App.config." + ex.Message,
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Title = "Chọn ảnh chụp hiện trường trạm ATM";
                ofd.Filter = "Tệp hình ảnh (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp|Tất cả tệp (*.*)|*.*";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtDuongDanAnh.Text = ofd.FileName;
                    LoadPreviewImage(ofd.FileName);
                }
            }
        }

        private void LoadPreviewImage(string path)
        {
            if (picHienTruong.Image != null)
            {
                var old = picHienTruong.Image;
                picHienTruong.Image = null;
                old.Dispose();
            }

            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read))
                {
                    picHienTruong.Image = Image.FromStream(fs);
                }
            }
        }

        private void dgvStations_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvStations.CurrentRow?.DataBoundItem is AtmStationDTO st)
            {
                txtMaTram.Text = st.MaTram;
                txtDiaChi.Text = st.DiaChi;
                numTonQuy.Value = Math.Min(numTonQuy.Maximum, Math.Max(numTonQuy.Minimum, st.TonQuyHienTai));
                cboTrangThai.SelectedItem = st.TrangThai;
                txtDuongDanAnh.Text = st.DuongDanAnh;
                LoadPreviewImage(st.DuongDanAnh);
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            var st = new AtmStationDTO
            {
                MaTram = txtMaTram.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                TonQuyHienTai = numTonQuy.Value,
                TrangThai = cboTrangThai.SelectedItem?.ToString() ?? "Hoạt động bình thường",
                DuongDanAnh = txtDuongDanAnh.Text.Trim()
            };

            if (_bus.ThemTram(st, out string msg))
            {
                MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadStationsGrid();
            }
            else
            {
                MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            var st = new AtmStationDTO
            {
                MaTram = txtMaTram.Text.Trim(),
                DiaChi = txtDiaChi.Text.Trim(),
                TonQuyHienTai = numTonQuy.Value,
                TrangThai = cboTrangThai.SelectedItem?.ToString() ?? "Hoạt động bình thường",
                DuongDanAnh = txtDuongDanAnh.Text.Trim()
            };

            if (_bus.CapNhatTram(st, out string msg))
            {
                MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadStationsGrid();
            }
            else
            {
                MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string ma = txtMaTram.Text.Trim();
            var confirm = MessageBox.Show($"Xóa trạm ATM '{ma}' khỏi CSDL?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                if (_bus.XoaTram(ma, out string msg))
                {
                    MessageBox.Show(msg, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadStationsGrid();
                }
                else
                {
                    MessageBox.Show(msg, "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
    }
}
