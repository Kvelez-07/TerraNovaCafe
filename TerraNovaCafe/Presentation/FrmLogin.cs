using System;
using System.Data.Entity.Core;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;
using TerraNovaCafe.Models;
using TerraNovaCafe.Security;

namespace TerraNovaCafe.Presentation
{
    public partial class FrmLogin : Form
    {
        private readonly TerraNovaCafeEntities db = new TerraNovaCafeEntities();

        public FrmLogin()
        {
            InitializeComponent();
            txtPassword.UseSystemPasswordChar = true;
            txtPassword.PasswordChar = '●';
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUserOrEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Ingrese usuario/email y contraseña.");
                return;
            }

            string passwordHash = PasswordHelper.HashPassword(txtPassword.Text);

            try
            {
                var user = db.Login_AppUser(
                    txtUserOrEmail.Text,
                    passwordHash
                ).FirstOrDefault();

                if (user == null)
                {
                    MessageBox.Show("Credenciales inválidas.");
                    return;
                }

                Session.UserId = user.Id;
                Session.UserName = user.UserName;
                Session.RoleName = user.RoleName;

                MessageBox.Show($"Bienvenido {user.UserName} ({user.RoleName})");

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (EntityCommandExecutionException ex)
            {
                if (ex.InnerException is SqlException)
                    MessageBox.Show("Usuario o contraseña incorrectos.");
                else
                    MessageBox.Show("Error al iniciar sesión.");
            }
        }

        private void btnSignUp_Click(object sender, EventArgs e) => new FrmSignUp().ShowDialog();
    }
}
