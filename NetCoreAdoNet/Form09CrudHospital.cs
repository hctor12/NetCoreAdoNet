using NetCoreAdoNet.Models;
using NetCoreAdoNet.Reposotories;

namespace NetCoreAdoNet
{
    public partial class Form09CrudHospital : Form
    {
        RepositoryHospitales repo;
        public Form09CrudHospital()
        {
            InitializeComponent();
            this.repo = new RepositoryHospitales();
            LoadHospitales();
        }

        private async void btnInsertar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(this.txtId.Text);
            string nombre = this.txtNombre.Text;
            string direccion = this.txtDireccion.Text;
            string telefono = this.txtTelefono.Text;
            int numCamas = int.Parse(this.txtNumCamas.Text);
            await this.repo.CreateHospital(id, nombre, direccion, telefono, numCamas);
            await this.LoadHospitales();
        }

        private async void btnModificar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(this.txtId.Text);
            string nombre = this.txtNombre.Text;
            string direccion = this.txtDireccion.Text;
            string telefono = this.txtTelefono.Text;
            int numCamas = int.Parse(this.txtNumCamas.Text);
            await this.repo.UpdateHospital(id, nombre, direccion, telefono, numCamas);
            await this.LoadHospitales();
        }


        private async Task LoadHospitales()
        {
            List<Hospital> hospitales = await this.repo.GetHospitalesAsync();
            this.lstHospitales.Items.Clear();
            foreach (Hospital hosp in hospitales)
            {
                this.lstHospitales.Items.Add(hosp.id + " , " + hosp.nombre + " , " + hosp.direccion + " , " + hosp.telefono + " , " + hosp.numCamas);
            }
        }

        private async void btnEliminar_Click(object sender, EventArgs e)
        {
            int id = int.Parse(this.txtId.Text);
            await this.repo.DeleteHospital(id);
            await this.LoadHospitales();
        }

        private void lstHospitales_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.lstHospitales.SelectedItem != null)
            {
                string item = this.lstHospitales.SelectedItem.ToString().Replace(" ", "");
                string[] array = item.Split(',');
                this.txtId.Text = array[0];
                this.txtNombre.Text = array[1];
                this.txtDireccion.Text = array[2];
                this.txtTelefono.Text = array[3];
                this.txtNumCamas.Text = array[4];
            }
        }
    }
}
