#region PROCEDIMIENTOS ALMACENADOS

//create procedure SP_ALL_DEPARTAMENTOS
//as
//	SELECT * FROM DEPT
//go

//create procedure SP_INSERT_DEPARTAMENTO
//(@numero int, @nombre NVARCHAR(50), @localidad NVARCHAR(50))
//as
//	INSERT INTO DEPT VALUES (@numero, @nombre, @localidad)
//go

#endregion

using Microsoft.Data.SqlClient;
using System.Data;

namespace NetCoreAdoNet
{
    public partial class Form12MensajesServidor : Form
    {
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;
        public Form12MensajesServidor()
        {
            InitializeComponent();
            this.cn = new SqlConnection(@"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=TrueData Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True");
            this.cn.InfoMessage += Cn_InfoMessage;
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
            this.LoadDepartamentos();
        }

        private async void Cn_InfoMessage(object sender, SqlInfoMessageEventArgs e)
        {
            this.lblServidor.Text = e.Message;
        }

        private async Task LoadDepartamentos()
        {
            string sql = "SP_ALL_DEPARTAMENTOS";
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            this.lstDepartamentos.Items.Clear();
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                this.lstDepartamentos.Items.Add(this.reader["DEPT_NO"].ToString() + " - "
                    + this.reader["DNOMBRE"].ToString() + " - " + this.reader["LOC"].ToString());
            }

            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
        }

        private async Task InsertDepartamento()
        {
            string sql = "SP_INSERT_DEPARTAMENTO";
            int id = int.Parse(this.txtId.Text);
            string nombre = this.txtNombre.Text;
            string localidad = this.txtLocalidad.Text;
            this.com.Parameters.AddWithValue("@numero", id);
            this.com.Parameters.AddWithValue("@nombre", nombre);
            this.com.Parameters.AddWithValue("@localidad", localidad);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            //int registros = await this.com.ExecuteNonQueryAsync();
            int registros = this.com.ExecuteNonQuery();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            MessageBox.Show("Insertados: " + registros);
            await this.LoadDepartamentos();
        }

        private async void btnNuevoDepartamento_Click(object sender, EventArgs e)
        {
            await InsertDepartamento();
        }
    }
}
