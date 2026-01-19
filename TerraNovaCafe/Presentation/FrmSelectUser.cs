using System;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmSelectUser : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();

        public int SelectedUserId { get; private set; }
        public string SelectedUserName { get; private set; }

        public FrmSelectUser() => InitializeComponent();

        private void FrmSelectUser_Load(object sender, EventArgs e) => LoadUsers();

        private void dgvUserSelector_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void LoadUsers()
        {
            dgvUserSelector.DataSource = db.GetAll_AppUsers()
                .Select(u => new
                {
                    u.Id,
                    Codigo = u.UserCode,
                    Nombre = u.FirstName + " " + u.LastName,
                    Usuario = u.UserName,
                    Rol = u.RoleName
                })
                .ToList();

            dgvUserSelector.Columns["Id"].Visible = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var query = db.GetAll_AppUsers().AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtCode.Text) &&
                long.TryParse(txtCode.Text, out long code))
                query = query.Where(u => u.UserCode == code);

            if (!string.IsNullOrWhiteSpace(txtName.Text))
                query = query.Where(u =>
                    (u.FirstName + " " + u.LastName)
                    .ToLower().Contains(txtName.Text.ToLower())
                );

            if (!string.IsNullOrWhiteSpace(txtUsername.Text))
                query = query.Where(u =>
                    u.UserName.ToLower().Contains(txtUsername.Text.ToLower())
                );

            dgvUserSelector.DataSource = query
                .Select(u => new
                {
                    u.Id,
                    Codigo = u.UserCode,
                    Nombre = u.FirstName + " " + u.LastName,
                    Usuario = u.UserName,
                    Rol = u.RoleName
                })
                .ToList();

            dgvUserSelector.Columns["Id"].Visible = false;
        }

        private void btnLoad_Click(object sender, EventArgs e) => LoadUsers();

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCode.Clear();
            txtName.Clear();
            txtUsername.Clear();
            LoadUsers();
            txtCode.Focus();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvUserSelector.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un usuario.");
                return;
            }

            var row = dgvUserSelector.SelectedRows[0];

            SelectedUserId = (int)row.Cells["Id"].Value;
            SelectedUserName = row.Cells["Nombre"].Value.ToString();

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e) => Close();
    }
}
