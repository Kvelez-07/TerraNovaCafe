using System;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmSelectProvider : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();

        public int? SelectedProviderId { get; private set; }
        public string SelectedProviderName { get; private set; }

        public FrmSelectProvider() => InitializeComponent();

        private void FrmSelectProvider_Load(object sender, EventArgs e) => LoadProviders();

        private void LoadProviders()
        {
            dgvProviderSelector.DataSource = db.GetAll_Providers()
                .Select(p => new
                {
                    p.Id,
                    Codigo = p.ProviderCode,
                    Nombre = p.Name,
                    Telefono = p.Phone,
                    Direccion = p.Address
                })
                .ToList();

            dgvProviderSelector.Columns["Id"].Visible = false;
        }

        private void dgvProviderSelector_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var query = db.GetAll_Providers().AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtCode.Text) &&
                long.TryParse(txtCode.Text, out long code))
                query = query.Where(p => p.ProviderCode == code);

            if (!string.IsNullOrWhiteSpace(txtName.Text))
                query = query.Where(p => p.Name.ToLower().Contains(txtName.Text.ToLower()));

            dgvProviderSelector.DataSource = query
                .Select(p => new
                {
                    p.Id,
                    Codigo = p.ProviderCode,
                    Nombre = p.Name,
                    Telefono = p.Phone,
                    Direccion = p.Address
                })
                .ToList();

            dgvProviderSelector.Columns["Id"].Visible = false;
        }

        private void btnLoad_Click(object sender, EventArgs e) => LoadProviders();

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCode.Clear();
            txtName.Clear();
            LoadProviders();
            txtCode.Focus();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvProviderSelector.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un proveedor.");
                return;
            }

            SelectedProviderId = (int)dgvProviderSelector.SelectedRows[0].Cells["Id"].Value;
            SelectedProviderName = dgvProviderSelector.SelectedRows[0].Cells["Nombre"].Value.ToString();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e) => Close();
    }
}