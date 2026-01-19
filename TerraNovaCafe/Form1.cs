using System;
using System.Windows.Forms;
using TerraNovaCafe.Presentation;

namespace TerraNovaCafe
{
    public partial class Form1 : Form
    {
        public Form1() => InitializeComponent();

        private void btnEnterprises_Click(object sender, EventArgs e) => new FrmEnterprises().ShowDialog();

        private void btnRoles_Click(object sender, EventArgs e) => new FrmRoles().ShowDialog();

        private void btnAppUsers_Click(object sender, EventArgs e) => new FrmAppUsers().ShowDialog();

        private void btnFamilies_Click(object sender, EventArgs e) => new FrmFamilies().ShowDialog();

        private void btnProviders_Click(object sender, EventArgs e) => new FrmProviders().ShowDialog();

        private void btnCustomers_Click(object sender, EventArgs e) => new FrmCustomers().ShowDialog();

        private void btnArticles_Click(object sender, EventArgs e) => new FrmArticles().ShowDialog();

        private void btnCurrencies_Click(object sender, EventArgs e) => new FrmCurrencies().ShowDialog();

        private void btnPaymentTypes_Click(object sender, EventArgs e) => new FrmPaymentTypes().ShowDialog();

        private void btnExchangeRates_Click(object sender, EventArgs e) => new FrmExchangeRates().ShowDialog();

        private void btnSales_Click(object sender, EventArgs e) => new FrmSales().ShowDialog();

        private void btnPurchases_Click(object sender, EventArgs e) => new FrmPurchases().ShowDialog();

        private void btnSaleHistory_Click(object sender, EventArgs e) => new FrmSaleHistories().ShowDialog();

        private void btnSaleStatistics_Click(object sender, EventArgs e) => new FrmSaleStatistics().ShowDialog();

        private void btnLogin_Click(object sender, EventArgs e) => new FrmLogin().ShowDialog();

        private void btnUserProfile_Click(object sender, EventArgs e) => new FrmUserProfile().ShowDialog();
    }
}
