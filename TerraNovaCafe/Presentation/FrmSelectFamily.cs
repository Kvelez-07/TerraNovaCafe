using System;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmSelectFamily : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();

        public int? SelectedFamilyId { get; private set; }
        public string SelectedFamilyName { get; private set; }

        public FrmSelectFamily() => InitializeComponent();

        private void FrmSelectFamily_Load(object sender, EventArgs e) => LoadFamilies();

        private void LoadFamilies()
        {
            dgvFamilySelector.DataSource = db.GetAll_Families()
                .Select(f => new
                {
                    f.Id,
                    Codigo = f.FamilyCode,
                    Nombre = f.Name
                })
                .ToList();

            dgvFamilySelector.Columns["Id"].Visible = false;
        }

        private void dgvFamilySelector_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var query = db.GetAll_Families().AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtCode.Text) &&
                long.TryParse(txtCode.Text, out long code))
                query = query.Where(f => f.FamilyCode == code);

            if (!string.IsNullOrWhiteSpace(txtName.Text))
                query = query.Where(f => f.Name.ToLower().Contains(txtName.Text.ToLower()));

            dgvFamilySelector.DataSource = query
                .Select(f => new
                {
                    f.Id,
                    Codigo = f.FamilyCode,
                    Nombre = f.Name
                })
                .ToList();

            dgvFamilySelector.Columns["Id"].Visible = false;
        }

        private void btnLoad_Click(object sender, EventArgs e) => LoadFamilies();

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCode.Clear();
            txtName.Clear();
            LoadFamilies();
            txtCode.Focus();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvFamilySelector.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione una familia.");
                return;
            }

            SelectedFamilyId = (int)dgvFamilySelector.SelectedRows[0].Cells["Id"].Value;
            SelectedFamilyName = dgvFamilySelector.SelectedRows[0].Cells["Nombre"].Value.ToString();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e) => Close();
    }
}
