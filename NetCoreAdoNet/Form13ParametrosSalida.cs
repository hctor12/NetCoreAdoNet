using NetCoreAdoNet.Models;
using NetCoreAdoNet.Reposotories;

namespace NetCoreAdoNet
{
    public partial class Form13ParametrosSalida : Form
    {
        RepositoryParametersOut repo;
        public Form13ParametrosSalida()
        {
            InitializeComponent();
            this.repo = new RepositoryParametersOut();
            this.LoadDepartamentos();
        }

        private async Task LoadDepartamentos()
        {
            List<string> departamentos = await this.repo.GetDepartamentosAsync();
            foreach (string dep in departamentos)
            {
                this.cmbDepartamentos.Items.Add(dep);
            }
        }

        private async void btnMostrarDatos_Click(object sender, EventArgs e)
        {
            string nombreDepartamento = this.cmbDepartamentos.SelectedItem.ToString();
            EmpleadosParametersOut model = await this.repo.GetEmpleadosModelAsync(nombreDepartamento);
            List<string> empleados = model.Apellidos;
            this.lstEmpleados.Items.Clear();
            foreach (string emp in empleados)
            {
                this.lstEmpleados.Items.Add(emp);
            }
            this.txtSumaSalarial.Text = model.SumaSalarial.ToString();
            this.txtMediaSalarial.Text = model.MediaSalarial.ToString();
            this.txtPersonas.Text = model.Personas.ToString();
        }
    }
}
