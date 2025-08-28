using System;
using System.Windows.Forms;

namespace SouravBankingAppGUI
{
    public partial class Form1 : Form
    {
        private Customer cust;
        private EverydayAccount everyday;
        private InvestmentAccount invest;
        private OmniAccount omni;

        public Form1()
        {
            InitializeComponent();
            this.Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // Create one customer and accounts
            cust = new Customer(1, "Sourav", "sourav@mail.com", true);

            everyday = new EverydayAccount(101, 500m);
            invest = new InvestmentAccount(202, 800m, 5m, 10m);
            omni = new OmniAccount(303, 1200m, 4m, 200m, 15m);

            cust.AddAccount(everyday);
            cust.AddAccount(invest);
            cust.AddAccount(omni);

            // Add account types to combo box
            cmbAccounts.Items.Clear();
            cmbAccounts.Items.Add("Everyday");
            cmbAccounts.Items.Add("Investment");
            cmbAccounts.Items.Add("Omni");
            cmbAccounts.SelectedIndex = 0;
        }

        // Select the account from combo box
        private Account GetSelected()
        {
            if (cmbAccounts.SelectedItem == null)
                return everyday;

            switch (cmbAccounts.SelectedItem.ToString())
            {
                case "Everyday": return everyday;
                case "Investment": return invest;
                case "Omni": return omni;
                default: return everyday;
            }
        }

        // Deposit button
        private void btnDeposit_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtAmount.Text, out decimal amt))
            {
                GetSelected().Deposit(amt);
                lstTransactions.Items.Add(GetSelected().LastNote());
            }
            else
            {
                MessageBox.Show("Please enter a valid number.");
            }
        }

        // Withdraw button
        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtAmount.Text, out decimal amt))
            {
                lstTransactions.Items.Add(GetSelected().Withdraw(amt, cust.IsStaff()));
            }
            else
            {
                MessageBox.Show("Please enter a valid number.");
            }
        }

        // Interest button
        private void btnInterest_Click(object sender, EventArgs e)
        {
            lstTransactions.Items.Add(GetSelected().AddInterest());
        }

        // Info button
        private void btnInfo_Click(object sender, EventArgs e)
        {
            lstTransactions.Items.Add(GetSelected().Info());
        }
    }
}
