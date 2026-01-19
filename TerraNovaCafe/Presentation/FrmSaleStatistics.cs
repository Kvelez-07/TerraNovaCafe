using System;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmSaleStatistics : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();
        private int? selectedFamilyId = null;

        public FrmSaleStatistics()
        {
            InitializeComponent();
            Load += FrmSaleStatistics_Load;
            dgvStatistics.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStatistics.MultiSelect = false;
            dgvStatistics.ReadOnly = true;
            dgvStatistics.AllowUserToAddRows = false;
        }

        private void FrmSaleStatistics_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddDays(-30);
            dtpTo.Value = DateTime.Today;
            chkUseDateFilter.Checked = false;
            chkTop10.Checked = false;
            LoadStatistics();
        }

        private void LoadStatistics()
        {
            DateTime? from = null;
            DateTime? to = null;

            if (chkUseDateFilter.Checked)
            {
                from = dtpFrom.Value.Date;
                to = dtpTo.Value.Date.AddDays(1).AddTicks(-1);
            }

            var data = db.Get_SaleStatistics(
                            from,
                            to,
                            chkTop10.Checked,
                            selectedFamilyId
                        )
                        .AsQueryable();

            if (!string.IsNullOrWhiteSpace(txtArticleCode.Text) &&
                long.TryParse(txtArticleCode.Text, out long code))
            {
                data = data.Where(s => s.StatisticCode == code);
            }

            if (!string.IsNullOrWhiteSpace(txtArticle.Text))
            {
                string name = txtArticle.Text.ToLower();
                data = data.Where(s => s.ArticleName.ToLower().Contains(name));
            }

            dgvStatistics.DataSource = data
                .Select(s => new
                {
                    Codigo = s.StatisticCode,
                    Articulo = s.ArticleName,
                    UnidadesVendidas = s.UnitsSold,
                    StockActual = s.CurrentStock,
                    IngresosBrutos = s.GrossIncome
                })
                .ToList();
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadStatistics();

        private void btnLoad_Click(object sender, EventArgs e) => LoadStatistics();

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtArticle.Clear();
            txtArticleCode.Clear();
            txtFamily.Clear();
            chkUseDateFilter.Checked = false;
            chkTop10.Checked = false;
            selectedFamilyId = null;
            LoadStatistics();
        }

        private void dgvStatistics_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvStatistics.Rows[e.RowIndex];
            txtArticleCode.Text = row.Cells["Codigo"].Value.ToString();
            txtArticle.Text = row.Cells["Articulo"].Value.ToString();
        }

        private void btnSelectFamily_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmSelectFamily())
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
