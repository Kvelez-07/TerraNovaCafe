using System;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmExchangeRates : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();
        private long? LoadedExchangeRateCode = null;

        public FrmExchangeRates()
        {
            InitializeComponent();
            Load += FrmExchangeRates_Load;
        }

        private void FrmExchangeRates_Load(object sender, EventArgs e)
        {
            LoadCurrencies();
            LoadExchangeRates();
        }

        private void LoadCurrencies()
        {
            var data = db.GetAll_Currencies()
                         .Select(c => new
                         {
                             Id = c.Id,
                             Nombre = c.Name + " (" + c.CurrencyCode + ")"
                         })
                         .ToList();

            cbxCurrencies.DataSource = data;
            cbxCurrencies.DisplayMember = "Nombre";
            cbxCurrencies.ValueMember = "Id";
        }

        private void LoadExchangeRates()
        {
            dgvExchangeRates.Columns.Clear();
            dgvExchangeRates.AutoGenerateColumns = true;

            dgvExchangeRates.DataSource = db.GetAll_ExchangeRates()
                .Select(er => new
                {
                    Codigo = er.ExchangeRateCode,
                    Moneda = er.CurrencyName,
                    CurrencyId = er.CurrencyId,
                    Tasa = er.Rate,
                    Fecha = er.Date
                })
                .ToList();

            if (dgvExchangeRates.Columns.Contains("CurrencyId"))
                dgvExchangeRates.Columns["CurrencyId"].Visible = false;
        }

        private void ClearForm()
        {
            LoadedExchangeRateCode = null;

            txtExchangeRateCode.Clear();
            txtRate.Clear();
            dtpDate.Value = DateTime.Today;
            cbxCurrencies.SelectedIndex = 0;

            txtRate.Focus();
        }

        private void dgvExchangeRates_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvExchangeRates.Rows[e.RowIndex];

            LoadedExchangeRateCode = Convert.ToInt64(row.Cells["Codigo"].Value);

            txtExchangeRateCode.Text = row.Cells["Codigo"].Value.ToString();
            txtRate.Text = row.Cells["Tasa"].Value.ToString();
            dtpDate.Value = Convert.ToDateTime(row.Cells["Fecha"].Value);
            cbxCurrencies.SelectedValue = Convert.ToInt32(row.Cells["CurrencyId"].Value);
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (cbxCurrencies.SelectedValue == null)
            {
                MessageBox.Show("Selecciona una moneda.");
                return;
            }

            if (!decimal.TryParse(txtRate.Text, out decimal rate))
            {
                MessageBox.Show("La tasa debe ser numérica.");
                return;
            }

            db.Insert_ExchangeRate(
                (int)cbxCurrencies.SelectedValue,
                rate,
                dtpDate.Value
            );

            db.SaveChanges();
            LoadExchangeRates();
            ClearForm();

            MessageBox.Show("Tipo de cambio creado correctamente.");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LoadedExchangeRateCode == null)
            {
                MessageBox.Show("Selecciona un tipo de cambio.");
                return;
            }

            if (!decimal.TryParse(txtRate.Text, out decimal rate))
            {
                MessageBox.Show("La tasa debe ser numérica.");
                return;
            }

            db.Update_ExchangeRate(
                LoadedExchangeRateCode.Value,
                (int)cbxCurrencies.SelectedValue,
                rate,
                dtpDate.Value
            );

            db.SaveChanges();
            LoadExchangeRates();
            ClearForm();

            MessageBox.Show("Tipo de cambio actualizado correctamente.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LoadedExchangeRateCode == null)
            {
                MessageBox.Show("Selecciona un registro.");
                return;
            }

            if (MessageBox.Show(
                "¿Deseas eliminar este tipo de cambio?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            db.Delete_ExchangeRate(LoadedExchangeRateCode.Value);
            db.SaveChanges();

            LoadExchangeRates();
            ClearForm();

            MessageBox.Show("Tipo de cambio eliminado.");
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();
        private void btnLoad_Click(object sender, EventArgs e) => LoadExchangeRates();

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var data = db.GetAll_ExchangeRates().ToList();

            if (!string.IsNullOrWhiteSpace(txtExchangeRateCode.Text))
            {
                if (!long.TryParse(txtExchangeRateCode.Text, out long exchangeCode))
                {
                    MessageBox.Show("El código de tipo de cambio debe ser numérico.");
                    return;
                }

                data = data
                    .Where(er => er.ExchangeRateCode == exchangeCode)
                    .ToList();
            }

            if (cbxCurrencies.SelectedValue != null &&
                int.TryParse(cbxCurrencies.SelectedValue.ToString(), out int currencyId) &&
                currencyId != 0)
            {
                data = data
                    .Where(er => er.CurrencyId == currencyId)
                    .ToList();
            }

            dgvExchangeRates.DataSource = data
                .Select(er => new
                {
                    Codigo = er.ExchangeRateCode,
                    Moneda = er.CurrencyName,
                    CodigoMoneda = er.CurrencyCode,
                    CurrencyId = er.CurrencyId,
                    Tasa = er.Rate,
                    Fecha = er.Date
                })
                .ToList();

            if (dgvExchangeRates.Columns.Contains("CurrencyId"))
                dgvExchangeRates.Columns["CurrencyId"].Visible = false;
        }
    }
}
