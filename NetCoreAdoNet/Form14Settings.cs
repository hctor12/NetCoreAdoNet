using Microsoft.Extensions.Configuration;
using NetCoreAdoNet.Helpers;

namespace NetCoreAdoNet
{
    public partial class Form14Settings : Form
    {
        public Form14Settings()
        {
            InitializeComponent();
        }

        private void btnLeerSettings_Click(object sender, EventArgs e)
        {
            ConfigurationBuilder builder = new ConfigurationBuilder();
            builder.SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("appsettings.json", false, true);
            IConfigurationRoot configuration = builder.Build();
            string connectionString = configuration.GetConnectionString("SqlLocalTajamar");
            this.lblConexion.Text = connectionString;

            string imagen1 = configuration.GetSection("Imagenes:imagen1").Value;
            string imagen2 = configuration.GetSection("Imagenes:imagen2").Value;
            string colorLetra = configuration.GetSection("Colores:letra").Value;
            string colorFondo = configuration.GetSection("Colores:fondo").Value;

            this.pictureBox1.Load(imagen1);
            this.pictureBox2.Load(imagen2);
            this.BackColor = Color.FromName(colorFondo);
            this.btnLeerSettings.ForeColor = Color.FromName(colorLetra);
        }

        private void btnLeerHelperConfiguration_Click(object sender, EventArgs e)
        {
            IConfiguration configuration = HelperConfig.GetConfiguration();
            string connectionString = configuration.GetConnectionString("SqlLocalTajamar");
            this.lblConexion.Text = connectionString;

            string imagen1 = configuration.GetSection("Imagenes:imagen1").Value;
            string imagen2 = configuration.GetSection("Imagenes:imagen2").Value;
            string colorLetra = configuration.GetSection("Colores:letra").Value;
            string colorFondo = configuration.GetSection("Colores:fondo").Value;

            this.pictureBox1.Load(imagen1);
            this.pictureBox2.Load(imagen2);
            this.BackColor = Color.FromName(colorFondo);
            this.btnLeerSettings.ForeColor = Color.FromName(colorLetra);
        }
    }
}
