using System;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmPurchaseInvoices : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();

        private int? LoadedPurchaseId = null;
        private bool LoadedCanceled = false;

        public FrmPurchaseInvoices()
        {
            InitializeComponent();
            Load += FrmPurchaseInvoices_Load;

            dgvPurchases.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPurchases.MultiSelect = false;
            dgvPurchases.ReadOnly = true;

            dgvPurchases.CellClick += dgvPurchases_CellClick;
        }

        private void FrmPurchaseInvoices_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today;

            ApplyCanceledState();
            LoadPurchases();
        }

        private void dgvPurchases_CellContentClick(object sender, DataGridViewCellEventArgs e) { }

        private void ApplyCanceledState()
        {
            bool editable = LoadedPurchaseId != null && !LoadedCanceled;

            btnEdit.Enabled = editable;
            btnCancel.Enabled = editable;
            btnRestore.Enabled = LoadedPurchaseId != null && LoadedCanceled;
        }

        private void LoadPurchases()
        {
            dgvPurchases.DataSource = db.GetAll_Purchases()
                .Select(x => new
                {
                    x.Id,
                    Compra = x.PurchaseNumber,
                    Fecha = x.PurchaseDate,
                    Proveedor = x.Provider,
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

            if (dgvPurchases.Columns["Id"] != null)
                dgvPurchases.Columns["Id"].Visible = false;

            LoadedPurchaseId = null;
            LoadedCanceled = false;
            ApplyCanceledState();
        }

        // 🧠 DETECTA SI ESTÁ CANCELADA
        private void dgvPurchases_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvPurchases.Rows[e.RowIndex];

            LoadedPurchaseId = Convert.ToInt32(row.Cells["Id"].Value);
            LoadedCanceled = row.Cells["Disponible"].Value.ToString() == "No";

            ApplyCanceledState();
        }

        private void btnReload_Click(object sender, EventArgs e) => LoadPurchases();

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            chkUseDateFilter.Checked = false;
            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today;

            LoadPurchases();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string filter = txtSearch.Text.Trim().ToLower();
            var data = db.GetAll_Purchases().AsQueryable();

            if (!string.IsNullOrWhiteSpace(filter))
            {
                data = data.Where(x =>
                    x.PurchaseNumber.ToString().Contains(filter) ||
                    x.Provider.ToLower().Contains(filter)
                );
            }

            if (chkUseDateFilter.Checked)
            {
                DateTime from = dtpFrom.Value.Date;
                DateTime to = dtpTo.Value.Date.AddDays(1).AddTicks(-1);

                data = data.Where(x =>
                    x.PurchaseDate >= from &&
                    x.PurchaseDate <= to
                );
            }

            dgvPurchases.DataSource = data
                .Select(x => new
                {
                    x.Id,
                    Compra = x.PurchaseNumber,
                    Fecha = x.PurchaseDate,
                    Proveedor = x.Provider,
                    Auditor = x.UserName,
                    Moneda = x.Currency,
                    Pago = x.PaymentType,
                    x.Subtotal,
                    Descuento = x.Discount,
                    x.IVA,
                    x.Total,
                    Disponible = (bool)x.Canceled ? "No" : "Sí"
                })
                .ToList();

            dgvPurchases.Columns["Id"].Visible = false;

            LoadedPurchaseId = null;
            LoadedCanceled = false;
            ApplyCanceledState();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LoadedPurchaseId == null)
            {
                MessageBox.Show("Seleccione una compra.");
                return;
            }

            if (LoadedCanceled)
            {
                MessageBox.Show("No se puede editar una compra cancelada.");
                return;
            }

            FrmEditPurchase frm = new FrmEditPurchase(LoadedPurchaseId.Value);
            frm.ShowDialog();

            LoadPurchases();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (LoadedPurchaseId == null)
            {
                MessageBox.Show("Seleccione una compra.");
                return;
            }

            if (LoadedCanceled)
            {
                MessageBox.Show("La compra ya está cancelada.");
                return;
            }

            if (MessageBox.Show(
                "¿Está seguro que desea CANCELAR esta compra?\n\n" +
                "Esta acción ajustará el inventario.",
                "Confirmar cancelación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            ) != DialogResult.Yes)
                return;

            try
            {
                db.Cancel_Purchase(LoadedPurchaseId.Value);
                db.SaveChanges();

                MessageBox.Show("Compra cancelada correctamente.");
                LoadPurchases();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (LoadedPurchaseId == null)
            {
                MessageBox.Show("Seleccione una compra.");
                return;
            }

            if (!LoadedCanceled)
            {
                MessageBox.Show("La compra ya está activa.");
                return;
            }

            if (MessageBox.Show(
                "¿Desea RESTAURAR esta compra?\n\n" +
                "El inventario será ajustado nuevamente.",
                "Confirmar restauración",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) != DialogResult.Yes)
                return;

            try
            {
                db.Restore_Purchase(LoadedPurchaseId.Value);
                db.SaveChanges();

                MessageBox.Show("Compra restaurada correctamente.");
                LoadPurchases();
            }
            catch (System.Data.Entity.Core.EntityCommandExecutionException ex)
            {
                MessageBox.Show(
                    ex.InnerException?.Message ?? ex.Message,
                    "No se pudo restaurar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }
        }
    }
}
