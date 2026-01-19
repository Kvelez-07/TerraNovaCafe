using System;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmCustomers : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();
        private long? LoadedCustomerCode = null;

        public FrmCustomers()
        {
            InitializeComponent();
            Load += FrmCustomers_Load;
        }

        private void FrmCustomers_Load(object sender, EventArgs e) => LoadCustomers();

        private void LoadCustomers()
        {
            var data = db.GetAll_Customers()
                         .Select(c => new
                         {
                             Codigo = c.CustomerCode,
                             Nombre = c.FirstName,
                             Apellido = c.LastName,
                             Direccion = c.Address,
                             Telefono = c.Phone
                         })
                         .ToList();

            dgvCustomers.DataSource = data;
        }

        private void btnLoad_Click(object sender, EventArgs e) => LoadCustomers();

        private void dgvCustomers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvCustomers.Rows[e.RowIndex];

            LoadedCustomerCode = Convert.ToInt64(row.Cells["Codigo"].Value);

            txtCustomerCode.Text = row.Cells["Codigo"].Value?.ToString();
            txtFirstName.Text = row.Cells["Nombre"].Value?.ToString();
            txtLastName.Text = row.Cells["Apellido"].Value?.ToString();
            txtAddress.Text = row.Cells["Direccion"].Value?.ToString();
            txtPhone.Text = row.Cells["Telefono"].Value?.ToString();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text.Trim() == "" ||
                txtLastName.Text.Trim() == "" ||
                txtAddress.Text.Trim() == "" ||
                txtPhone.Text.Trim() == "")
            {
                MessageBox.Show("Todos los campos son obligatorios.");
                return;
            }

            db.Insert_Customer(
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                txtAddress.Text.Trim(),
                txtPhone.Text.Trim()
            );

            db.SaveChanges();

            LoadCustomers();
            ClearForm();

            MessageBox.Show("Cliente creado exitosamente.");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LoadedCustomerCode == null)
            {
                MessageBox.Show("Selecciona un cliente para editar.");
                return;
            }

            db.Update_Customer(
                LoadedCustomerCode.Value,
                txtFirstName.Text.Trim(),
                txtLastName.Text.Trim(),
                txtAddress.Text.Trim(),
                txtPhone.Text.Trim()
            );

            db.SaveChanges();

            LoadCustomers();
            ClearForm();

            MessageBox.Show("Cliente actualizado exitosamente.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LoadedCustomerCode == null)
            {
                MessageBox.Show("Selecciona un cliente para eliminar.");
                return;
            }

            if (MessageBox.Show(
                "¿Seguro que deseas eliminar este cliente?",
                "Eliminar cliente",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                db.Delete_Customer(LoadedCustomerCode.Value);
                db.SaveChanges();

                LoadCustomers();
                ClearForm();

                MessageBox.Show("Cliente eliminado exitosamente.");
            }
            catch (EntityCommandExecutionException ex)
            {
                if (ex.InnerException is SqlException sqlEx &&
                    sqlEx.Number == 50006)
                {
                    MessageBox.Show(
                        "No se puede eliminar el cliente porque tiene facturas registradas.",
                        "Cliente en uso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                    return;
                }

                MessageBox.Show("Error al eliminar cliente en uso.", "Error");
            }
        }

        private void ClearForm()
        {
            LoadedCustomerCode = null;
            txtCustomerCode.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            txtCustomerCode.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string codeFilter = txtCustomerCode.Text.Trim();
            string firstNameFilter = txtFirstName.Text.Trim().ToLower();
            string lastNameFilter = txtLastName.Text.Trim().ToLower();
            string addressFilter = txtAddress.Text.Trim().ToLower();
            string phoneFilter = txtPhone.Text.Trim().ToLower();

            var query = db.GetAll_Customers().AsQueryable();

            if (!string.IsNullOrWhiteSpace(codeFilter))
            {
                if (long.TryParse(codeFilter, out long customerCode))
                    query = query.Where(c => c.CustomerCode == customerCode);
                else
                {
                    MessageBox.Show("El código debe ser numérico.");
                    return;
                }
            }

            if (!string.IsNullOrWhiteSpace(firstNameFilter))
                query = query.Where(c => c.FirstName.ToLower().Contains(firstNameFilter));

            if (!string.IsNullOrWhiteSpace(lastNameFilter))
                query = query.Where(c => c.LastName.ToLower().Contains(lastNameFilter));

            if (!string.IsNullOrWhiteSpace(addressFilter))
                query = query.Where(c => c.Address.ToLower().Contains(addressFilter));

            if (!string.IsNullOrWhiteSpace(phoneFilter))
                query = query.Where(c => c.Phone.ToLower().Contains(phoneFilter));

            var data = query
                .Select(c => new
                {
                    Codigo = c.CustomerCode,
                    Nombre = c.FirstName,
                    Apellido = c.LastName,
                    Direccion = c.Address,
                    Telefono = c.Phone
                })
                .ToList();

            dgvCustomers.DataSource = data;
        }
    }
}
