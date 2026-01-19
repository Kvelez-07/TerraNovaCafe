using System;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmSelectCustomer : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();

        public int? SelectedCustomerId { get; private set; }

        public string SelectedCustomerName { get; private set; }

        public FrmSelectCustomer() => InitializeComponent();

        private void FrmSelectCustomer_Load(object sender, EventArgs e) => LoadCustomers();

        private void LoadCustomers()
        {
            dgvCustomerSelector.DataSource = db.GetAll_Customers()
                .Select(c => new
                {
                    c.Id,
                    Codigo = c.CustomerCode,
                    Nombre = c.FirstName + " " + c.LastName,
                    Telefono = c.Phone,
                    Direccion = c.Address,
                    Default = c.IsDefault
                })
                .OrderBy(c => c.Codigo)
                .ToList();

            dgvCustomerSelector.Columns["Id"].Visible = false;
        }

        private void dgvCustomerSelector_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string code = txtCode.Text.Trim();
            string name = txtName.Text.Trim().ToLower();

            var query = db.GetAll_Customers().AsQueryable();

            if (!string.IsNullOrEmpty(code) && long.TryParse(code, out long customerCode))
                query = query.Where(c => c.CustomerCode == customerCode);

            if (!string.IsNullOrEmpty(name))
                query = query.Where(c =>
                    (c.FirstName + " " + c.LastName).ToLower().Contains(name)
                );

            dgvCustomerSelector.DataSource = query
                .Select(c => new
                {
                    c.Id,
                    Codigo = c.CustomerCode,
                    Nombre = c.FirstName + " " + c.LastName,
                    Telefono = c.Phone,
                    Direccion = c.Address,
                    Default = c.IsDefault
                })
                .ToList();
        }

        private void btnLoad_Click(object sender, EventArgs e) => LoadCustomers();

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCode.Clear();
            txtName.Clear();
            LoadCustomers();
            txtCode.Focus();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvCustomerSelector.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un cliente.");
                return;
            }

            SelectedCustomerId = (int)dgvCustomerSelector.SelectedRows[0].Cells["Id"].Value;
            SelectedCustomerName = dgvCustomerSelector.SelectedRows[0].Cells["Nombre"].Value.ToString();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e) => Close();
    }
}
