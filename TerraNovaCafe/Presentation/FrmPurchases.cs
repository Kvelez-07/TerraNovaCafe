using System;
using System.Data.Entity.Core.Objects;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmPurchases : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();

        private int? selectedProviderId;
        private string selectedProviderName;
        private int? selectedArticleId;
        private string selectedArticleName;
        private decimal selectedArticlePrice;
        private int? selectedUserId;
        private string selectedUserName;

        public FrmPurchases()
        {
            InitializeComponent();
            dgvDetails.KeyDown += dgvDetails_KeyDown;
        }

        private void FrmPurchases_Load(object sender, EventArgs e)
        {
            LoadPaymentTypes();
            LoadCurrencies();

            if (dgvDetails.Columns.Count == 0)
                SetupGrid();

            dgvDetails.AllowUserToAddRows = false;
        }

        private void SetupGrid()
        {
            dgvDetails.Columns.Clear();

            dgvDetails.Columns.Add("ArticleId", "ID");
            dgvDetails.Columns.Add("ArticleName", "Artículo");
            dgvDetails.Columns.Add("Quantity", "Cantidad");
            dgvDetails.Columns.Add("Price", "Precio");
            dgvDetails.Columns.Add("DiscountPct", "Desc %");
            dgvDetails.Columns.Add("DiscountAmount", "Descuento");
            dgvDetails.Columns.Add("IVA", "IVA 13%");
            dgvDetails.Columns.Add("LineTotal", "Total Línea");

            dgvDetails.Columns["ArticleId"].Visible = false;

            dgvDetails.Columns["Quantity"].ValueType = typeof(int);
            dgvDetails.Columns["Price"].ValueType = typeof(decimal);
            dgvDetails.Columns["DiscountPct"].ValueType = typeof(decimal);
            dgvDetails.Columns["DiscountAmount"].ValueType = typeof(decimal);
            dgvDetails.Columns["IVA"].ValueType = typeof(decimal);
            dgvDetails.Columns["LineTotal"].ValueType = typeof(decimal);

            dgvDetails.Columns.Add(new DataGridViewButtonColumn
            {
                Name = "btnDelete",
                HeaderText = "Acción",
                Text = "Eliminar",
                UseColumnTextForButtonValue = true
            });
        }

        private void LoadPaymentTypes()
        {
            cbxPaymentType.DataSource = db.PaymentTypes.ToList();
            cbxPaymentType.DisplayMember = "Name";
            cbxPaymentType.ValueMember = "Id";
        }

        private void LoadCurrencies()
        {
            cbxCurrency.DataSource = db.Currencies.ToList();
            cbxCurrency.DisplayMember = "Name";
            cbxCurrency.ValueMember = "Id";
        }

        private void btnSelectProvider_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmSelectProvider())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    selectedProviderId = frm.SelectedProviderId;
                    selectedProviderName = frm.SelectedProviderName;
                    txtProvider.Text = selectedProviderName;
                }
            }
        }

        private void btnSelectArticle_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmSelectArticle())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    selectedArticleId = frm.SelectedArticleId;
                    selectedArticleName = frm.SelectedArticleName;
                    selectedArticlePrice = frm.SelectedPrice;
                    txtArticle.Text = selectedArticleName;
                }
            }
        }

        private void btnSelectUser_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmSelectUser())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    selectedUserId = frm.SelectedUserId;
                    selectedUserName = frm.SelectedUserName;
                    txtUser.Text = selectedUserName;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (selectedArticleId == null)
            {
                MessageBox.Show("Seleccione un artículo.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Cantidad inválida.");
                return;
            }

            decimal discountPct = nudDiscountPct.Value;

            decimal subtotal = selectedArticlePrice * qty;
            decimal discountAmount = Math.Round(subtotal * (discountPct / 100m), 2);
            decimal baseAmount = subtotal - discountAmount;
            decimal iva = Math.Round(baseAmount * 0.13m, 2);
            decimal total = baseAmount + iva;

            dgvDetails.Rows.Add(
                selectedArticleId,
                selectedArticleName,
                qty,
                selectedArticlePrice,
                discountPct,
                discountAmount,
                iva,
                total
            );

            CalculateTotals();
            ClearLine();
        }

        private void CalculateTotals()
        {
            decimal subtotal = 0;
            decimal discount = 0;
            decimal iva = 0;
            decimal total = 0;

            foreach (DataGridViewRow row in dgvDetails.Rows)
            {
                if (row.IsNewRow) continue;

                subtotal += Convert.ToDecimal(row.Cells["Price"].Value)
                          * Convert.ToInt32(row.Cells["Quantity"].Value);

                discount += Convert.ToDecimal(row.Cells["DiscountAmount"].Value);
                iva += Convert.ToDecimal(row.Cells["IVA"].Value);
                total += Convert.ToDecimal(row.Cells["LineTotal"].Value);
            }

            txtSubtotal.Text = subtotal.ToString("0.00");
            txtDiscount.Text = discount.ToString("0.00");
            txtIVA.Text = iva.ToString("0.00");
            txtTotal.Text = total.ToString("0.00");
        }

        private void dgvDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDetails.Columns[e.ColumnIndex].Name == "btnDelete")
            {
                dgvDetails.Rows.RemoveAt(e.RowIndex);
                CalculateTotals();
            }
        }

        private void dgvDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dgvDetails.SelectedRows.Count > 0)
            {
                dgvDetails.Rows.RemoveAt(dgvDetails.SelectedRows[0].Index);
                CalculateTotals();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (selectedProviderId == null)
            {
                MessageBox.Show("Seleccione un proveedor.");
                return;
            }

            if (selectedUserId == null)
            {
                MessageBox.Show("Seleccione un usuario.");
                return;
            }

            if (dgvDetails.Rows.Count == 0)
            {
                MessageBox.Show("Debe agregar artículos.");
                return;
            }

            try
            {
                var newId = new ObjectParameter("NewId", typeof(int));

                db.Insert_Purchase(
                    null,
                    selectedProviderId.Value,
                    selectedUserId.Value,
                    (int)cbxCurrency.SelectedValue,
                    (int)cbxPaymentType.SelectedValue,
                    Convert.ToDecimal(txtSubtotal.Text),
                    Convert.ToDecimal(txtDiscount.Text),
                    Convert.ToDecimal(txtIVA.Text),
                    Convert.ToDecimal(txtTotal.Text),
                    newId
                );

                int purchaseId = (int)newId.Value;

                foreach (DataGridViewRow row in dgvDetails.Rows)
                {
                    if (row.IsNewRow) continue;

                    db.Insert_PurchaseDetail(
                        purchaseId,
                        Convert.ToInt32(row.Cells["ArticleId"].Value),
                        Convert.ToInt32(row.Cells["Quantity"].Value),
                        Convert.ToDecimal(row.Cells["DiscountPct"].Value)
                    );
                }

                db.SaveChanges();
                MessageBox.Show("Compra registrada correctamente.");
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}");
            }
        }

        private void ClearLine()
        {
            txtArticle.Clear();
            txtQuantity.Clear();
            nudDiscountPct.Value = 0;
            selectedArticleId = null;
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

        private void ClearForm()
        {
            dgvDetails.Rows.Clear();
            txtSubtotal.Text = "0.00";
            txtDiscount.Text = "0.00";
            txtIVA.Text = "0.00";
            txtTotal.Text = "0.00";
            txtProvider.Clear();
            txtUser.Clear();
            selectedProviderId = null;
            selectedUserId = null;
            ClearLine();
        }

        private void btnEdit_Click(object sender, EventArgs e) => new FrmPurchaseInvoices().ShowDialog();
    }
}
