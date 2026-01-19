using System;
using System.Data.Entity.Core;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmEditPurchase : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();

        private readonly int purchaseId;
        private int? selectedProviderId;
        private int? selectedUserId;
        private int? selectedArticleId;
        private decimal selectedArticlePrice;
        private bool LoadedCanceled = false;

        public FrmEditPurchase(int id)
        {
            purchaseId = id;
            InitializeComponent();

            dgvDetails.KeyDown += dgvDetails_KeyDown;
            FormClosing += FrmEditPurchase_FormClosing;
        }

        private void FrmEditPurchase_Load(object sender, EventArgs e)
        {
            LoadCombos();
            SetupGrid();
            LoadPurchaseHeader();
            LoadPurchaseDetails();
        }

        private void LoadCombos()
        {
            cbxCurrency.DataSource = db.Currencies.ToList();
            cbxCurrency.DisplayMember = "Name";
            cbxCurrency.ValueMember = "Id";

            cbxPaymentType.DataSource = db.PaymentTypes.ToList();
            cbxPaymentType.DisplayMember = "Name";
            cbxPaymentType.ValueMember = "Id";
        }

        private void LoadPurchaseHeader()
        {
            var purchase = db.Purchases.FirstOrDefault(x => x.Id == purchaseId);
            if (purchase == null) return;

            LoadedCanceled = purchase.Canceled ?? false;

            txtPurchaseId.Text = purchase.Id.ToString();
            txtPurchaseNumber.Text = purchase.PurchaseNumber.ToString();

            selectedProviderId = purchase.ProviderId;
            txtProvider.Text = purchase.Providers.Name;

            selectedUserId = purchase.UserId;
            txtUser.Text = purchase.AppUsers.UserName;

            cbxCurrency.SelectedValue = purchase.CurrencyId;
            cbxPaymentType.SelectedValue = purchase.PaymentTypeId;

            txtSubtotal.Text = purchase.Subtotal.ToString("0.00");
            txtDiscount.Text = purchase.Discount.ToString("0.00");
            txtIVA.Text = purchase.IVA.ToString("0.00");
            txtTotal.Text = purchase.Total.ToString("0.00");

            ApplyCanceledState();
        }

        private void ApplyCanceledState()
        {
            bool editable = !LoadedCanceled;

            btnSelectProvider.Enabled = editable;
            btnSelectUser.Enabled = editable;
            cbxCurrency.Enabled = editable;
            cbxPaymentType.Enabled = editable;
            btnSaveHeader.Enabled = editable;

            btnSelectArticle.Enabled = editable;
            btnAddDetail.Enabled = editable;
            btnDeleteDetail.Enabled = editable;
            dgvDetails.Enabled = editable;

            btnCancel.Enabled = editable;
            btnRestore.Enabled = !editable;
        }

        private void SetupGrid()
        {
            dgvDetails.Columns.Clear();
            dgvDetails.AllowUserToAddRows = false;
            dgvDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDetails.MultiSelect = false;

            dgvDetails.Columns.Add("DetailId", "ID");
            dgvDetails.Columns.Add("ArticleId", "ArticleId");
            dgvDetails.Columns.Add("ArticleName", "Artículo");
            dgvDetails.Columns.Add("Quantity", "Cantidad");
            dgvDetails.Columns.Add("Price", "Precio");
            dgvDetails.Columns.Add("DiscountPct", "Desc %");
            dgvDetails.Columns.Add("DiscountAmount", "Descuento");
            dgvDetails.Columns.Add("IVA", "IVA");
            dgvDetails.Columns.Add("LineTotal", "Total");

            dgvDetails.Columns["DetailId"].Visible = false;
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
                Text = "Eliminar",
                HeaderText = "Acción",
                UseColumnTextForButtonValue = true
            });
        }

        private void LoadPurchaseDetails()
        {
            dgvDetails.Rows.Clear();

            var details = db.PurchaseDetails
                .Where(d => d.PurchaseId == purchaseId)
                .ToList();

            foreach (var d in details)
            {
                decimal price = d.Price ?? 0m;
                decimal discount = d.Discount;
                decimal subtotal = price * d.Quantity;

                decimal discountPct = subtotal > 0
                    ? Math.Round((discount / subtotal) * 100m, 2)
                    : 0m;

                dgvDetails.Rows.Add(
                    d.Id,
                    d.ArticleId,
                    d.Articles.Name,
                    d.Quantity,
                    price,
                    discountPct,
                    discount,
                    d.IVA,
                    d.LineTotal ?? 0m
                );
            }

            UpdateHeaderTotalsFromGrid();
        }

        private void UpdateHeaderTotalsFromGrid()
        {
            decimal subtotal = 0m;
            decimal discount = 0m;
            decimal iva = 0m;
            decimal total = 0m;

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

        private void btnSelectProvider_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmSelectProvider())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    selectedProviderId = frm.SelectedProviderId;
                    txtProvider.Text = frm.SelectedProviderName;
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
                    txtUser.Text = frm.SelectedUserName;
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
                    selectedArticlePrice = frm.SelectedPrice;

                    txtArticle.Text = frm.SelectedArticleName;
                    txtPrice.Text = selectedArticlePrice.ToString("0.00");
                }
            }
        }

        private void btnAddDetail_Click(object sender, EventArgs e)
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

            try
            {
                db.Insert_PurchaseDetail(
                    purchaseId,
                    selectedArticleId.Value,
                    qty,
                    discountPct
                );

                db.SaveChanges();
                LoadPurchaseDetails();

                txtQuantity.Clear();
                txtArticle.Clear();
                txtPrice.Text = "0.00";
                nudDiscountPct.Value = 0;
                selectedArticleId = null;
            }
            catch (EntityCommandExecutionException ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message,
                    "No se modifican compras canceladas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnSaveHeader_Click(object sender, EventArgs e) => SaveHeader();

        private void SaveHeader()
        {
            if (selectedProviderId == null)
            {
                MessageBox.Show("Debe seleccionar un proveedor.");
                return;
            }

            if (selectedUserId == null)
            {
                MessageBox.Show("Debe seleccionar un usuario/auditor.");
                return;
            }

            try
            {
                db.Update_Purchase(
                    purchaseId,
                    selectedProviderId.Value,
                    selectedUserId.Value,
                    (int)cbxCurrency.SelectedValue,
                    (int)cbxPaymentType.SelectedValue,
                    Convert.ToDecimal(txtSubtotal.Text),
                    Convert.ToDecimal(txtDiscount.Text),
                    Convert.ToDecimal(txtIVA.Text),
                    Convert.ToDecimal(txtTotal.Text)
                );

                db.SaveChanges();
                MessageBox.Show("Compra guardada correctamente.");
            }
            catch (EntityCommandExecutionException ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message,
                    "Error al guardar compra",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void FrmEditPurchase_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (selectedProviderId != null && selectedUserId != null)
                SaveHeader();
        }

        private void dgvDetails_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dgvDetails.Columns[e.ColumnIndex].Name == "btnDelete")
                DeleteSelectedDetail(e.RowIndex);
        }

        private void dgvDetails_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dgvDetails.SelectedRows.Count > 0)
                DeleteSelectedDetail(dgvDetails.SelectedRows[0].Index);
        }

        private void btnDeleteDetail_Click(object sender, EventArgs e)
        {
            if (dgvDetails.SelectedRows.Count > 0)
                DeleteSelectedDetail(dgvDetails.SelectedRows[0].Index);
        }

        private void DeleteSelectedDetail(int rowIndex)
        {
            int detailId = Convert.ToInt32(
                dgvDetails.Rows[rowIndex].Cells["DetailId"].Value
            );

            try
            {
                db.Delete_PurchaseDetail(detailId);
                db.SaveChanges();
                LoadPurchaseDetails();
            }
            catch (EntityCommandExecutionException ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message,
                    "Operación no permitida",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtArticle.Clear();
            txtQuantity.Clear();
            txtPrice.Text = "0.00";
            nudDiscountPct.Value = 0;

            selectedArticleId = null;
            selectedArticlePrice = 0m;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "¿Cancelar compra?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            ) != DialogResult.Yes)
                return;

            try
            {
                db.Cancel_Purchase(purchaseId);
                db.SaveChanges();

                MessageBox.Show("Compra cancelada correctamente.");

                LoadPurchaseHeader();
                LoadPurchaseDetails();
            }
            catch (EntityCommandExecutionException ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message,
                    "No se pudo cancelar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            LoadedCanceled = true;
            ApplyCanceledState();
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "¿Restaurar compra?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) != DialogResult.Yes)
                return;

            try
            {
                db.Restore_Purchase(purchaseId);
                db.SaveChanges();

                MessageBox.Show("Compra restaurada correctamente.");

                LoadPurchaseHeader();
                LoadPurchaseDetails();
            }
            catch (EntityCommandExecutionException ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message,
                    "No se pudo restaurar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            LoadedCanceled = true;
            ApplyCanceledState();
        }
    }
}