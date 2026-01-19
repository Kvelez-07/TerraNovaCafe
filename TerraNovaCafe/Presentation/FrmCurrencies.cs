using System;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmCurrencies : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();
        private long? LoadedCurrencyCode = null;

        public FrmCurrencies()
        {
            InitializeComponent();
            Load += FrmCurrencies_Load;
        }

        private void FrmCurrencies_Load(object sender, EventArgs e) => LoadCurrencies();

        private void LoadCurrencies()
        {
            dgvCurrencies.DataSource = db.GetAll_Currencies()
                .Select(c => new
                {
                    Codigo = c.CurrencyCode,
                    Nombre = c.Name,
                    Principal = (bool)c.IsPrimary ? "Si" : "No"
                })
                .ToList();
        }

        private void ClearForm()
        {
            LoadedCurrencyCode = null;
            txtCurrencyCode.Clear();
            txtCurrency.Clear();
            chkPrimary.Checked = false;
            txtCurrency.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();
        private void btnLoad_Click(object sender, EventArgs e) => LoadCurrencies();

        private void dgvCurrencies_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvCurrencies.Rows[e.RowIndex];

            LoadedCurrencyCode = Convert.ToInt64(row.Cells["Codigo"].Value);
            txtCurrencyCode.Text = row.Cells["Codigo"].Value.ToString();
            txtCurrency.Text = row.Cells["Nombre"].Value.ToString();

            chkPrimary.Checked = row.Cells["Principal"].Value.ToString() == "Si";
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCurrency.Text))
            {
                MessageBox.Show("El nombre de la moneda es obligatorio.");
                return;
            }

            db.Insert_Currency(txtCurrency.Text.Trim(), chkPrimary.Checked);
            db.SaveChanges();

            LoadCurrencies();
            ClearForm();

            MessageBox.Show("Moneda creada correctamente.");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LoadedCurrencyCode == null)
            {
                MessageBox.Show("Selecciona una moneda para editar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtCurrency.Text))
            {
                MessageBox.Show("El nombre no puede estar vacío.");
                return;
            }

            db.Update_Currency(
                LoadedCurrencyCode.Value,
                txtCurrency.Text.Trim(),
                chkPrimary.Checked
            );

            db.SaveChanges();
            LoadCurrencies();
            ClearForm();

            MessageBox.Show("Moneda actualizada correctamente.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LoadedCurrencyCode == null)
            {
                MessageBox.Show("Selecciona una moneda para eliminar.");
                return;
            }

            if (MessageBox.Show(
                "¿Seguro que deseas eliminar esta moneda?",
                "Eliminar moneda",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                db.Delete_Currency(LoadedCurrencyCode.Value);
                db.SaveChanges();

                LoadCurrencies();
                ClearForm();

                MessageBox.Show("Moneda eliminada correctamente.");
            }
            catch (EntityCommandExecutionException ex)
            {
                if (ex.InnerException is SqlException sqlEx && sqlEx.Number == 50007)
                {
                    MessageBox.Show(
                        "La moneda está en uso y no puede eliminarse.",
                        "Moneda en uso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    MessageBox.Show("Error al eliminar la moneda.", "Error");
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string codeText = txtCurrencyCode.Text.Trim();
            string nameText = txtCurrency.Text.Trim().ToLower();

            var currencies = db.GetAll_Currencies().ToList();

            if (!string.IsNullOrEmpty(codeText) && long.TryParse(codeText, out long code))
                currencies = currencies.Where(c => c.CurrencyCode == code).ToList();

            if (!string.IsNullOrEmpty(nameText))
                currencies = currencies.Where(c => c.Name.ToLower().Contains(nameText)).ToList();

            if (chkPrimary.Checked)
                currencies = currencies.Where(c => (bool)c.IsPrimary).ToList();

            dgvCurrencies.DataSource = currencies
                .Select(c => new
                {
                    Codigo = c.CurrencyCode,
                    Nombre = c.Name,
                    Principal = (bool)c.IsPrimary ? "Si" : "No"
                })
                .ToList();
        }
    }
}
