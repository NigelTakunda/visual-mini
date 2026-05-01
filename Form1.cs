namespace PartE
{
    public partial class Form1 : Form
    {
        private BankAccount? account = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnOpen_Click(object sender, EventArgs e)
        {
            try
            {
                if (!decimal.TryParse(txtOpening.Text.Trim(), out decimal opening))
                    throw new FormatException("Opening balance must be a valid number.");

                account = new BankAccount(txtAccNum.Text, txtHolder.Text, opening);

                SetStatus($"Account '{account.AccountNumber}' opened for {account.HolderName}.", Color.DarkGreen);
                UpdateBalanceLabel();
                RefreshHistory();
                grpTransactions.Enabled = true;
            }
            catch (Exception ex) { SetStatus("Error: " + ex.Message, Color.Crimson); }
        }

        private void btnDeposit_Click(object sender, EventArgs e)
        {
            if (account == null) return;
            try
            {
                if (!decimal.TryParse(txtAmount.Text.Trim(), out decimal amount))
                    throw new FormatException("Amount must be a valid number.");

                account.Deposit(amount);
                SetStatus($"Deposited {amount:C} successfully.", Color.DarkGreen);
                UpdateBalanceLabel();
                RefreshHistory();
                txtAmount.Clear();
            }
            catch (InvalidAmountException iex) { SetStatus("Invalid Amount: " + iex.Message, Color.OrangeRed); }
            catch (Exception ex)               { SetStatus("Error: " + ex.Message, Color.Crimson); }
        }

        private void btnWithdraw_Click(object sender, EventArgs e)
        {
            if (account == null) return;
            try
            {
                if (!decimal.TryParse(txtAmount.Text.Trim(), out decimal amount))
                    throw new FormatException("Amount must be a valid number.");

                account.Withdraw(amount);
                SetStatus($"Withdrew {amount:C} successfully.", Color.DarkGreen);
                UpdateBalanceLabel();
                RefreshHistory();
                txtAmount.Clear();
            }
            catch (InsufficientFundsException ifex) { SetStatus("Insufficient Funds: " + ifex.Message, Color.Crimson); }
            catch (InvalidAmountException iex)      { SetStatus("Invalid Amount: " + iex.Message, Color.OrangeRed); }
            catch (Exception ex)                    { SetStatus("Error: " + ex.Message, Color.Crimson); }
        }

        private void UpdateBalanceLabel()
        {
            if (account == null) return;
            lblBalance.Text = $"Current Balance:  {account.Balance:C}";
        }

        private void RefreshHistory()
        {
            if (account == null) return;
            lstHistory.Items.Clear();
            foreach (string line in account.GetTransactionHistory())
                lstHistory.Items.Add(line);
            lstHistory.TopIndex = lstHistory.Items.Count - 1; // scroll to bottom
        }

        private void SetStatus(string message, Color color)
        {
            lblStatus.Text      = message;
            lblStatus.ForeColor = color;
        }
    }
}
