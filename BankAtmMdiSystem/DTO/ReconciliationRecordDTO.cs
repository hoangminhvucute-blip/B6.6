using System;

namespace BankAtmMdiSystem.DTO
{
    public class ReconciliationRecordDTO
    {
        public string MaGiaoDich { get; set; }
        public string MaTram { get; set; }
        public string LoaiGiaoDich { get; set; }
        public decimal SoTien { get; set; }
        public DateTime ThoiGian { get; set; }
        public string KetQuaDoiSoat { get; set; }
    }
}
