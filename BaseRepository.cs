using Npgsql;
using System.Data;

namespace responsi_dua
{
    public abstract class BaseRepository
    {
        protected string connstring = "Host=localhost;Port=5432;Username=postgres;Password=1234;Database=responsi";
        protected NpgsqlConnection conn;

        public BaseRepository()
        {
            conn = new NpgsqlConnection(connstring);
        }

        public abstract DataTable LoadData();
    }
}
