using Npgsql;
using System;   
using System.Data;


namespace responsi_dua
{
    internal class DevRepository : BaseRepository
    {
        public override DataTable LoadData()
        {

            DataTable dt = new DataTable();
            try
            {
                conn.Open();
                string sql = "SELECT * FROM d_select()";
                using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
                {
                    NpgsqlDataReader rd = cmd.ExecuteReader();
                    dt.Load(rd);
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                conn.Close();
            }
            return dt;
        }

        // Method untuk load proyek
        public DataTable LoadProject()
        {
            DataTable dt = new DataTable();
            conn.Open();
            string sql = "SELECT id_proyek, nama_proyek FROM proyek";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
            {
                NpgsqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
            }
            conn.Close();
            return dt;
        }

        public DataTable LoadStatus()
        {
            DataTable dt = new DataTable();
            conn.Open();
            string sql = "SELECT id_dev, status_kontrak FROM developer";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
            {
                NpgsqlDataReader rd = cmd.ExecuteReader();
                dt.Load(rd);
            }
            conn.Close();
            return dt;
        }

        public void InsertDev(Developer dev)
        {
            conn.Open();
            string sql = $"SELECT d_insert('{dev.Nama}', '{dev.Status}', '{dev.Fitur}', '{dev.Bug}', '{dev.IdProj}' )";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.ExecuteScalar();
            }
            conn.Close();
        }

        public void UpdateDev(Developer dev)
        {
            conn.Open();
            string sql = $"SELECT d_update('{dev.IdDev}', '{dev.Nama}', '{dev.Status}', '{dev.Fitur}', '{dev.Bug}', '{dev.IdProj}' )";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.ExecuteScalar();
            }
            conn.Close();
        }

        public void DeleteDev(string id)
        {
            conn.Open();
            string sql = $"SELECT d_delete('{id}')";
            using (NpgsqlCommand cmd = new NpgsqlCommand(sql, conn))
            {
                cmd.ExecuteScalar();
            }
            conn.Close();
        }
    }
}
