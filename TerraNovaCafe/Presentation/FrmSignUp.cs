using System;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;
using TerraNovaCafe.Security;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmSignUp : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();

        public FrmSignUp()
        {
            InitializeComponent();
            Load += FrmSignUp_Load;
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.PasswordChar = '●';
        }

        private void FrmSignUp_Load(object sender, EventArgs e)
        {
            cbxRole.DataSource = db.GetAll_Roles()
                .Where(r => r.Name != "Admin")
                .ToList();
            cbxRole.DisplayMember = "Name";
            cbxRole.ValueMember = "Id";
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Usuario y contraseña son obligatorios.");
                return;
            }

            string passwordHash = PasswordHelper.HashPassword(txtPassword.Text);

            try
            {
                db.SignUp_AppUser(
                    txtFirstName.Text,
                    txtLastName.Text,
                    txtUsername.Text,
                    passwordHash,
                    txtEmail.Text,
                    txtPhone.Text,
                    txtAddress.Text,
                    Convert.ToInt32(cbxRole.SelectedValue)
                );

                db.SaveChanges();

                MessageBox.Show("Usuario registrado correctamente.");
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message);
            }
        }

        private void btnLogin_Click(object sender, EventArgs e) => new FrmLogin().ShowDialog();
    }
}
