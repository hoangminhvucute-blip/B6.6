using System;

namespace BankAtmMdiSystem.DTO
{
    public class ReconciliationLogDTO
    {
        public int MaPhienDoiSoat { get; set; }
        public DateTime NgayDoiSoat { get; set; }
        public DateTime ThoiDiemChay { get; set; }
        public int TongGiaoDichQuet { get; set; }
        public int SoGiaoDichSaiLech { get; set; }
        public string TrangThai { get; set; }
    }
}
