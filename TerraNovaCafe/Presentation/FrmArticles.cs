using System;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmArticles : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();
        private long? LoadedArticleCode = null;
        private int? selectedFamilyId = null;

        public FrmArticles()
        {
            InitializeComponent();
            Load += FrmArticles_Load;
        }

        private void FrmArticles_Load(object sender, EventArgs e) => LoadArticles();

        private void LoadArticles()
        {
            dgvArticles.Columns.Clear();
            dgvArticles.AutoGenerateColumns = true;

            dgvArticles.DataSource = db.GetAll_Articles()
                .Select(a => new
                {
                    Codigo = a.ArticleCode,
                    Nombre = a.Name,
                    Descripcion = a.Description,
                    Precio = a.Price,
                    Familia = a.FamilyName,
                    IdFamilia = a.FamilyId,
                    Stock = a.Stock
                })
                .ToList();

            if (dgvArticles.Columns["IdFamilia"] != null)
                dgvArticles.Columns["IdFamilia"].Visible = false;
        }

        private void ClearForm()
        {
            LoadedArticleCode = null;
            selectedFamilyId = null;

            txtArticleCode.Clear();
            txtArticle.Clear();
            txtDescription.Clear();
            txtPrice.Clear();
            txtStock.Clear();
            txtFamily.Clear();

            txtArticle.Focus();
        }

        private void dgvArticles_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvArticles.Rows[e.RowIndex];

            LoadedArticleCode = Convert.ToInt64(row.Cells["Codigo"].Value);

            txtArticleCode.Text = row.Cells["Codigo"].Value.ToString();
            txtArticle.Text = row.Cells["Nombre"].Value.ToString();
            txtDescription.Text = row.Cells["Descripcion"].Value.ToString();
            txtPrice.Text = row.Cells["Precio"].Value.ToString();
            txtStock.Text = row.Cells["Stock"].Value.ToString();

            selectedFamilyId = Convert.ToInt32(row.Cells["IdFamilia"].Value);
            txtFamily.Text = row.Cells["Familia"].Value.ToString();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtArticle.Text))
            {
                MessageBox.Show("El nombre es obligatorio.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price))
            {
                MessageBox.Show("Precio inválido.");
                return;
            }

            if (!int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Stock inválido.");
                return;
            }

            if (!selectedFamilyId.HasValue)
            {
                MessageBox.Show("Selecciona una familia.");
                return;
            }

            db.Insert_Article(
                txtArticle.Text.Trim(),
                txtDescription.Text.Trim(),
                price,
                selectedFamilyId.Value,
                stock
            );

            db.SaveChanges();
            LoadArticles();
            ClearForm();

            MessageBox.Show("Artículo creado correctamente.");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LoadedArticleCode == null)
            {
                MessageBox.Show("Selecciona un artículo para editar.");
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, out decimal price) ||
                !int.TryParse(txtStock.Text, out int stock))
            {
                MessageBox.Show("Precio o stock inválido.");
                return;
            }

            db.Update_Article(
                LoadedArticleCode.Value,
                txtArticle.Text.Trim(),
                txtDescription.Text.Trim(),
                price,
                selectedFamilyId.Value,
                stock
            );

            db.SaveChanges();
            LoadArticles();
            ClearForm();

            MessageBox.Show("Artículo actualizado correctamente.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LoadedArticleCode == null)
            {
                MessageBox.Show("Selecciona un artículo para eliminar.");
                return;
            }

            if (MessageBox.Show(
                "¿Seguro que deseas eliminar este artículo?",
                "Eliminar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                db.Delete_Article(LoadedArticleCode.Value);
                db.SaveChanges();

                LoadArticles();
                ClearForm();

                MessageBox.Show("Artículo eliminado correctamente.");
            }
            catch (EntityCommandExecutionException ex)
            {
                if (ex.InnerException is SqlException sqlEx && sqlEx.Number == 50003)
                {
                    MessageBox.Show(
                        "El artículo está en uso y no puede eliminarse.",
                        "Artículo en uso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    MessageBox.Show("Error al eliminar el artículo.", "Error");
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string codeText = txtArticleCode.Text.Trim();
            string nameText = txtArticle.Text.Trim().ToLower();

            var data = db.GetAll_Articles().ToList();

            if (!string.IsNullOrEmpty(codeText) && long.TryParse(codeText, out long code))
                data = data.Where(a => a.ArticleCode == code).ToList();

            if (!string.IsNullOrEmpty(nameText))
                data = data.Where(a => a.Name.ToLower().Contains(nameText)).ToList();

            if (selectedFamilyId.HasValue)
                data = data.Where(a => a.FamilyId == selectedFamilyId.Value).ToList();

            dgvArticles.DataSource = data.Select(a => new
            {
                Codigo = a.ArticleCode,
                Nombre = a.Name,
                Descripcion = a.Description,
                Precio = a.Price,
                Familia = a.FamilyName,
                IdFamilia = a.FamilyId,
                Stock = a.Stock
            }).ToList();

            if (dgvArticles.Columns.Contains("IdFamilia"))
                dgvArticles.Columns["IdFamilia"].Visible = false;
        }

        private void btnLoad_Click(object sender, EventArgs e) => LoadArticles();
        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

        private void btnSelectFamily_Click(object sender, EventArgs e)
        {
            using (FrmSelectFamily frm = new FrmSelectFamily())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    selectedFamilyId = frm.SelectedFamilyId;
                    txtFamily.Text = frm.SelectedFamilyName;
                }
            }
        }
    }
}
