using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading;
using System.Windows.Forms;
using BankAtmMdiSystem.BUS;
using BankAtmMdiSystem.DTO;

namespace BankAtmMdiSystem.GUI
{
    public partial class frmAtmReconciliation : Form
    {
        private readonly ReconciliationBUS _bus = new ReconciliationBUS();
        private CancellationTokenSource _cts;

        public frmAtmReconciliation()
        {
            InitializeComponent();
        }

        private void ReportToParent(int percent, string message)
        {
            if (this.MdiParent is frmBankAtmMain parent)
            {
                parent.UpdateStatusProgress(percent, message);
            }
        }

        private async void btnChayDoiSoat_Click(object sender, EventArgs e)
        {
            btnChayDoiSoat.Enabled = false;
            btnDungDoiSoat.Enabled = true;
            prgDoiSoat.Value = 0;
            dgvKetQuaDoiSoat.DataSource = null;
            lblTrangThaiDoiSoat.ForeColor = Color.Navy;

            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token;
            DateTime ngayDoiSoat = dtpNgayDoiSoat.Value.Date;

            var progress = new Progress<(int Percent, string Status, int TotalScanned, int Discrepancies)>(info =>
            {
                prgDoiSoat.Value = info.Percent;
                lblTrangThaiDoiSoat.Text = $"Trạng thái: {info.Status} ({info.Percent}%)";
                lblThongKe.Text = $"Tổng GD đã quét: {info.TotalScanned:N0} | Sai lệch: {info.Discrepancies}";
                ReportToParent(info.Percent, $"Đối soát ATM: {info.Percent}% - {info.Status}");
            });

            try
            {
                List<ReconciliationRecordDTO> ketQua = await _bus.ChayDoiSoatTuDongAsync(ngayDoiSoat, progress, token);

                dgvKetQuaDoiSoat.DataSource = ketQua;
                FormatGridColumns();

                lblTrangThaiDoiSoat.Text = "Trạng thái: Hoàn tất đối soát sao kê cuối ngày!";
                lblTrangThaiDoiSoat.ForeColor = Color.DarkGreen;
                ReportToParent(100, "Đối soát hoàn tất 100%");
            }
            catch (OperationCanceledException)
            {
                lblTrangThaiDoiSoat.Text = "Trạng thái: Đã DỪNG tiến trình đối soát theo yêu cầu người dùng.";
                lblTrangThaiDoiSoat.ForeColor = Color.Crimson;
                ReportToParent(0, "Đã dừng tiến trình đối soát");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi trong quá trình đối soát: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnChayDoiSoat.Enabled = true;
                btnDungDoiSoat.Enabled = false;
                _cts?.Dispose();
                _cts = null;
            }
        }

        private void FormatGridColumns()
        {
            if (dgvKetQuaDoiSoat.Columns["MaGiaoDich"] != null) dgvKetQuaDoiSoat.Columns["MaGiaoDich"].HeaderText = "Mã giao dịch";
            if (dgvKetQuaDoiSoat.Columns["MaTram"] != null) dgvKetQuaDoiSoat.Columns["MaTram"].HeaderText = "Mã trạm ATM";
            if (dgvKetQuaDoiSoat.Columns["LoaiGiaoDich"] != null) dgvKetQuaDoiSoat.Columns["LoaiGiaoDich"].HeaderText = "Loại giao dịch";
            if (dgvKetQuaDoiSoat.Columns["SoTien"] != null)
            {
                dgvKetQuaDoiSoat.Columns["SoTien"].HeaderText = "Số tiền (VNĐ)";
                dgvKetQuaDoiSoat.Columns["SoTien"].DefaultCellStyle.Format = "N0";
            }
            if (dgvKetQuaDoiSoat.Columns["ThoiGian"] != null)
            {
                dgvKetQuaDoiSoat.Columns["ThoiGian"].HeaderText = "Thời gian";
                dgvKetQuaDoiSoat.Columns["ThoiGian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
            }
            if (dgvKetQuaDoiSoat.Columns["KetQuaDoiSoat"] != null) dgvKetQuaDoiSoat.Columns["KetQuaDoiSoat"].HeaderText = "Kết quả đối soát";
        }

        private void btnDungDoiSoat_Click(object sender, EventArgs e)
        {
            if (_cts != null && !_cts.IsCancellationRequested)
            {
                btnDungDoiSoat.Enabled = false;
                lblTrangThaiDoiSoat.Text = "Trạng thái: Đang gửi tín hiệu dừng an toàn...";
                _cts.Cancel();
            }
        }

        private void frmAtmReconciliation_FormClosing(object sender, FormClosingEventArgs e)
        {
            _cts?.Cancel();
        }
    }
}
