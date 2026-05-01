namespace PartE
{
    public class InsufficientFundsException : Exception
    {
        public InsufficientFundsException(string message) : base(message) { }
    }

    public class InvalidAmountException : Exception
    {
        public InvalidAmountException(string message) : base(message) { }
    }

    public class BankAccount
    {
        private string _accountNumber;
        private string _holderName;
        private decimal _balance;
        private readonly string _filePath;

        public string AccountNumber => _accountNumber;
        public string HolderName    => _holderName;
        public decimal Balance      => _balance;

        public BankAccount(string accountNumber, string holderName, decimal openingBalance)
        {
            if (string.IsNullOrWhiteSpace(accountNumber))
                throw new ArgumentException("Account number cannot be empty.");
            if (string.IsNullOrWhiteSpace(holderName))
                throw new ArgumentException("Holder name cannot be empty.");
            if (openingBalance < 0)
                throw new InvalidAmountException("Opening balance cannot be negative.");

            _accountNumber = accountNumber.Trim();
            _holderName    = holderName.Trim();
            _balance       = openingBalance;
            _filePath      = $"account_{_accountNumber}.txt";

            Log("OPEN", openingBalance, $"Account opened for {_holderName}");
        }

        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new InvalidAmountException($"Deposit amount must be greater than zero. Got: {amount:C}");

            _balance += amount;
            Log("DEPOSIT", amount, $"Balance after deposit: {_balance:C}");
        }

        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new InvalidAmountException($"Withdrawal amount must be greater than zero. Got: {amount:C}");
            if (amount > _balance)
                throw new InsufficientFundsException(
                    $"Cannot withdraw {amount:C}. Current balance is only {_balance:C}.");

            _balance -= amount;
            Log("WITHDRAW", amount, $"Balance after withdrawal: {_balance:C}");
        }

        private void Log(string type, decimal amount, string note)
        {
            using StreamWriter sw = new StreamWriter(_filePath, append: true);
            sw.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss}  |  {type,-10}  |  {amount,12:C}  |  {note}");
        }

        public string[] GetTransactionHistory()
        {
            if (!File.Exists(_filePath))
                return new[] { "(No transactions on file yet)" };
            return File.ReadAllLines(_filePath);
        }

        public override string ToString() =>
            $"Account: {_accountNumber}   Holder: {_holderName}   Balance: {_balance:C}";
    }
}
