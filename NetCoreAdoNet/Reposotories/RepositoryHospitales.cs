using Microsoft.Data.SqlClient;
using NetCoreAdoNet.Models;
using System.Data;

namespace NetCoreAdoNet.Reposotories
{
    public class RepositoryHospitales
    {
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public RepositoryHospitales()
        {
            this.cn = new SqlConnection(@"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True");
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public async Task<List<Hospital>> GetHospitalesAsync()
        {
            string sql = "SELECT * FROM HOSPITAL";
            List<Hospital> hospitales = new List<Hospital>();
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                Hospital hosp = new Hospital();
                hosp.id = int.Parse(this.reader["HOSPITAL_COD"].ToString());
                hosp.nombre = this.reader["NOMBRE"].ToString();
                hosp.direccion = this.reader["DIRECCION"].ToString();
                hosp.telefono = this.reader["TELEFONO"].ToString();
                hosp.numCamas = int.Parse(this.reader["NUM_CAMA"].ToString());
                hospitales.Add(hosp);
            }
            await this.cn.CloseAsync();
            await this.reader.CloseAsync();
            return hospitales;
        }

        public async Task CreateHospital(int id, string nombre, string direccion, string telefono, int numCamas)
        {
            string sql = "INSERT INTO HOSPITAL values (@id, @nombre, @direccion, @telefono, @numCamas)";
            this.com.Parameters.AddWithValue("@id", id);
            this.com.Parameters.AddWithValue("@nombre", nombre);
            this.com.Parameters.AddWithValue("@direccion", direccion);
            this.com.Parameters.AddWithValue("@telefono", telefono);
            this.com.Parameters.AddWithValue("@numCamas", numCamas);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public async Task UpdateHospital(int id, string nombre, string direccion, string telefono, int numCamas)
        {
            string sql = "UPDATE HOSPITAL set NOMBRE = @nombre, DIRECCION = @direccion, TELEFONO = @telefono, NUM_CAMA = @numCamas WHERE HOSPITAL_COD = @id";
            this.com.Parameters.AddWithValue("@id", id);
            this.com.Parameters.AddWithValue("@nombre", nombre);
            this.com.Parameters.AddWithValue("@direccion", direccion);
            this.com.Parameters.AddWithValue("@telefono", telefono);
            this.com.Parameters.AddWithValue("@numCamas", numCamas);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

        public async Task DeleteHospital(int id)
        {
            string sql = "DELETE FROM HOSPITAL WHERE HOSPITAL_COD = @id";
            this.com.Parameters.AddWithValue("@id", id);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }
    }
}
