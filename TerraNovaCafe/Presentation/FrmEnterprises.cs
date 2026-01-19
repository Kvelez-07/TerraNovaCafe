using System;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmEnterprises : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();
        private long? LoadedEnterpriseCode = null;

        public FrmEnterprises()
        {
            InitializeComponent();
            Load += FrmEnterprises_Load;
        }

        private void FrmEnterprises_Load(object sender, EventArgs e) => LoadEnterprise();

        private void ClearForm()
        {
            txtCode.Clear();
            txtComercialName.Clear();
            txtFiscalName.Clear();
            txtSlogan.Clear();
            txtEnterpriseOwner.Clear();
            txtFiscalIdentification.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtWebsite.Clear();

            txtCode.Focus();
        }

        private void LoadEnterprise()
        {
            var enterprise = db.GetAll_Enterprises().FirstOrDefault();

            if (enterprise == null)
            {
                LoadedEnterpriseCode = null;
                MessageBox.Show("No hay datos de empresa registrados.");
                ClearForm();
                return;
            }

            LoadedEnterpriseCode = enterprise.EnterpriseCode;

            txtCode.Text = enterprise.EnterpriseCode.ToString();
            txtComercialName.Text = enterprise.ComercialName;
            txtFiscalName.Text = enterprise.FiscalName;
            txtSlogan.Text = enterprise.Slogan;
            txtEnterpriseOwner.Text = enterprise.EnterpriseOwner;
            txtFiscalIdentification.Text = enterprise.FiscalIdentification;
            txtAddress.Text = enterprise.Address;
            txtPhone.Text = enterprise.Phone;
            txtEmail.Text = enterprise.Email;
            txtWebsite.Text = enterprise.Website;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            if (LoadedEnterpriseCode != null)
            {
                MessageBox.Show("Ya existe una empresa. No se puede crear otra.");
                return;
            }

            if (!long.TryParse(txtCode.Text, out long code))
            {
                MessageBox.Show("El código de empresa es obligatorio y debe ser numérico.");
                return;
            }

            db.Insert_Enterprise(
                code,
                txtComercialName.Text,
                txtFiscalName.Text,
                txtSlogan.Text,
                txtEnterpriseOwner.Text,
                txtFiscalIdentification.Text,
                txtAddress.Text,
                txtPhone.Text,
                txtEmail.Text,
                txtWebsite.Text
            );

            db.SaveChanges();
            MessageBox.Show("Empresa creada exitosamente.");
            LoadEnterprise();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (LoadedEnterpriseCode == null)
            {
                MessageBox.Show("No hay empresa para editar.");
                return;
            }

            long code = LoadedEnterpriseCode.Value;

            db.Update_Enterprise(
                code,
                txtComercialName.Text,
                txtFiscalName.Text,
                txtSlogan.Text,
                txtEnterpriseOwner.Text,
                txtFiscalIdentification.Text,
                txtAddress.Text,
                txtPhone.Text,
                txtEmail.Text,
                txtWebsite.Text
            );

            db.SaveChanges();
            MessageBox.Show("Empresa actualizada correctamente.");
            LoadEnterprise();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (LoadedEnterpriseCode == null)
            {
                MessageBox.Show("No hay empresa para eliminar.");
                return;
            }

            long code = LoadedEnterpriseCode.Value;

            var confirm = MessageBox.Show(
                "¿Seguro que desea eliminar la empresa?",
                "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes) return;

            db.Delete_Enterprise(code);
            db.SaveChanges();

            LoadedEnterpriseCode = null;
            ClearForm();
            MessageBox.Show("Empresa eliminada correctamente.");
        }

        private void btnLoad_Click(object sender, EventArgs e) => LoadEnterprise();

        private void btnClear_Click(object sender, EventArgs e) => ClearForm();
    }
}
