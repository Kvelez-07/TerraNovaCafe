using System;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmProviders : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();
        private long? LoadedProviderCode = null;

        public FrmProviders()
        {
            InitializeComponent();
            Load += FrmProviders_Load;
        }

        private void FrmProviders_Load(object sender, EventArgs e) => LoadProviders();

        private void dgvProviders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvProviders.Rows[e.RowIndex];

            LoadedProviderCode = Convert.ToInt64(row.Cells["Codigo"].Value);

            txtProviderCode.Text = row.Cells["Codigo"].Value?.ToString();
            txtProvider.Text = row.Cells["Nombre"].Value?.ToString();
            txtAddress.Text = row.Cells["Direccion"].Value?.ToString();
            txtPhone.Text = row.Cells["Telefono"].Value?.ToString();
        }

        private void LoadProviders()
        {
            dgvProviders.DataSource = db.GetAll_Providers()
                .Select(p => new
                {
                    Codigo = p.ProviderCode,
                    Nombre = p.Name,
                    Direccion = p.Address,
                    Telefono = p.Phone
                })
                .ToList();
        }

        private void ClearForm()
        {
            LoadedProviderCode = null;

            txtProviderCode.Clear();
            txtProvider.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            txtProvider.Focus();
        }

        private void dgvProviders_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvProviders.Rows[e.RowIndex];

            LoadedProviderCode = Convert.ToInt64(row.Cells["Codigo"].Value);

            txtProviderCode.Text = row.Cells["Codigo"].Value.ToString();
            txtProvider.Text = row.Cells["Nombre"].Value.ToString();
            txtAddress.Text = row.Cells["Direccion"].Value.ToString();
            txtPhone.Text = row.Cells["Telefono"].Value.ToString();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtProvider.Text.Trim() == "" ||
                txtAddress.Text.Trim() == "" ||
                txtPhone.Text.Trim() == "")
            {
                MessageBox.Show("Todos los campos son obligatorios.");
                return;
            }

            db.Insert_Provider(
                txtProvider.Text.Trim(),
                txtAddress.Text.Trim(),
                txtPhone.Text.Trim()
            );

            db.SaveChanges();
            LoadProviders();
            ClearForm();

            MessageBox.Show("Proveedor creado exitosamente.");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LoadedProviderCode == null)
            {
                MessageBox.Show("Selecciona un proveedor.");
                return;
            }

            db.Update_Provider(
                LoadedProviderCode.Value,
                txtProvider.Text.Trim(),
                txtAddress.Text.Trim(),
                txtPhone.Text.Trim()
            );

            db.SaveChanges();
            LoadProviders();
            ClearForm();

            MessageBox.Show("Proveedor actualizado.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LoadedProviderCode == null)
            {
                MessageBox.Show("Selecciona un proveedor.");
                return;
            }

            if (MessageBox.Show(
                "¿Eliminar proveedor?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                db.Delete_Provider(LoadedProviderCode.Value);
                db.SaveChanges();

                LoadProviders();
                ClearForm();

                MessageBox.Show("Proveedor eliminado.");
            }
            catch (EntityCommandExecutionException ex)
            {
                if (ex.InnerException is SqlException)
                {
                    MessageBox.Show(
                        "No se puede eliminar el proveedor porque tiene compras registradas.",
                        "Proveedor en uso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                MessageBox.Show("Error al eliminar proveedor.");
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void btnLoad_Click(object sender, EventArgs e) => LoadProviders();

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string codeFilter = txtProviderCode.Text.Trim();
            string nameFilter = txtProvider.Text.Trim().ToLower();
            string addressFilter = txtAddress.Text.Trim().ToLower();
            string phoneFilter = txtPhone.Text.Trim().ToLower();

            var query = db.GetAll_Providers().AsQueryable();

            if (!string.IsNullOrWhiteSpace(codeFilter))
            {
                if (long.TryParse(codeFilter, out long code))
                    query = query.Where(p => p.ProviderCode == code);
                else
                {
                    MessageBox.Show("El código debe ser numérico.");
                    return;
                }
            }

            if (!string.IsNullOrWhiteSpace(nameFilter))
                query = query.Where(p => p.Name.ToLower().Contains(nameFilter));

            if (!string.IsNullOrWhiteSpace(addressFilter))
                query = query.Where(p => p.Address.ToLower().Contains(addressFilter));

            if (!string.IsNullOrWhiteSpace(phoneFilter))
                query = query.Where(p => p.Phone.ToLower().Contains(phoneFilter));

            var data = query
                .Select(p => new
                {
                    Codigo = p.ProviderCode,
                    Nombre = p.Name,
                    Direccion = p.Address,
                    Telefono = p.Phone
                })
                .ToList();

            dgvProviders.DataSource = data;
        }
    }
}
