using System;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmAppUsers : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();
        private long? LoadedUserCode = null;

        public FrmAppUsers()
        {
            InitializeComponent();
            Load += FrmAppUsers_Load;
        }

        private void FrmAppUsers_Load(object sender, EventArgs e)
        {
            LoadRoles();
            LoadUsers();
        }

        private void LoadRoles()
        {
            cbxRole.DataSource = db.GetAll_Roles().ToList();
            cbxRole.DisplayMember = "Name";
            cbxRole.ValueMember = "Id";
        }

        private void LoadUsers()
        {
            dgvAppUsers.DataSource = db.GetAll_AppUsers()
                .Select(u => new
                {
                    Codigo = u.UserCode,
                    Nombre = u.FirstName,
                    Apellido = u.LastName,
                    Usuario = u.UserName,
                    u.Email,
                    Telefono = u.Phone,
                    Direccion = u.Address,
                    Rol = u.RoleName,
                    u.RoleId
                }).ToList();

            dgvAppUsers.Columns["RoleId"].Visible = false;
        }

        private void ClearForm()
        {
            LoadedUserCode = null;
            txtUserCode.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            cbxRole.SelectedIndex = -1;
        }

        private void dgvAppUsers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvAppUsers.Rows[e.RowIndex];

            LoadedUserCode = Convert.ToInt64(row.Cells["Codigo"].Value);

            txtUserCode.Text = row.Cells["Codigo"].Value.ToString();
            txtFirstName.Text = row.Cells["Nombre"].Value?.ToString();
            txtLastName.Text = row.Cells["Apellido"].Value?.ToString();
            txtUsername.Text = row.Cells["Usuario"].Value?.ToString();
            txtEmail.Text = row.Cells["Email"].Value?.ToString();
            txtPhone.Text = row.Cells["Telefono"].Value?.ToString();
            txtAddress.Text = row.Cells["Direccion"].Value?.ToString();
            cbxRole.SelectedValue = row.Cells["RoleId"].Value;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (txtFirstName.Text.Trim() == "" ||
                txtLastName.Text.Trim() == "" ||
                txtUsername.Text.Trim() == "" ||
                txtPassword.Text.Trim() == "" ||
                txtEmail.Text.Trim() == "" ||
                txtPhone.Text.Trim() == "" ||
                txtAddress.Text.Trim() == "")
            {
                MessageBox.Show("Todos los campos son obligatorios.");
                return;
            }

            if (cbxRole.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un rol.");
                return;
            }

            db.Insert_AppUser(
                txtFirstName.Text,
                txtLastName.Text,
                txtUsername.Text,
                txtPassword.Text,
                txtEmail.Text,
                txtPhone.Text,
                txtAddress.Text,
                Convert.ToInt32(cbxRole.SelectedValue)
            );

            db.SaveChanges();
            LoadUsers();
            ClearForm();

            MessageBox.Show("Usuario creado correctamente.");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LoadedUserCode == null)
            {
                MessageBox.Show("Seleccione un usuario.");
                return;
            }

            if (!long.TryParse(txtUserCode.Text, out long newCode))
            {
                MessageBox.Show("Código inválido.");
                return;
            }

            db.Update_AppUser(
                LoadedUserCode.Value,
                txtFirstName.Text,
                txtLastName.Text,
                txtUsername.Text,
                txtPassword.Text,
                txtEmail.Text,
                txtPhone.Text,
                txtAddress.Text,
                Convert.ToInt32(cbxRole.SelectedValue)
            );

            db.SaveChanges();
            LoadUsers();
            ClearForm();

            MessageBox.Show("Usuario actualizado correctamente.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LoadedUserCode == null) return;

            if (MessageBox.Show("¿Eliminar usuario?", "Confirmar",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                db.Delete_AppUser(LoadedUserCode.Value);
                db.SaveChanges();
                LoadUsers();
                ClearForm();
            }
            catch (EntityCommandExecutionException ex)
            {
                if (ex.InnerException is SqlException sql && sql.Number == 50005)
                    MessageBox.Show("Usuario en uso.");
                else MessageBox.Show("Error al eliminar posible usuario en uso.");
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string codeText = txtUserCode.Text.Trim();
            string firstNameText = txtFirstName.Text.Trim();
            string lastNameText = txtLastName.Text.Trim();
            string usernameText = txtUsername.Text.Trim();
            string emailText = txtEmail.Text.Trim();
            string addressText = txtAddress.Text.Trim();
            string roleNameText = cbxRole.Text.Trim();

            var users = db.GetAll_AppUsers().ToList();

            if (!string.IsNullOrEmpty(codeText) && long.TryParse(codeText, out long userCode))
                users = users.Where(u => u.UserCode == userCode).ToList();

            if (!string.IsNullOrEmpty(firstNameText))
                users = users.Where(u => u.FirstName.ToLower().Contains(firstNameText.ToLower())).ToList();

            if (!string.IsNullOrEmpty(lastNameText))
                users = users.Where(u => u.LastName.ToLower().Contains(lastNameText.ToLower())).ToList();

            if (!string.IsNullOrEmpty(usernameText))
                users = users.Where(u => u.UserName.ToLower().Contains(usernameText.ToLower())).ToList();

            if (!string.IsNullOrEmpty(emailText))
                users = users.Where(u => u.Email != null &&
                                         u.Email.ToLower().Contains(emailText.ToLower())).ToList();

            if (!string.IsNullOrEmpty(addressText))
                users = users.Where(u => u.Address != null &&
                                         u.Address.ToLower().Contains(addressText.ToLower())).ToList();

            if (!string.IsNullOrEmpty(roleNameText))
                users = users.Where(u => u.RoleName.ToLower().Contains(roleNameText.ToLower())).ToList();

            dgvAppUsers.DataSource = users.Select(u => new
            {
                Codigo = u.UserCode,
                Nombre = u.FirstName,
                Apellido = u.LastName,
                Usuario = u.UserName,
                u.Email,
                Telefono = u.Phone,
                Direccion = u.Address,
                Rol = u.RoleName,
                u.RoleId
            }).ToList();

            if (dgvAppUsers.Columns.Contains("RoleId"))
                dgvAppUsers.Columns["RoleId"].Visible = false;
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();
        private void btnLoad_Click(object sender, EventArgs e) => LoadUsers();
    }
}
