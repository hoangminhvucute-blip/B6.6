using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BankAtmMdiSystem.DTO;

namespace BankAtmMdiSystem.DAL
{
    public class AtmStationDAL
    {
        public List<AtmStationDTO> LayDanhSachTram()
        {
            var list = new List<AtmStationDTO>();
            string sql = "SELECT MaTram, DiaChi, TonQuyHienTai, TrangThai, DuongDanAnh FROM dbo.AtmStations ORDER BY MaTram";

            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new AtmStationDTO
                        {
                            MaTram = r.GetString(0),
                            DiaChi = r.GetString(1),
                            TonQuyHienTai = r.GetDecimal(2),
                            TrangThai = r.GetString(3),
                            DuongDanAnh = r.IsDBNull(4) ? "" : r.GetString(4)
                        });
                    }
                }
            }
            return list;
        }

        public bool ThemTram(AtmStationDTO st)
        {
            string sql = @"
                INSERT INTO dbo.AtmStations (MaTram, DiaChi, TonQuyHienTai, TrangThai, DuongDanAnh)
                VALUES (@MaTram, @DiaChi, @TonQuyHienTai, @TrangThai, @DuongDanAnh)";

            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTram", SqlDbType.VarChar, 20).Value = st.MaTram;
                cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 250).Value = st.DiaChi;
                cmd.Parameters.Add("@TonQuyHienTai", SqlDbType.Decimal).Value = st.TonQuyHienTai;
                cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 50).Value = st.TrangThai;
                cmd.Parameters.Add("@DuongDanAnh", SqlDbType.NVarChar, 500).Value = (object)st.DuongDanAnh ?? DBNull.Value;

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool CapNhatTram(AtmStationDTO st)
        {
            string sql = @"
                UPDATE dbo.AtmStations
                SET DiaChi = @DiaChi,
                    TonQuyHienTai = @TonQuyHienTai,
                    TrangThai = @TrangThai,
                    DuongDanAnh = @DuongDanAnh
                WHERE MaTram = @MaTram";

            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTram", SqlDbType.VarChar, 20).Value = st.MaTram;
                cmd.Parameters.Add("@DiaChi", SqlDbType.NVarChar, 250).Value = st.DiaChi;
                cmd.Parameters.Add("@TonQuyHienTai", SqlDbType.Decimal).Value = st.TonQuyHienTai;
                cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 50).Value = st.TrangThai;
                cmd.Parameters.Add("@DuongDanAnh", SqlDbType.NVarChar, 500).Value = (object)st.DuongDanAnh ?? DBNull.Value;

                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool XoaTram(string maTram)
        {
            string sql = "DELETE FROM dbo.AtmStations WHERE MaTram = @MaTram";
            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@MaTram", SqlDbType.VarChar, 20).Value = maTram;
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
