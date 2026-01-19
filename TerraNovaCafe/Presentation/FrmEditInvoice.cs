using System;
using System.Data.Entity.Core;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmEditInvoice : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();

        private readonly int invoiceId;
        private int? selectedCustomerId;
        private int? selectedUserId;
        private int? selectedArticleId;
        private decimal selectedArticlePrice;
        private int selectedArticleStock;
        private bool LoadedCanceled = false;

        public FrmEditInvoice(int id)
        {
            invoiceId = id;
            InitializeComponent();

            dgvDetails.KeyDown += dgvDetails_KeyDown;
            FormClosing += FrmEditInvoice_FormClosing;
        }

        private void FrmEditInvoice_Load(object sender, EventArgs e)
        {
            LoadCombos();
            SetupGrid();
            LoadInvoiceHeader();
            LoadInvoiceDetails();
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

        private void LoadInvoiceHeader()
        {
            var inv = db.Invoices.FirstOrDefault(x => x.Id == invoiceId);
            if (inv == null) return;

            LoadedCanceled = inv.Canceled ?? false;

            txtInvoiceId.Text = inv.Id.ToString();
            txtInvoiceNumber.Text = inv.InvoiceNumber.ToString();

            selectedCustomerId = inv.CustomerId;
            selectedUserId = inv.UserId;

            txtCustomer.Text = inv.Customers.FirstName;
            txtUser.Text = inv.AppUsers.UserName;

            cbxCurrency.SelectedValue = inv.CurrencyId;
            cbxPaymentType.SelectedValue = inv.PaymentTypeId;

            txtSubtotal.Text = inv.Subtotal.ToString("0.00");
            txtDiscount.Text = inv.Discount.ToString("0.00");
            txtIVA.Text = inv.IVA.ToString("0.00");
            txtTotal.Text = inv.Total.ToString("0.00");

            ApplyCanceledState();
        }

        private void ApplyCanceledState()
        {
            bool editable = !LoadedCanceled;
            btnSelectCustomer.Enabled = editable;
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

        private void LoadInvoiceDetails()
        {
            dgvDetails.Rows.Clear();

            var details = db.InvoiceDetails
                .Where(d => d.InvoiceId == invoiceId)
                .ToList();

            foreach (var d in details)
            {
                decimal subtotal = d.Price * d.Quantity;
                decimal discountPct = subtotal > 0
                    ? Math.Round((d.Discount / subtotal) * 100m, 2)
                    : 0m;

                dgvDetails.Rows.Add(
                    d.Id,
                    d.ArticleId,
                    d.Articles.Name,
                    d.Quantity,
                    d.Price,
                    discountPct,
                    d.Discount,
                    d.IVA,
                    d.LineTotal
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

        private void btnSelectCustomer_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmSelectCustomer())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    selectedCustomerId = frm.SelectedCustomerId;
                    txtCustomer.Text = frm.SelectedCustomerName;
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
                    selectedArticleStock = frm.SelectedStock;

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

            if (qty > selectedArticleStock)
            {
                MessageBox.Show($"Stock insuficiente. Disponible: {selectedArticleStock}");
                return;
            }

            decimal discountPct = nudDiscountPct.Value;

            try
            {
                db.Insert_InvoiceDetail(
                    invoiceId,
                    selectedArticleId.Value,
                    qty,
                    discountPct
                );

                db.SaveChanges();
                LoadInvoiceDetails();

                txtQuantity.Clear();
                nudDiscountPct.Value = 0;
                selectedArticleId = null;
            }
            catch (EntityCommandExecutionException ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message,
                    "No se modifican facturas canceladas",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void btnSaveHeader_Click(object sender, EventArgs e) => SaveHeader();

        private void SaveHeader()
        {
            try
            {
                db.Update_Invoice(
                    invoiceId,
                    selectedCustomerId,
                    selectedUserId,
                    (int)cbxCurrency.SelectedValue,
                    (int)cbxPaymentType.SelectedValue,
                    Convert.ToDecimal(txtSubtotal.Text),
                    Convert.ToDecimal(txtDiscount.Text),
                    Convert.ToDecimal(txtIVA.Text),
                    Convert.ToDecimal(txtTotal.Text)
                );

                db.SaveChanges();
                MessageBox.Show("Factura guardada correctamente.");
            }
            catch (EntityCommandExecutionException ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message,
                    "Error al guardar factura",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }

        private void FrmEditInvoice_FormClosing(object sender, FormClosingEventArgs e) => SaveHeader();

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
                db.Delete_InvoiceDetail(detailId);
                db.SaveChanges();
                LoadInvoiceDetails();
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
            selectedArticleStock = 0;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show(
                "¿Cancelar factura?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            ) != DialogResult.Yes)
                return;

            try
            {
                db.Cancel_Invoice(invoiceId);
                db.SaveChanges();

                LoadInvoiceHeader();
                LoadInvoiceDetails();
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
                "¿Restaurar factura?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) != DialogResult.Yes)
                return;

            try
            {
                db.Restore_Invoice(invoiceId);
                db.SaveChanges();

                LoadInvoiceHeader();
                LoadInvoiceDetails();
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

            LoadedCanceled = false;
            ApplyCanceledState();
        }
    }
}
