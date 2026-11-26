using System.Drawing;
using System.Windows.Forms;

namespace BankAtmMdiSystem.GUI
{
    partial class frmAtmStations
    {
        private System.ComponentModel.IContainer components = null;

        private TextBox txtMaTram;
        private TextBox txtDiaChi;
        private NumericUpDown numTonQuy;
        private ComboBox cboTrangThai;
        private TextBox txtDuongDanAnh;
        private Button btnChonAnh;
        private PictureBox picHienTruong;

        private Button btnThem;
        private Button btnCapNhat;
        private Button btnXoa;
        private DataGridView dgvStations;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "Danh sách Trạm ATM & Quản lý Tồn quỹ";
            this.Size = new Size(1050, 620);
            this.Font = new Font("Segoe UI", 9F);

            var grpInfo = new GroupBox
            {
                Text = "Thông tin Trạm ATM & Ảnh hiện trường",
                Location = new Point(12, 12),
                Size = new Size(1010, 225)
            };

            grpInfo.Controls.Add(new Label { Text = "Mã trạm ATM:", Location = new Point(18, 32), AutoSize = true });
            txtMaTram = new TextBox { Location = new Point(140, 29), Width = 200, CharacterCasing = CharacterCasing.Upper };

            grpInfo.Controls.Add(new Label { Text = "Trạng thái:", Location = new Point(370, 32), AutoSize = true });
            cboTrangThai = new ComboBox { Location = new Point(455, 29), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList };
            cboTrangThai.Items.AddRange(new object[] { "Hoạt động bình thường", "Sắp hết tiền quỹ", "Bảo trì kỹ thuật", "Mất kết nối" });
            cboTrangThai.SelectedIndex = 0;

            grpInfo.Controls.Add(new Label { Text = "Địa chỉ đặt máy:", Location = new Point(18, 70), AutoSize = true });
            txtDiaChi = new TextBox { Location = new Point(140, 67), Width = 525 };

            grpInfo.Controls.Add(new Label { Text = "Tồn quỹ (VNĐ):", Location = new Point(18, 108), AutoSize = true });
            numTonQuy = new NumericUpDown
            {
                Location = new Point(140, 105),
                Width = 220,
                Maximum = 50000000000,
                Increment = 50000000,
                ThousandsSeparator = true,
                Value = 850000000
            };

            grpInfo.Controls.Add(new Label { Text = "Ảnh hiện trường:", Location = new Point(18, 146), AutoSize = true });
            txtDuongDanAnh = new TextBox { Location = new Point(140, 143), Width = 390, ReadOnly = true };
            btnChonAnh = new Button
            {
                Text = "Chọn ảnh (OpenFileDialog)...",
                Location = new Point(540, 141),
                Size = new Size(175, 28)
            };
            btnChonAnh.Click += btnChonAnh_Click;

            btnThem = new Button
            {
                Text = "+ Thêm trạm",
                Location = new Point(140, 182),
                Size = new Size(125, 32),
                BackColor = Color.SeaGreen,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnThem.Click += btnThem_Click;

            btnCapNhat = new Button
            {
                Text = "Cập nhật",
                Location = new Point(275, 182),
                Size = new Size(115, 32),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnCapNhat.Click += btnCapNhat_Click;

            btnXoa = new Button
            {
                Text = "Xóa trạm",
                Location = new Point(400, 182),
                Size = new Size(115, 32),
                BackColor = Color.Crimson,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnXoa.Click += btnXoa_Click;

            picHienTruong = new PictureBox
            {
                Location = new Point(740, 24),
                Size = new Size(250, 185),
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.WhiteSmoke
            };

            grpInfo.Controls.AddRange(new Control[]
            {
                txtMaTram, cboTrangThai, txtDiaChi, numTonQuy,
                txtDuongDanAnh, btnChonAnh, btnThem, btnCapNhat, btnXoa, picHienTruong
            });

            dgvStations = new DataGridView
            {
                Location = new Point(12, 248),
                Size = new Size(1010, 320),
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };
            dgvStations.SelectionChanged += dgvStations_SelectionChanged;

            this.Controls.AddRange(new Control[] { grpInfo, dgvStations });
            this.Load += frmAtmStations_Load;
        }
    }
}
