using System;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmSaleHistories : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();
        private long? LoadedSaleHistoryCode = null;
        private bool LoadedCanceled = false;

        public FrmSaleHistories()
        {
            InitializeComponent();
            Load += FrmSaleHistories_Load;

            dgvSaleHistories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSaleHistories.MultiSelect = false;
            dgvSaleHistories.ReadOnly = true;
            chkPaid.ThreeState = true;
        }

        private void FrmSaleHistories_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = DateTime.Today.AddDays(-7);
            dtpTo.Value = DateTime.Today;

            chkUseDateFilter.Checked = false;
            chkPaid.CheckState = CheckState.Indeterminate;

            ConfigurePending();
            LoadSaleHistories();
        }

        private void ConfigurePending()
        {
            nudPending.DecimalPlaces = 2;
            nudPending.Minimum = 0;
            nudPending.Maximum = 100000000;
            nudPending.Increment = 100;
            nudPending.ThousandsSeparator = true;
            nudPending.TextAlign = HorizontalAlignment.Right;
        }

        private void ApplyCanceledState()
        {
            bool editable = !LoadedCanceled;

            nudPending.Enabled = editable;
            chkPaid.Enabled = editable;
            btnEdit.Enabled = editable;
            btnDelete.Enabled = editable;
        }

        private void LoadSaleHistories()
        {
            dgvSaleHistories.DataSource = db.GetAll_SaleHistories()
                .Select(sh => new
                {
                    Codigo = sh.SaleHistoryCode,
                    Fecha = sh.RecordedDate,
                    Factura = sh.InvoiceNumber,
                    Cliente = sh.CustomerName,
                    Total = sh.InvoiceTotal,
                    Pendiente = sh.Pending,
                    Pagada = sh.Paid == "Y" ? "Sí" : "No",
                    Estado = sh.Canceled ? "Cancelado" : "Activo"
                })
                .ToList();
        }

        private void dgvSaleHistories_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvSaleHistories.Rows[e.RowIndex];

            LoadedSaleHistoryCode = Convert.ToInt64(row.Cells["Codigo"].Value);
            LoadedCanceled = row.Cells["Estado"].Value.ToString() == "Cancelado";

            txtSaleHistoryCode.Text = row.Cells["Codigo"].Value.ToString();
            txtCustomerName.Text = row.Cells["Cliente"].Value.ToString();
            nudPending.Value = Convert.ToDecimal(row.Cells["Pendiente"].Value);
            chkPaid.Checked = row.Cells["Pagada"].Value.ToString() == "Sí";

            ApplyCanceledState();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            var data = db.GetAll_SaleHistories().AsQueryable();

            if (long.TryParse(txtSaleHistoryCode.Text, out long code))
                data = data.Where(s => s.SaleHistoryCode == code);

            if (!string.IsNullOrWhiteSpace(txtCustomerName.Text))
            {
                string customer = txtCustomerName.Text.ToLower();
                data = data.Where(s => s.CustomerName.ToLower().Contains(customer));
            }

            if (chkUseDateFilter.Checked)
            {
                DateTime from = dtpFrom.Value.Date;
                DateTime to = dtpTo.Value.Date.AddDays(1).AddTicks(-1);
                data = data.Where(s => s.RecordedDate >= from && s.RecordedDate <= to);
            }

            if (chkPaid.CheckState == CheckState.Checked)
                data = data.Where(s => s.Paid == "Y");
            else if (chkPaid.CheckState == CheckState.Unchecked)
                data = data.Where(s => s.Paid == "N");

            dgvSaleHistories.DataSource = data.Select(sh => new
            {
                Codigo = sh.SaleHistoryCode,
                Fecha = sh.RecordedDate,
                Factura = sh.InvoiceNumber,
                Cliente = sh.CustomerName,
                Total = sh.InvoiceTotal,
                Pendiente = sh.Pending,
                Pagada = sh.Paid == "Y" ? "Sí" : "No",
                Estado = sh.Canceled ? "Cancelado" : "Activo"
            }).ToList();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LoadedSaleHistoryCode == null)
            {
                MessageBox.Show("Seleccione un historial.");
                return;
            }

            if (LoadedCanceled)
            {
                MessageBox.Show("El historial está cancelado.");
                return;
            }

            try
            {
                db.Update_SaleHistory(
                    LoadedSaleHistoryCode.Value,
                    nudPending.Value,
                    chkPaid.Checked ? "Y" : "N"
                );

                db.SaveChanges();
                LoadSaleHistories();
                btnClear.PerformClick();
                MessageBox.Show("Historial actualizado correctamente.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (LoadedSaleHistoryCode == null) return;

            if (MessageBox.Show(
                "¿Desea CANCELAR este historial?\n\nEsto bloqueará la edición.",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            ) != DialogResult.Yes)
                return;

            db.Cancel_SaleHistory(LoadedSaleHistoryCode.Value);
            db.SaveChanges();
            LoadSaleHistories();
            btnClear.PerformClick();
            MessageBox.Show("Historial cancelado correctamente.");
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (LoadedSaleHistoryCode == null) return;

            if (MessageBox.Show(
                "¿Desea RESTAURAR este historial?",
                "Confirmar",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            ) != DialogResult.Yes)
                return;

            db.Restore_SaleHistory(LoadedSaleHistoryCode.Value);
            db.SaveChanges();
            LoadSaleHistories();
            btnClear.PerformClick();
            MessageBox.Show("Historial restaurado correctamente.");
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            LoadedSaleHistoryCode = null;
            LoadedCanceled = false;

            txtSaleHistoryCode.Clear();
            txtCustomerName.Clear();
            nudPending.Value = 0;

            chkPaid.CheckState = CheckState.Indeterminate;
            chkUseDateFilter.Checked = false;

            ApplyCanceledState();
            LoadSaleHistories();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LoadedSaleHistoryCode == null)
            {
                MessageBox.Show("Seleccione un historial.");
                return;
            }

            if (LoadedCanceled)
            {
                MessageBox.Show("No se puede eliminar un historial cancelado.");
                return;
            }

            if (MessageBox.Show("¿Seguro que desea eliminar este historial?",
                "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            db.Delete_SaleHistory(LoadedSaleHistoryCode.Value);
            db.SaveChanges();
            LoadSaleHistories();
            btnClear.PerformClick();
            MessageBox.Show("Historial eliminado correctamente.");
        }

        private void btnSelectCustomer_Click(object sender, EventArgs e)
        {
            using (var frm = new FrmSelectCustomer())
            {
                if (frm.ShowDialog() == DialogResult.OK)
                {
                    txtCustomerName.Text = frm.SelectedCustomerName;
                }
            }
        }
    }
}
