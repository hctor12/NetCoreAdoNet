using Microsoft.Data.SqlClient;
using System.Data;

namespace NetCoreAdoNet
{
    public partial class Form04EliminarPlantilla : Form
    {
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;
        public Form04EliminarPlantilla()
        {
            InitializeComponent();
            this.cn = new SqlConnection(@"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True");
            this.com = new SqlCommand();
            loadPlantilla();
        }

        private void btnEliminarEnfermo_Click(object sender, EventArgs e)
        {
            int empleado_no = int.Parse(this.txtPlantilla.Text);
            string sql = "DELETE FROM PLANTILLA WHERE EMPLEADO_NO = @empleado_no";
            SqlParameter pamIns = new SqlParameter();
            pamIns.ParameterName = "@empleado_no";
            pamIns.DbType = DbType.Int32;
            pamIns.Direction = ParameterDirection.Input;
            pamIns.Value = empleado_no;
            this.com.Parameters.Add(pamIns);
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            this.cn.Open();
            int registros = this.com.ExecuteNonQuery();
            this.cn.Close();
            this.com.Parameters.Clear();
            loadPlantilla();
            MessageBox.Show("Registros eliminados: " + registros);

        }

        private void loadPlantilla()
        {
            string sql = "SELECT * FROM PLANTILLA";
            this.com.Connection = this.cn;
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            this.cn.Open();
            this.reader = com.ExecuteReader();
            this.lstPlantilla.Items.Clear();
            while (reader.Read())
            {
                string empleado_no = this.reader["EMPLEADO_NO"].ToString();
                string apellido = this.reader["APELLIDO"].ToString();
                this.lstPlantilla.Items.Add(empleado_no + " - " + apellido);
            }
            this.reader.Close();
            this.cn.Close();
        }
    }
}
