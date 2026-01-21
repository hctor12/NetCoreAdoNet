using NetCoreAdoNet.Reposotories;

namespace NetCoreAdoNet
{
    public partial class Form06UpdateSalasClases : Form
    {
        RepositorySalas repo;
        public Form06UpdateSalasClases()
        {
            InitializeComponent();
            this.repo = new RepositorySalas();
            this.LoadSalas();
        }

        private async void btnUpdateSalas_Click(object sender, EventArgs e)
        {
            string oldSala = this.lstSalas.SelectedItem.ToString();
            string newSala = this.textBox1.Text;
            int registros = await this.repo.UpdateSalaAsync(newSala, oldSala);
            this.LoadSalas();
            MessageBox.Show("Salas modificadas: " + registros);
        }

        private async void LoadSalas()
        {
            List<string> salas = await this.repo.GetNombresSalasAsync();
            this.lstSalas.Items.Clear();
            foreach (string nombre in salas)
            {
                this.lstSalas.Items.Add(nombre);
            }
        }
    }
}
