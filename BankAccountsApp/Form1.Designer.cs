namespace BankAccountsApp
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            OwnerTxt = new TextBox();
            AmountNum = new NumericUpDown();
            BankAccountsGrid = new DataGridView();
            DepositBtn = new Button();
            WithdrawBtn = new Button();
            CreateAcountBtn = new Button();
            InterestRateNum = new NumericUpDown();
            label3 = new Label();
            ((System.ComponentModel.ISupportInitialize)AmountNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountsGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)InterestRateNum).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(25, 38);
            label1.Name = "label1";
            label1.Size = new Size(57, 21);
            label1.TabIndex = 0;
            label1.Text = "Owner";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(25, 371);
            label2.Name = "label2";
            label2.Size = new Size(66, 21);
            label2.TabIndex = 1;
            label2.Text = "Amount";
            // 
            // OwnerTxt
            // 
            OwnerTxt.Location = new Point(88, 40);
            OwnerTxt.Name = "OwnerTxt";
            OwnerTxt.Size = new Size(218, 23);
            OwnerTxt.TabIndex = 2;
            // 
            // AmountNum
            // 
            AmountNum.Location = new Point(97, 371);
            AmountNum.Maximum = new decimal(new int[] { 276447231, 23283, 0, 0 });
            AmountNum.Minimum = new decimal(new int[] { 276447231, 23283, 0, int.MinValue });
            AmountNum.Name = "AmountNum";
            AmountNum.Size = new Size(209, 23);
            AmountNum.TabIndex = 4;
            // 
            // BankAccountsGrid
            // 
            BankAccountsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BankAccountsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BankAccountsGrid.Location = new Point(336, 38);
            BankAccountsGrid.Name = "BankAccountsGrid";
            BankAccountsGrid.Size = new Size(440, 314);
            BankAccountsGrid.TabIndex = 5;
            // 
            // DepositBtn
            // 
            DepositBtn.Location = new Point(336, 371);
            DepositBtn.Name = "DepositBtn";
            DepositBtn.Size = new Size(209, 53);
            DepositBtn.TabIndex = 6;
            DepositBtn.Text = "Deposit";
            DepositBtn.UseVisualStyleBackColor = true;
            DepositBtn.Click += DepositBtn_Click;
            // 
            // WithdrawBtn
            // 
            WithdrawBtn.Location = new Point(565, 371);
            WithdrawBtn.Name = "WithdrawBtn";
            WithdrawBtn.Size = new Size(211, 53);
            WithdrawBtn.TabIndex = 7;
            WithdrawBtn.Text = "Withdraw";
            WithdrawBtn.UseVisualStyleBackColor = true;
            WithdrawBtn.Click += WithdrawBtn_Click;
            // 
            // CreateAcountBtn
            // 
            CreateAcountBtn.Location = new Point(88, 144);
            CreateAcountBtn.Name = "CreateAcountBtn";
            CreateAcountBtn.Size = new Size(218, 53);
            CreateAcountBtn.TabIndex = 8;
            CreateAcountBtn.Text = "Create Account";
            CreateAcountBtn.UseVisualStyleBackColor = true;
            CreateAcountBtn.Click += CreateAcountBtn_Click;
            // 
            // InterestRateNum
            // 
            InterestRateNum.Location = new Point(179, 93);
            InterestRateNum.Name = "InterestRateNum";
            InterestRateNum.Size = new Size(127, 23);
            InterestRateNum.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F);
            label3.Location = new Point(25, 93);
            label3.Name = "label3";
            label3.Size = new Size(124, 21);
            label3.TabIndex = 11;
            label3.Text = "Interest Rate (%)";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(label3);
            Controls.Add(InterestRateNum);
            Controls.Add(CreateAcountBtn);
            Controls.Add(WithdrawBtn);
            Controls.Add(DepositBtn);
            Controls.Add(BankAccountsGrid);
            Controls.Add(AmountNum);
            Controls.Add(OwnerTxt);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)AmountNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountsGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)InterestRateNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox OwnerTxt;
        private NumericUpDown AmountNum;
        private DataGridView BankAccountsGrid;
        private Button DepositBtn;
        private Button WithdrawBtn;
        private Button CreateAcountBtn;
        private NumericUpDown InterestRateNum;
        private Label label3;
    }
}
