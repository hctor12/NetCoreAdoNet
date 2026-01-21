using NetCoreAdoNet.Models;
using NetCoreAdoNet.Reposotories;

namespace NetCoreAdoNet
{
    public partial class Form10UpdateEmpleadosOficios : Form
    {
        RepositoryUpdateEmpleados repo;
        public Form10UpdateEmpleadosOficios()
        {
            InitializeComponent();
            this.repo = new RepositoryUpdateEmpleados();
            this.LoadOficios();
        }

        private async Task LoadOficios()
        {
            List<string> oficios = await this.repo.GetOficiosAsync();
            foreach (string oficio in oficios)
            {
                this.lstOficios.Items.Add(oficio);
            }
            if (this.lstOficios.SelectedIndex != -1)
            {
                await this.loadDatosSalarios();
            }
        }

        private async void lstOficios_SelectedIndexChanged(object sender, EventArgs e)
        {
            int index = this.lstOficios.SelectedIndex;
            if (index != -1)
            {
                string oficio = this.lstOficios.SelectedItem.ToString();
                List<string> apellidos = await this.repo.GetEmpleadosPorOficioAsync(oficio);
                this.lstEmpleados.Items.Clear();
                foreach (string ape in apellidos)
                {
                    this.lstEmpleados.Items.Add(ape);
                }
                await this.loadDatosSalarios();
            }
        }

        private async void btnSubirSalarios_Click(object sender, EventArgs e)
        {
            string oficio = this.lstOficios.SelectedItem.ToString();
            int incremento = int.Parse(this.txtIncremento.Text);
            int registros = await this.repo.UpdateSalarioEmpleadosAsync(oficio, incremento);
            await this.LoadOficios();
        }

        private async Task loadDatosSalarios()
        {
            string oficio = this.lstOficios.SelectedItem.ToString();
            DatosEmpleado datos = await this.repo.GetDatosSalario(oficio);
            this.lblSumaSalarial.Text = datos.SumaSalarial.ToString() + " €";
            this.lblMediaSalarial.Text = datos.MediaSalarial.ToString() + " €";
            this.lblMaximoSalario.Text = datos.MaximoSalarial.ToString() + " €";
        }
    }
}
