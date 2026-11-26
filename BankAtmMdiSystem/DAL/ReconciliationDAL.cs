using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using BankAtmMdiSystem.DTO;

namespace BankAtmMdiSystem.DAL
{
    public class ReconciliationDAL
    {
        public List<string> LayDanhSachMaTram()
        {
            var list = new List<string>();
            string sql = "SELECT MaTram FROM dbo.AtmStations ORDER BY MaTram";
            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                conn.Open();
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                        list.Add(r.GetString(0));
                }
            }
            return list;
        }

        public void LuuNhatKyDoiSoat(ReconciliationLogDTO log)
        {
            string sql = @"
                INSERT INTO dbo.ReconciliationLogs (NgayDoiSoat, ThoiDiemChay, TongGiaoDichQuet, SoGiaoDichSaiLech, TrangThai)
                VALUES (@NgayDoiSoat, GETDATE(), @TongGiaoDichQuet, @SoGiaoDichSaiLech, @TrangThai)";

            using (SqlConnection conn = DbConnection.GetConnection())
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.Add("@NgayDoiSoat", SqlDbType.Date).Value = log.NgayDoiSoat.Date;
                cmd.Parameters.Add("@TongGiaoDichQuet", SqlDbType.Int).Value = log.TongGiaoDichQuet;
                cmd.Parameters.Add("@SoGiaoDichSaiLech", SqlDbType.Int).Value = log.SoGiaoDichSaiLech;
                cmd.Parameters.Add("@TrangThai", SqlDbType.NVarChar, 50).Value = log.TrangThai;

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
