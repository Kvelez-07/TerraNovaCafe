using System;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;
using TerraNovaCafe.Security;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmUserProfile : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();

        public FrmUserProfile()
        {
            InitializeComponent();
            Load += FrmUserProfile_Load;
            txtCurrentPassword.UseSystemPasswordChar = true;
            txtCurrentPassword.PasswordChar = '●';
            txtNewPassword.UseSystemPasswordChar = true;
            txtNewPassword.PasswordChar = '●';
            txtConfirmPassword.UseSystemPasswordChar = true;
            txtConfirmPassword.PasswordChar = '●';
        }

        private void FrmUserProfile_Load(object sender, EventArgs e) => LoadProfile();

        private void LoadProfile()
        {
            var user = db.Get_AppUser_ById(Session.UserId).FirstOrDefault();

            if (user == null)
            {
                MessageBox.Show("No se pudo cargar el perfil.");
                return;
            }

            txtUserCode.Text = user.UserCode.ToString();
            txtFirstName.Text = user.FirstName;
            txtLastName.Text = user.LastName;
            txtUsername.Text = user.UserName;
            txtEmail.Text = user.Email;
            txtPhone.Text = user.Phone;
            txtAddress.Text = user.Address;
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            db.Update_AppUser_Profile(
                Session.UserId,
                txtFirstName.Text,
                txtLastName.Text,
                txtUsername.Text,
                txtEmail.Text,
                txtPhone.Text,
                txtAddress.Text
            );

            db.SaveChanges();
            MessageBox.Show("Perfil actualizado correctamente.");
            LoadProfile();
        }

        private void btnLoad_Click(object sender, EventArgs e) => LoadProfile();

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstName.Clear();
            txtLastName.Clear();
            txtUsername.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCurrentPassword.Text) ||
                string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                MessageBox.Show("Complete los campos de contraseña.");
                return;
            }

            if (txtNewPassword.Text != txtConfirmPassword.Text)
            {
                MessageBox.Show("Las contraseñas nuevas no coinciden.");
                return;
            }

            string currentHash = PasswordHelper.HashPassword(txtCurrentPassword.Text);
            string newHash = PasswordHelper.HashPassword(txtNewPassword.Text);

            try
            {
                db.Update_AppUser_Password(
                    Session.UserId,
                    currentHash,
                    newHash
                );

                db.SaveChanges();
                MessageBox.Show("Contraseña actualizada correctamente.");

                txtCurrentPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmPassword.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException?.Message ?? ex.Message);
            }
        }
    }
}
