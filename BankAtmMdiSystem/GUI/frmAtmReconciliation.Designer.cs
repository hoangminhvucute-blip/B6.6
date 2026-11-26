using System.Drawing;
using System.Windows.Forms;

namespace BankAtmMdiSystem.GUI
{
    partial class frmAtmReconciliation
    {
        private System.ComponentModel.IContainer components = null;

        private DateTimePicker dtpNgayDoiSoat;
        private Button btnChayDoiSoat;
        private Button btnDungDoiSoat;
        private ProgressBar prgDoiSoat;
        private Label lblTrangThaiDoiSoat;
        private Label lblThongKe;
        private DataGridView dgvKetQuaDoiSoat;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Text = "Đối soát Giao dịch ATM Cuối ngày (Async/Await & CancellationTokenSource)";
            this.Size = new Size(1050, 620);
            this.Font = new Font("Segoe UI", 9F);

            var grpControl = new GroupBox
            {
                Text = "Điều khiển Tiến trình Đối soát Sao kê Máy chủ Core Banking",
                Location = new Point(12, 12),
                Size = new Size(1010, 155)
            };

            grpControl.Controls.Add(new Label { Text = "Ngày sao kê:", Location = new Point(18, 34), AutoSize = true });
            dtpNgayDoiSoat = new DateTimePicker
            {
                Location = new Point(115, 30),
                Width = 160,
                Format = DateTimePickerFormat.Short
            };

            btnChayDoiSoat = new Button
            {
                Text = "Chạy Đối Soát Tự Động",
                Location = new Point(295, 26),
                Size = new Size(210, 36),
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnChayDoiSoat.Click += btnChayDoiSoat_Click;

            btnDungDoiSoat = new Button
            {
                Text = "Dừng Đối Soát",
                Location = new Point(520, 26),
                Size = new Size(165, 36),
                BackColor = Color.Crimson,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Enabled = false,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            btnDungDoiSoat.Click += btnDungDoiSoat_Click;

            prgDoiSoat = new ProgressBar
            {
                Location = new Point(18, 76),
                Size = new Size(970, 24),
                Minimum = 0,
                Maximum = 100
            };

            lblTrangThaiDoiSoat = new Label
            {
                Text = "Trạng thái: Sẵn sàng đối soát dữ liệu giao dịch ATM.",
                Location = new Point(18, 112),
                Size = new Size(640, 26),
                ForeColor = Color.Navy,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            lblThongKe = new Label
            {
                Text = "Tổng GD đã quét: 0 | Sai lệch: 0",
                Location = new Point(670, 112),
                Size = new Size(320, 26),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.DarkGreen,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };

            grpControl.Controls.AddRange(new Control[]
            {
                dtpNgayDoiSoat, btnChayDoiSoat, btnDungDoiSoat,
                prgDoiSoat, lblTrangThaiDoiSoat, lblThongKe
            });

            dgvKetQuaDoiSoat = new DataGridView
            {
                Location = new Point(12, 180),
                Size = new Size(1010, 388),
                ReadOnly = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                AllowUserToAddRows = false
            };

            this.Controls.AddRange(new Control[] { grpControl, dgvKetQuaDoiSoat });
            this.FormClosing += frmAtmReconciliation_FormClosing;
        }
    }
}
