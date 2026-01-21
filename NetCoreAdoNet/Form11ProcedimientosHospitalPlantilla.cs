
#region PROCEDIMIENTOS ALMACENADOS
//    CREATE PROCEDURE SP_ALL_HOSPITALES
//as
//	select* from HOSPITAL
//go

//CREATE PROCEDURE SP_UPDATE_PLANTILLA_HOSPITAL
//(@nombre NVARCHAR(50), @incremento int)
//as
//	declare @hospitalcod int
//    select @hospitalcod = HOSPITAL_COD from HOSPITAL
//    where NOMBRE=@nombre
//    update PLANTILLA set SALARIO = SALARIO + @incremento
//    where HOSPITAL_COD = @hospitalcod
//go

//CREATE PROCEDURE SP_PLANTILLA_HOSPITAL
//(@nombre nvarchar(50))
//as
//	select PLANTILLA.*  from PLANTILLA

//    inner join HOSPITAL
//    on HOSPITAL.HOSPITAL_COD = PLANTILLA.HOSPITAL_COD

//    where HOSPITAL.NOMBRE = @nombre
//go

#endregion

using Microsoft.Data.SqlClient;
using System.Data;

namespace NetCoreAdoNet
{
    public partial class Form11ProcedimientosHospitalPlantilla : Form
    {
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;
        public Form11ProcedimientosHospitalPlantilla()
        {
            InitializeComponent();
            this.cn = new SqlConnection(@"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True");
            this.com = new SqlCommand();
            this.com.Connection = this.cn;
            this.LoadHospitales();
        }

        private async Task LoadHospitales()
        {
            string sql = "SP_ALL_HOSPITALES";
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            while (await this.reader.ReadAsync())
            {
                string nombre = this.reader["NOMBRE"].ToString();
                this.cmbHospitales.Items.Add(nombre);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
        }

        private async void btnModificarSalarios_Click(object sender, EventArgs e)
        {
            string sql = "SP_UPDATE_PLANTILLA_HOSPITAL";
            string nombreHospital = this.cmbHospitales.SelectedItem.ToString();
            int incremento = int.Parse(this.txtIncremento.Text);
            this.com.Parameters.AddWithValue("@nombre", nombreHospital);
            this.com.Parameters.AddWithValue("@incremento", incremento);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            int registros = await this.com.ExecuteNonQueryAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
            MessageBox.Show("Registros modificados: " + registros);
        }

        private async Task LoadPlantillaHospital(string nombreHospital)
        {
            string sql = "SP_PLANTILLA_HOSPITAL";
            this.com.Parameters.AddWithValue("@nombre", nombreHospital);
            this.com.CommandType = CommandType.StoredProcedure;
            this.com.CommandText = sql;
            await this.cn.OpenAsync();
            this.reader = await this.com.ExecuteReaderAsync();
            this.lstPlantilla.Items.Clear();
            while (await this.reader.ReadAsync())
            {
                string apellido = this.reader["APELLIDO"].ToString();
                string salario = this.reader["SALARIO"].ToString();
                this.lstPlantilla.Items.Add(apellido + " - " + salario);
            }
            await this.reader.CloseAsync();
            await this.cn.CloseAsync();
            this.com.Parameters.Clear();
        }

    }
}
