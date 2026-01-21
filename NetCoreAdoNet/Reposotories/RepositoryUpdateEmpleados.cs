using Microsoft.Data.SqlClient;
using NetCoreAdoNet.Models;
using System.Data;

namespace NetCoreAdoNet.Reposotories
{
    public class RepositoryUpdateEmpleados
    {
        private SqlConnection cn;
        private SqlCommand com;
        private SqlDataReader reader;

        public RepositoryUpdateEmpleados()
        {
            this.cn = new SqlConnection(@"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True");
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public async Task<List<string>> GetOficiosAsync()
        {
            string sql = "SELECT DISTINCT OFICIO FROM EMP";
            List<string> oficios = new List<string>();
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                oficios.Add(this.reader["OFICIO"].ToString());
            }
            await this.cn.CloseAsync();
            await this.reader.CloseAsync();
            return oficios;
        }

        public async Task<List<string>> GetEmpleadosPorOficioAsync(string oficio)
        {
            string sql = "SELECT APELLIDO from EMP WHERE OFICIO = @oficio";
            List<string> empleado = new List<string>();
            this.com.Parameters.AddWithValue("@oficio", oficio);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                empleado.Add(this.reader["APELLIDO"].ToString());
            }
            await this.cn.CloseAsync();
            await this.reader.CloseAsync();
            this.com.Parameters.Clear();
            return empleado;
        }

        public async Task<int> UpdateSalarioEmpleadosAsync(string oficio, int incremento)
        {
            string sql = "update EMP set SALARIO = SALARIO + @incremento where OFICIO = @oficio";
            this.com.Parameters.AddWithValue("@oficio", oficio);
            this.com.Parameters.AddWithValue("@incremento", incremento);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            int registros = await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            return registros;
        }

        public async Task<DatosEmpleado> GetDatosSalario(string oficio)
        {
            string sql = "SELECT SUM(SALARIO) as suma, AVG(SALARIO) as media, MAX(SALARIO) as max FROM EMP WHERE OFICIO = @oficio";
            DatosEmpleado datos = new DatosEmpleado();
            this.com.Parameters.AddWithValue("@oficio", oficio);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                datos.SumaSalarial = int.Parse(this.reader["suma"].ToString());
                datos.MediaSalarial = int.Parse(this.reader["media"].ToString());
                datos.MaximoSalarial = int.Parse(this.reader["max"].ToString());
            }
            await this.cn.CloseAsync();
            await this.reader.CloseAsync();
            this.com.Parameters.Clear();
            return datos;
        }
    }
}
