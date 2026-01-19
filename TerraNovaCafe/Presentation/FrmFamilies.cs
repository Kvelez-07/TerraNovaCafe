using System;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmFamilies : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();
        private long? LoadedFamilyCode = null;

        public FrmFamilies()
        {
            InitializeComponent();
            Load += FrmFamilies_Load;
        }

        private void FrmFamilies_Load(object sender, EventArgs e) => LoadFamilies();

        private void LoadFamilies()
        {
            dgvFamilies.DataSource = db.GetAll_Families()
                .Select(f => new
                {
                    Codigo = f.FamilyCode,
                    Nombre = f.Name
                })
                .ToList();

            if (dgvFamilies.Columns.Contains("Id"))
                dgvFamilies.Columns["Id"].Visible = false;
        }

        private void ClearForm()
        {
            LoadedFamilyCode = null;
            txtFamilyCode.Clear();
            txtFamily.Clear();
            txtFamily.Focus();
        }

        private void dgvFamilies_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvFamilies.Rows[e.RowIndex];

            LoadedFamilyCode = Convert.ToInt64(row.Cells["Codigo"].Value);

            txtFamilyCode.Text = LoadedFamilyCode.ToString();
            txtFamily.Text = row.Cells["Nombre"].Value?.ToString();
        }

        private void dgvFamilies_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvFamilies.Rows[e.RowIndex];

            LoadedFamilyCode = Convert.ToInt64(row.Cells["Codigo"].Value);
            txtFamilyCode.Text = LoadedFamilyCode.ToString();
            txtFamily.Text = row.Cells["Nombre"].Value?.ToString();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFamily.Text))
            {
                MessageBox.Show("El nombre de la familia no puede estar vacío.");
                return;
            }

            db.Insert_Family(txtFamily.Text.Trim());
            db.SaveChanges();

            LoadFamilies();
            ClearForm();
            MessageBox.Show("Familia creada correctamente.");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LoadedFamilyCode == null)
            {
                MessageBox.Show("Selecciona una familia para editar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFamily.Text))
            {
                MessageBox.Show("El nombre no puede estar vacío.");
                return;
            }

            db.Update_Family(
                LoadedFamilyCode.Value,
                txtFamily.Text.Trim()
            );
            db.SaveChanges();

            LoadFamilies();
            ClearForm();
            MessageBox.Show("Familia actualizada correctamente.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LoadedFamilyCode == null)
            {
                MessageBox.Show("Selecciona una familia para eliminar.");
                return;
            }

            if (MessageBox.Show(
                "¿Eliminar esta familia?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                db.Delete_Family(LoadedFamilyCode.Value);
                db.SaveChanges();

                LoadFamilies();
                ClearForm();
                MessageBox.Show("Familia eliminada.");
            }
            catch (EntityCommandExecutionException ex)
            {
                if (ex.InnerException is SqlException)
                {
                    MessageBox.Show(
                        "No se puede eliminar la familia porque tiene artículos asociados.",
                        "Familia en uso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string codeText = txtFamilyCode.Text.Trim();
            string nameText = txtFamily.Text.Trim();

            var families = db.GetAll_Families().ToList();

            if (!string.IsNullOrEmpty(codeText) && long.TryParse(codeText, out long familyCode))
                families = families.Where(f => f.FamilyCode == familyCode).ToList();

            if (!string.IsNullOrEmpty(nameText))
                families = families.Where(f => f.Name.ToLower().Contains(nameText.ToLower())).ToList();

            dgvFamilies.DataSource = families
                .Select(f => new
                {
                    Codigo = f.FamilyCode,
                    Nombre = f.Name
                })
                .ToList();
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();
        private void btnLoad_Click(object sender, EventArgs e) => LoadFamilies();
    }
}
