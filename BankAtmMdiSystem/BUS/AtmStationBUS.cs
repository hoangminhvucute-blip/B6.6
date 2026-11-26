using System;
using System.Collections.Generic;
using BankAtmMdiSystem.DAL;
using BankAtmMdiSystem.DTO;

namespace BankAtmMdiSystem.BUS
{
    public class AtmStationBUS
    {
        private readonly AtmStationDAL _dal = new AtmStationDAL();

        public List<AtmStationDTO> LayDanhSachTram() => _dal.LayDanhSachTram();

        public bool ThemTram(AtmStationDTO st, out string message)
        {
            if (string.IsNullOrWhiteSpace(st.MaTram) || string.IsNullOrWhiteSpace(st.DiaChi))
            {
                message = "Mã trạm và Địa chỉ đặt máy không được để trống.";
                return false;
            }
            if (st.TonQuyHienTai < 0)
            {
                message = "Số tiền tồn quỹ không được nhỏ hơn 0.";
                return false;
            }

            st.MaTram = st.MaTram.Trim().ToUpper();
            try
            {
                bool ok = _dal.ThemTram(st);
                message = ok ? $"Đã thêm trạm {st.MaTram} vào CSDL." : "Thêm trạm thất bại.";
                return ok;
            }
            catch (Exception ex)
            {
                message = "Lỗi thêm trạm (có thể trùng Mã trạm): " + ex.Message;
                return false;
            }
        }

        public bool CapNhatTram(AtmStationDTO st, out string message)
        {
            if (string.IsNullOrWhiteSpace(st.MaTram) || string.IsNullOrWhiteSpace(st.DiaChi))
            {
                message = "Vui lòng chọn trạm và nhập đầy đủ địa chỉ.";
                return false;
            }

            bool ok = _dal.CapNhatTram(st);
            message = ok ? $"Đã cập nhật thông tin trạm {st.MaTram}." : "Cập nhật thất bại.";
            return ok;
        }

        public bool XoaTram(string maTram, out string message)
        {
            if (string.IsNullOrWhiteSpace(maTram))
            {
                message = "Vui lòng chọn trạm cần xóa.";
                return false;
            }

            bool ok = _dal.XoaTram(maTram);
            message = ok ? $"Đã xóa trạm {maTram}." : "Xóa trạm thất bại.";
            return ok;
        }
    }
}
