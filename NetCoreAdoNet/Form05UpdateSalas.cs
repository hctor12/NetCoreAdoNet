using Microsoft.Data.SqlClient;
using System.Data;

namespace NetCoreAdoNet
{
    public partial class Form05UpdateSalas : Form
    {
        SqlConnection cn;
        SqlCommand com;
        SqlDataReader reader;
        public Form05UpdateSalas()
        {
            InitializeComponent();
            this.cn = new SqlConnection(@"Data Source=LOCALHOST\DEVELOPER;Initial Catalog=HOSPITAL;Persist Security Info=True;User ID=SA;Encrypt=True;Trust Server Certificate=True");
            this.com = new SqlCommand();
            LoadSalas();
        }

        private void btnUpdateSalas_Click(object sender, EventArgs e)
        {
            string nuevoNombre = this.textBox1.Text;
            string oldName = this.lstSalas.SelectedItem.ToString();
            string sql = "UPDATE SALA set NOMBRE = @nuevoNombre WHERE NOMBRE = @oldName";
            SqlParameter newP = new SqlParameter("@nuevoNombre", nuevoNombre);
            SqlParameter oldP = new SqlParameter("@oldName", oldName);
            this.com.Parameters.Add(newP);
            this.com.Parameters.Add(oldP);
            this.com.Connection = this.cn;
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            this.cn.Open();
            int registros = this.com.ExecuteNonQuery();
            this.cn.Close();
            this.com.Parameters.Clear();
            LoadSalas();
            MessageBox.Show("Salas modificadas: " + registros);
        }

        private void LoadSalas()
        {
            string sql = "SELECT DISTINCT NOMBRE FROM SALA";
            this.com.Connection = this.cn;
            this.com.CommandType = CommandType.Text;
            this.com.CommandText = sql;
            this.cn.Open();
            this.reader = this.com.ExecuteReader();
            this.lstSalas.Items.Clear();
            while (reader.Read())
            {
                this.lstSalas.Items.Add(this.reader["NOMBRE"].ToString());
            }
            this.reader.Close();
            this.cn.Close();
        }
    }
}
