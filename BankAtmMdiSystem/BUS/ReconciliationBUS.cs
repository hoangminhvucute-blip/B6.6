using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BankAtmMdiSystem.DAL;
using BankAtmMdiSystem.DTO;

namespace BankAtmMdiSystem.BUS
{
    public class ReconciliationBUS
    {
        private readonly ReconciliationDAL _dal = new ReconciliationDAL();

        public Task<List<ReconciliationRecordDTO>> ChayDoiSoatTuDongAsync(
            DateTime ngayDoiSoat,
            IProgress<(int Percent, string Status, int TotalScanned, int Discrepancies)> progress,
            CancellationToken token)
        {
            return Task.Run(async () =>
            {
                List<string> tramList;
                try
                {
                    tramList = _dal.LayDanhSachMaTram();
                }
                catch
                {
                    tramList = new List<string>();
                }

                if (tramList.Count == 0)
                    tramList.AddRange(new[] { "ATM-HN-001", "ATM-HN-002", "ATM-NB-003", "ATM-HCM-004" });

                var records = new List<ReconciliationRecordDTO>();
                string[] loaiGd = { "Rút tiền mặt", "Chuyển khoản nội bộ", "Chuyển khoản Napas 247", "Vấn tin số dư" };
                var rnd = new Random();

                // Giả lập đối soát 250,000 giao dịch trong ~5 giây (20 bước x 250ms)
                int totalSteps = 20;
                int totalTransactions = 250000;
                int discrepancies = 0;

                for (int step = 1; step <= totalSteps; step++)
                {
                    token.ThrowIfCancellationRequested();

                    await Task.Delay(250, token);

                    int percent = step * 100 / totalSteps;
                    int scanned = (totalTransactions * step) / totalSteps;

                    string stageText = step <= 6
                        ? "Đang tải nhật ký điện tử (EJ Log) từ các trạm ATM..."
                        : step <= 14
                            ? "Đang đối chiếu chéo với sổ cái Core Banking & Switch Napas..."
                            : "Đang tổng hợp các giao dịch treo / sai lệch quỹ...";

                    for (int k = 0; k < 2; k++)
                    {
                        bool isMismatch = rnd.Next(1, 100) <= 15;
                        if (isMismatch) discrepancies++;

                        records.Add(new ReconciliationRecordDTO
                        {
                            MaGiaoDich = $"TXN{ngayDoiSoat:yyyyMMdd}-{step:D2}{k + 1}-{rnd.Next(1000, 9999)}",
                            MaTram = tramList[rnd.Next(tramList.Count)],
                            LoaiGiaoDich = loaiGd[rnd.Next(loaiGd.Length)],
                            SoTien = rnd.Next(1, 40) * 500000m,
                            ThoiGian = ngayDoiSoat.AddHours(rnd.Next(0, 23)).AddMinutes(rnd.Next(0, 59)),
                            KetQuaDoiSoat = isMismatch ? "Lệch trạng thái - Cần tra soát" : "Khớp đúng Core Banking"
                        });
                    }

                    progress?.Report((percent, stageText, scanned, discrepancies));
                }

                try
                {
                    _dal.LuuNhatKyDoiSoat(new ReconciliationLogDTO
                    {
                        NgayDoiSoat = ngayDoiSoat,
                        TongGiaoDichQuet = totalTransactions,
                        SoGiaoDichSaiLech = discrepancies,
                        TrangThai = "Hoàn tất đối soát"
                    });
                }
                catch
                {
                    // Bỏ qua nếu chưa khởi tạo bảng nhật ký
                }

                return records;
            }, token);
        }
    }
}
