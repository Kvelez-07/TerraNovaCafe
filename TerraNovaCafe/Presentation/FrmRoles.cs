using System;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmRoles : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();
        private long? LoadedRoleCode = null;

        public FrmRoles()
        {
            InitializeComponent();
            Load += FrmRoles_Load;
        }

        private void FrmRoles_Load(object sender, EventArgs e) => LoadRoles();

        private void LoadRoles()
        {
            dgvRoles.DataSource = db.GetAll_Roles()
                .Select(r => new
                {
                    Codigo = r.RoleCode,
                    Rol = r.Name
                })
                .ToList();
        }

        private void btnLoad_Click(object sender, EventArgs e) => LoadRoles();

        private void ClearForm()
        {
            LoadedRoleCode = null;
            txtRoleCode.Clear();
            txtRole.Clear();
            txtRole.Focus();
        }

        private void dgvRoles_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvRoles.Rows[e.RowIndex];
            LoadedRoleCode = Convert.ToInt64(row.Cells["Codigo"].Value);

            txtRoleCode.Text = LoadedRoleCode.ToString();
            txtRole.Text = row.Cells["Rol"].Value.ToString();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRole.Text))
            {
                MessageBox.Show("El nombre del rol no puede estar vacío.");
                return;
            }

            db.Insert_Role(txtRole.Text.Trim());
            db.SaveChanges();

            LoadRoles();
            ClearForm();
            MessageBox.Show("Rol creado exitosamente.");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LoadedRoleCode == null)
            {
                MessageBox.Show("Selecciona un rol para editar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRole.Text))
            {
                MessageBox.Show("El nombre del rol no puede estar vacío.");
                return;
            }

            db.Update_Role(
                LoadedRoleCode.Value,
                txtRole.Text.Trim()
            );

            db.SaveChanges();
            LoadRoles();
            ClearForm();
            MessageBox.Show("Rol actualizado exitosamente.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LoadedRoleCode == null)
            {
                MessageBox.Show("Selecciona un rol para eliminar.");
                return;
            }

            if (MessageBox.Show(
                "¿Seguro que deseas eliminar este rol?",
                "Eliminar rol",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                db.Delete_Role(LoadedRoleCode.Value);
                db.SaveChanges();
                LoadRoles();
                ClearForm();
                MessageBox.Show("Rol eliminado correctamente.");
            }
            catch (EntityCommandExecutionException ex)
            {
                if (ex.InnerException is SqlException sqlEx && sqlEx.Number == 50001)
                {
                    MessageBox.Show(
                        "El rol está en uso y no puede eliminarse.",
                        "Rol en uso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    MessageBox.Show("Error al eliminar posible rol en uso.", "Error");
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string roleNameText = txtRole.Text.Trim();

            var roles = db.GetAll_Roles().ToList();

            if (!string.IsNullOrEmpty(roleNameText))
                roles = roles.Where(r => r.Name.Contains(roleNameText)).ToList();

            dgvRoles.DataSource = roles.Select(r => new
            {
                Codigo = r.RoleCode,
                Rol = r.Name
            }).ToList();
        }
    }
}
