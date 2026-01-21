using NetCoreAdoNet.Reposotories;

namespace NetCoreAdoNet
{
    public partial class Form07DepartamentosEmpleados : Form
    {
        RepositoryDepartamentosEmpleados repo;
        public Form07DepartamentosEmpleados()
        {
            InitializeComponent();
            this.repo = new RepositoryDepartamentosEmpleados();
            loadDepartamentos();
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            string apellido = this.lstEmpleados.SelectedItem.ToString();
            int registros = await this.repo.EliminarEmpleado(apellido);
            this.loadEmpleados();
            MessageBox.Show("Empleados eliminados: " + registros);

        }
        private async Task loadDepartamentos()
        {
            List<string> departamentos = await this.repo.GetNombresDepartamentosAsync();
            this.lstDepartamentos.Items.Clear();
            foreach (string dep in departamentos)
            {
                this.lstDepartamentos.Items.Add(dep);
            }

        }

        private async Task loadEmpleados()
        {
            string nombreDep = this.lstDepartamentos.SelectedItem.ToString();
            List<string> empleados = await this.repo.GetNombresEmpleadosAsync(nombreDep);
            this.lstEmpleados.Items.Clear();
            foreach (string emp in empleados)
            {
                this.lstEmpleados.Items.Add(emp);
            }

        }

        private void lstDepartamentos_SelectedIndexChanged(object sender, EventArgs e)
        {
            this.loadEmpleados();
        }
    }
}
