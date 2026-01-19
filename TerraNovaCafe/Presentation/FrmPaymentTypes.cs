using System;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmPaymentTypes : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();
        private long? LoadedPaymentTypeCode = null;

        public FrmPaymentTypes()
        {
            InitializeComponent();
            Load += FrmPaymentTypes_Load;
        }

        private void FrmPaymentTypes_Load(object sender, EventArgs e) => LoadPaymentTypes();

        private void LoadPaymentTypes()
        {
            dgvPaymentTypes.Columns.Clear();
            dgvPaymentTypes.AutoGenerateColumns = true;

            dgvPaymentTypes.DataSource = db.GetAll_PaymentTypes()
                .Select(pt => new
                {
                    Codigo = pt.PaymentTypeCode,
                    Nombre = pt.Name
                })
                .ToList();
        }

        private void ClearForm()
        {
            LoadedPaymentTypeCode = null;

            txtPaymentTypeCode.Clear();
            txtPaymentType.Clear();

            txtPaymentType.Focus();
        }

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();

        private void btnLoad_Click(object sender, EventArgs e) => LoadPaymentTypes();

        private void dgvPaymentTypes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvPaymentTypes.Rows[e.RowIndex];

            LoadedPaymentTypeCode = Convert.ToInt64(row.Cells["Codigo"].Value);

            txtPaymentTypeCode.Text = row.Cells["Codigo"].Value.ToString();
            txtPaymentType.Text = row.Cells["Nombre"].Value.ToString();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPaymentType.Text))
            {
                MessageBox.Show("El nombre del tipo de pago es obligatorio.");
                return;
            }

            db.Insert_PaymentType(txtPaymentType.Text.Trim());
            db.SaveChanges();

            LoadPaymentTypes();
            ClearForm();

            MessageBox.Show("Tipo de pago creado correctamente.");
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LoadedPaymentTypeCode == null)
            {
                MessageBox.Show("Selecciona un tipo de pago para editar.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPaymentType.Text))
            {
                MessageBox.Show("El nombre no puede estar vacío.");
                return;
            }

            db.Update_PaymentType(
                LoadedPaymentTypeCode.Value,
                txtPaymentType.Text.Trim()
            );

            db.SaveChanges();
            LoadPaymentTypes();
            ClearForm();

            MessageBox.Show("Tipo de pago actualizado correctamente.");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LoadedPaymentTypeCode == null)
            {
                MessageBox.Show("Selecciona un tipo de pago para eliminar.");
                return;
            }

            if (MessageBox.Show(
                "¿Seguro que deseas eliminar este tipo de pago?",
                "Eliminar tipo de pago",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                db.Delete_PaymentType(LoadedPaymentTypeCode.Value);
                db.SaveChanges();

                LoadPaymentTypes();
                ClearForm();

                MessageBox.Show("Tipo de pago eliminado correctamente.");
            }
            catch (EntityCommandExecutionException ex)
            {
                if (ex.InnerException is SqlException)
                {
                    MessageBox.Show(
                        "El tipo de pago está en uso y no puede eliminarse.",
                        "Tipo de pago en uso",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );
                }
                else
                {
                    MessageBox.Show("Error al eliminar el tipo de pago.", "Error");
                }
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string codeText = txtPaymentTypeCode.Text.Trim();
            string nameText = txtPaymentType.Text.Trim().ToLower();

            var data = db.GetAll_PaymentTypes().ToList();

            if (!string.IsNullOrEmpty(codeText) &&
                long.TryParse(codeText, out long code))
            {
                data = data.Where(p => p.PaymentTypeCode == code).ToList();
            }

            if (!string.IsNullOrEmpty(nameText))
            {
                data = data
                    .Where(p => p.Name.ToLower().Contains(nameText))
                    .ToList();
            }

            dgvPaymentTypes.Columns.Clear();
            dgvPaymentTypes.AutoGenerateColumns = true;

            dgvPaymentTypes.DataSource = data
                .Select(pt => new
                {
                    Codigo = pt.PaymentTypeCode,
                    Nombre = pt.Name
                })
                .ToList();
        }
    }
}
