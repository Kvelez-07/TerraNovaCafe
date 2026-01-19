using System;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmSelectArticle : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();

        private int? selectedFamilyId = null;

        public int? SelectedArticleId { get; private set; }
        public string SelectedArticleName { get; private set; }
        public decimal SelectedPrice { get; private set; }
        public int SelectedStock { get; private set; }

        public FrmSelectArticle() => InitializeComponent();

        private void FrmSelectArticle_Load(object sender, EventArgs e) => LoadArticles();

        private void LoadArticles()
        {
            dgvArticleSelector.DataSource = db.GetAll_Articles()
                .Select(a => new
                {
                    a.Id,
                    Codigo = a.ArticleCode,
                    Nombre = a.Name,
                    Precio = a.Price,
                    Stock = a.Stock,
                    Familia = a.FamilyName
                })
                .ToList();

            dgvArticleSelector.Columns["Id"].Visible = false;
        }

        private void dgvArticleSelector_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var query = db.GetAll_Articles().AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtCode.Text) &&
                long.TryParse(txtCode.Text, out long code))
                query = query.Where(a => a.ArticleCode == code);

            if (!string.IsNullOrWhiteSpace(txtName.Text))
                query = query.Where(a => a.Name.ToLower().Contains(txtName.Text.ToLower()));

            if (selectedFamilyId.HasValue)
                query = query.Where(a => a.FamilyId == selectedFamilyId.Value);

            dgvArticleSelector.DataSource = query
                .Select(a => new
                {
                    a.Id,
                    Codigo = a.ArticleCode,
                    Nombre = a.Name,
                    Precio = a.Price,
                    Stock = a.Stock,
                    Familia = a.FamilyName
                })
                .ToList();

            dgvArticleSelector.Columns["Id"].Visible = false;
        }

        private void btnLoad_Click(object sender, EventArgs e) => LoadArticles();

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtCode.Clear();
            txtName.Clear();
            txtFamily.Clear();
            selectedFamilyId = null;
            LoadArticles();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgvArticleSelector.SelectedRows.Count == 0)
            {
                MessageBox.Show("Seleccione un artículo.");
                return;
            }

            var row = dgvArticleSelector.SelectedRows[0];

            SelectedArticleId = (int)row.Cells["Id"].Value;
            SelectedArticleName = row.Cells["Nombre"].Value.ToString();
            SelectedPrice = Convert.ToDecimal(row.Cells["Precio"].Value);
            SelectedStock = Convert.ToInt32(row.Cells["Stock"].Value);

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e) => Close();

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
