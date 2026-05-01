namespace PartE
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            grpOpen = new GroupBox();
            lblAccNum = new Label();
            txtAccNum = new TextBox();
            lblHolder = new Label();
            txtHolder = new TextBox();
            lblOpening = new Label();
            txtOpening = new TextBox();
            btnOpen = new Button();
            lblBalance = new Label();
            lblStatus = new Label();
            grpTransactions = new GroupBox();
            lblAmtLbl = new Label();
            txtAmount = new TextBox();
            btnDeposit = new Button();
            btnWithdraw = new Button();
            lblHistLbl = new Label();
            lstHistory = new ListBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            grpOpen.SuspendLayout();
            grpTransactions.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.Location = new Point(15, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(380, 28);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Bank Account Manager";
            // 
            // grpOpen
            // 
            grpOpen.Controls.Add(label4);
            grpOpen.Controls.Add(label3);
            grpOpen.Controls.Add(label2);
            grpOpen.Controls.Add(lblAccNum);
            grpOpen.Controls.Add(txtAccNum);
            grpOpen.Controls.Add(lblHolder);
            grpOpen.Controls.Add(txtHolder);
            grpOpen.Controls.Add(lblOpening);
            grpOpen.Controls.Add(txtOpening);
            grpOpen.Controls.Add(btnOpen);
            grpOpen.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpOpen.Location = new Point(15, 50);
            grpOpen.Name = "grpOpen";
            grpOpen.Size = new Size(530, 137);
            grpOpen.TabIndex = 1;
            grpOpen.TabStop = false;
            grpOpen.Text = "Open Account";
            // 
            // lblAccNum
            // 
            lblAccNum.Location = new Point(6, 33);
            lblAccNum.Name = "lblAccNum";
            lblAccNum.Size = new Size(100, 23);
            lblAccNum.TabIndex = 0;
            // 
            // txtAccNum
            // 
            txtAccNum.Location = new Point(139, 30);
            txtAccNum.Name = "txtAccNum";
            txtAccNum.Size = new Size(100, 31);
            txtAccNum.TabIndex = 1;
            txtAccNum.Text = "ACC001";
            // 
            // lblHolder
            // 
            lblHolder.Location = new Point(0, 38);
            lblHolder.Name = "lblHolder";
            lblHolder.Size = new Size(100, 23);
            lblHolder.TabIndex = 2;
            // 
            // txtHolder
            // 
            txtHolder.Location = new Point(139, 63);
            txtHolder.Name = "txtHolder";
            txtHolder.Size = new Size(100, 31);
            txtHolder.TabIndex = 3;
            txtHolder.Text = "John Doe";
            // 
            // lblOpening
            // 
            lblOpening.Location = new Point(6, 71);
            lblOpening.Name = "lblOpening";
            lblOpening.Size = new Size(100, 23);
            lblOpening.TabIndex = 4;
            // 
            // txtOpening
            // 
            txtOpening.Location = new Point(139, 100);
            txtOpening.Name = "txtOpening";
            txtOpening.Size = new Size(100, 31);
            txtOpening.TabIndex = 5;
            txtOpening.Text = "5000";
            // 
            // btnOpen
            // 
            btnOpen.BackColor = Color.ForestGreen;
            btnOpen.FlatStyle = FlatStyle.Flat;
            btnOpen.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnOpen.ForeColor = Color.White;
            btnOpen.Location = new Point(360, 50);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(140, 55);
            btnOpen.TabIndex = 6;
            btnOpen.Text = "Open Account";
            btnOpen.UseVisualStyleBackColor = false;
            btnOpen.Click += btnOpen_Click;
            // 
            // lblBalance
            // 
            lblBalance.BackColor = Color.AliceBlue;
            lblBalance.BorderStyle = BorderStyle.FixedSingle;
            lblBalance.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBalance.ForeColor = Color.DarkSlateBlue;
            lblBalance.Location = new Point(15, 207);
            lblBalance.Name = "lblBalance";
            lblBalance.Size = new Size(530, 32);
            lblBalance.TabIndex = 2;
            lblBalance.Text = "Current Balance:  —";
            lblBalance.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblStatus.ForeColor = Color.DimGray;
            lblStatus.Location = new Point(15, 352);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(530, 22);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "Open an account to begin.";
            // 
            // grpTransactions
            // 
            grpTransactions.Controls.Add(label1);
            grpTransactions.Controls.Add(lblAmtLbl);
            grpTransactions.Controls.Add(txtAmount);
            grpTransactions.Controls.Add(btnDeposit);
            grpTransactions.Controls.Add(btnWithdraw);
            grpTransactions.Enabled = false;
            grpTransactions.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grpTransactions.Location = new Point(15, 253);
            grpTransactions.Name = "grpTransactions";
            grpTransactions.Size = new Size(530, 80);
            grpTransactions.TabIndex = 3;
            grpTransactions.TabStop = false;
            grpTransactions.Text = "Transactions";
            // 
            // lblAmtLbl
            // 
            lblAmtLbl.Location = new Point(6, 22);
            lblAmtLbl.Name = "lblAmtLbl";
            lblAmtLbl.Size = new Size(100, 23);
            lblAmtLbl.TabIndex = 0;
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(139, 26);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(100, 31);
            txtAmount.TabIndex = 1;
            // 
            // btnDeposit
            // 
            btnDeposit.BackColor = Color.SteelBlue;
            btnDeposit.FlatStyle = FlatStyle.Flat;
            btnDeposit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDeposit.ForeColor = Color.White;
            btnDeposit.Location = new Point(250, 22);
            btnDeposit.Name = "btnDeposit";
            btnDeposit.Size = new Size(120, 36);
            btnDeposit.TabIndex = 2;
            btnDeposit.Text = "Deposit";
            btnDeposit.UseVisualStyleBackColor = false;
            btnDeposit.Click += btnDeposit_Click;
            // 
            // btnWithdraw
            // 
            btnWithdraw.BackColor = Color.Crimson;
            btnWithdraw.FlatStyle = FlatStyle.Flat;
            btnWithdraw.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnWithdraw.ForeColor = Color.White;
            btnWithdraw.Location = new Point(385, 22);
            btnWithdraw.Name = "btnWithdraw";
            btnWithdraw.Size = new Size(120, 36);
            btnWithdraw.TabIndex = 3;
            btnWithdraw.Text = "Withdraw";
            btnWithdraw.UseVisualStyleBackColor = false;
            btnWithdraw.Click += btnWithdraw_Click;
            // 
            // lblHistLbl
            // 
            lblHistLbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHistLbl.Location = new Point(15, 395);
            lblHistLbl.Name = "lblHistLbl";
            lblHistLbl.Size = new Size(380, 22);
            lblHistLbl.TabIndex = 5;
            lblHistLbl.Text = "Transaction History (saved to file):";
            // 
            // lstHistory
            // 
            lstHistory.Font = new Font("Consolas", 8F);
            lstHistory.HorizontalScrollbar = true;
            lstHistory.ItemHeight = 19;
            lstHistory.Location = new Point(15, 438);
            lstHistory.Name = "lstHistory";
            lstHistory.Size = new Size(530, 194);
            lstHistory.TabIndex = 6;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 34);
            label1.Name = "label1";
            label1.Size = new Size(81, 25);
            label1.TabIndex = 4;
            label1.Text = "Amount";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(48, 39);
            label2.Name = "label2";
            label2.Size = new Size(83, 25);
            label2.TabIndex = 7;
            label2.Text = "Account";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(51, 69);
            label3.Name = "label3";
            label3.Size = new Size(70, 25);
            label3.TabIndex = 8;
            label3.Text = "Holder";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 103);
            label4.Name = "label4";
            label4.Size = new Size(85, 25);
            label4.TabIndex = 9;
            label4.Text = "Opening";
            // 
            // Form1
            // 
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(826, 622);
            Controls.Add(lblTitle);
            Controls.Add(grpOpen);
            Controls.Add(lblBalance);
            Controls.Add(grpTransactions);
            Controls.Add(lblStatus);
            Controls.Add(lblHistLbl);
            Controls.Add(lstHistory);
            Font = new Font("Segoe UI", 9F);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Part E – Bank Account";
            grpOpen.ResumeLayout(false);
            grpOpen.PerformLayout();
            grpTransactions.ResumeLayout(false);
            grpTransactions.PerformLayout();
            ResumeLayout(false);
        }

        private void MakeLabel(Label lbl, string text, int x, int y)
        {
            lbl.Text = text; lbl.Location = new Point(x, y);
            lbl.Size = new Size(110, 26); lbl.Font = new Font("Segoe UI", 10F);
            lbl.TextAlign = ContentAlignment.MiddleLeft;
        }

        private void MakeTextBox(TextBox tb, int x, int y, int w)
        {
            tb.Location = new Point(x, y); tb.Size = new Size(w, 26);
            tb.Font = new Font("Segoe UI", 10F);
        }

        private Label lblTitle, lblAccNum, lblHolder, lblOpening, lblBalance, lblStatus, lblAmtLbl, lblHistLbl;
        private TextBox txtAccNum, txtHolder, txtOpening, txtAmount;
        private Button btnOpen, btnDeposit, btnWithdraw;
        private GroupBox grpOpen, grpTransactions;
        private ListBox lstHistory;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}
