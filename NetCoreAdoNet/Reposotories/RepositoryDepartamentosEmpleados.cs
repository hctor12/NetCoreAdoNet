using Microsoft.Data.SqlClient;
using System.Data;

namespace NetCoreAdoNet.Reposotories
{
    public class RepositoryDepartamentosEmpleados
    {
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;

        public RepositoryDepartamentosEmpleados()
        {
            this.cn = new SqlConnection(@"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True");
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
        }

        public async Task<List<string>> GetNombresDepartamentosAsync()
        {
            List<string> nombresDepartamentos = new List<string>();
            string sql = "SELECT DISTINCT DNOMBRE FROM DEPT";
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                nombresDepartamentos.Add(this.reader["DNOMBRE"].ToString());
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return nombresDepartamentos;
        }

        public async Task<List<string>> GetNombresEmpleadosAsync(string nombreDep)
        {
            List<string> nombresEmpleados = new List<string>();
            string sql = "SELECT DISTINCT EMP.APELLIDO FROM DEPT INNER JOIN EMP on DEPT.DEPT_NO = EMP.DEPT_NO WHERE DEPT.DNOMBRE = @pamNombreDep";
            SqlParameter depParam = new SqlParameter("@pamNombreDep", nombreDep);
            this.com.Parameters.Add(depParam);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                nombresEmpleados.Add(this.reader["APELLIDO"].ToString());
            }
            this.com.Parameters.Clear();
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            return nombresEmpleados;
        }

        public async Task<int> EliminarEmpleado(string nombreEmp)
        {
            string sql = "DELETE FROM EMP WHERE APELLIDO = @apellido";
            SqlParameter apellidoParam = new SqlParameter("@apellido", nombreEmp);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            this.com.Parameters.Add(apellidoParam);
            await this.cn.OpenAsync();
            int registros = await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            return registros;
        }
    }
}
