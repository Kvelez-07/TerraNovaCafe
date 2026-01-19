using System;
using System.Data.Entity.Core;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmSaleInvoices : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();

        private int? LoadedInvoiceId = null;
        private bool LoadedCanceled = false;

        public FrmSaleInvoices()
        {
            InitializeComponent();
            Load += FrmSaleInvoices_Load;

            dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInvoices.MultiSelect = false;
            dgvInvoices.ReadOnly = true;

            dgvInvoices.CellClick += dgvInvoices_CellClick;
        }

        private void FrmSaleInvoices_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today;

            ApplyCanceledState();
            LoadInvoices();
        }

        // 🔒 MÉTODO CLAVE (IGUAL QUE EN SaleHistories)
        private void ApplyCanceledState()
        {
            bool editable = LoadedInvoiceId != null && !LoadedCanceled;

            btnEdit.Enabled = editable;
            btnCancel.Enabled = editable;

            btnRestore.Enabled = LoadedInvoiceId != null && LoadedCanceled;
        }

        private void LoadInvoices()
        {
            dgvInvoices.DataSource = db.GetAll_Invoices()
                .Select(x => new
                {
                    x.Id,
                    Factura = x.InvoiceNumber,
                    Fecha = x.InvoiceDate,
                    Cliente = x.CustomerName,
                    Auditor = x.UserName,
                    Moneda = x.Currency,
                    Pago = x.PaymentType,
                    x.Subtotal,
                    Descuento = x.Discount,
                    x.IVA,
                    x.Total,
                    x.Articulos,
                    Disponible = (bool)x.Canceled ? "No" : "Sí"
                })
                .ToList();

            if (dgvInvoices.Columns["Id"] != null)
                dgvInvoices.Columns["Id"].Visible = false;

            LoadedInvoiceId = null;
            LoadedCanceled = false;
            ApplyCanceledState();
        }

        // 🧠 DETECTA ESTADO CANCELADO
        private void dgvInvoices_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvInvoices.Rows[e.RowIndex];

            LoadedInvoiceId = Convert.ToInt32(row.Cells["Id"].Value);
            LoadedCanceled = row.Cells["Disponible"].Value.ToString() == "No";

            ApplyCanceledState();
        }

        private void btnReload_Click(object sender, EventArgs e) => LoadInvoices();

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string filter = txtSearch.Text.Trim().ToLower();
            var data = db.GetAll_Invoices().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter))
            {
                data = data.Where(x =>
                    x.InvoiceNumber.ToString().Contains(filter) ||
                    x.CustomerName.ToLower().Contains(filter)
                );
            }

            if (chkUseDateFilter.Checked)
            {
                DateTime from = dtpFrom.Value.Date;
                DateTime to = dtpTo.Value.Date.AddDays(1).AddTicks(-1);

                data = data.Where(x =>
                    x.InvoiceDate >= from &&
                    x.InvoiceDate <= to
                );
            }

            dgvInvoices.DataSource = data
                .Select(x => new
                {
                    x.Id,
                    Factura = x.InvoiceNumber,
                    Fecha = x.InvoiceDate,
                    Cliente = x.CustomerName,
                    Auditor = x.UserName,
                    Moneda = x.Currency,
                    Pago = x.PaymentType,
                    x.Subtotal,
                    Descuento = x.Discount,
                    x.IVA,
                    x.Total,
                    x.Articulos,
                    Disponible = (bool)x.Canceled ? "No" : "Sí"
                })
                .ToList();

            dgvInvoices.Columns["Id"].Visible = false;

            LoadedInvoiceId = null;
            LoadedCanceled = false;
            ApplyCanceledState();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LoadedInvoiceId == null)
            {
                MessageBox.Show("Seleccione una factura.");
                return;
            }

            if (LoadedCanceled)
            {
                MessageBox.Show("No se puede editar una factura cancelada.");
                return;
            }

            FrmEditInvoice frm = new FrmEditInvoice(LoadedInvoiceId.Value);
            frm.ShowDialog();

            LoadInvoices();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (LoadedInvoiceId == null)
            {
                MessageBox.Show("Seleccione una factura.");
                return;
            }

            if (LoadedCanceled)
            {
                MessageBox.Show("La factura ya está cancelada.");
                return;
            }

            if (MessageBox.Show(
                "¿Está seguro que desea CANCELAR esta factura?\n\n" +
                "Esta acción devolverá el stock y bloqueará la edición.",
                "Confirmar cancelación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            ) != DialogResult.Yes)
                return;

            try
            {
                db.Cancel_Invoice(LoadedInvoiceId.Value);
                db.SaveChanges();

                MessageBox.Show("Factura cancelada correctamente.");
                LoadInvoices();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (LoadedInvoiceId == null)
            {
                MessageBox.Show("Seleccione una factura.");
                return;
            }

            if (!LoadedCanceled)
            {
                MessageBox.Show("La factura ya está activa.");
                return;
            }

            if (MessageBox.Show(
                "¿Desea RESTAURAR esta factura?\n\n" +
                "El stock será descontado nuevamente.",
                "Confirmar restauración",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) != DialogResult.Yes)
                return;

            try
            {
                db.Restore_Invoice(LoadedInvoiceId.Value);
                db.SaveChanges();

                MessageBox.Show("Factura restaurada correctamente.");
                LoadInvoices();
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
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            chkUseDateFilter.Checked = false;
            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today;

            LoadInvoices();
        }
    }
}
