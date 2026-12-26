namespace Bank_Account_Management_System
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
            lblAccountid = new Label();
            lblAccountName = new Label();
            lblDeposit = new Label();
            lblDateCreated = new Label();
            btnSave = new Button();
            txtDeposit = new TextBox();
            txtAccountName = new TextBox();
            txtAccountId = new TextBox();
            txtDateCreated = new TextBox();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            dgvAccounts = new DataGridView();
            btnTotalCount = new Button();
            lblTotalCountBg = new Label();
            label6 = new Label();
            lblTotalCount = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvAccounts).BeginInit();
            SuspendLayout();
            // 
            // lblAccountid
            // 
            lblAccountid.AutoSize = true;
            lblAccountid.Location = new Point(28, 34);
            lblAccountid.Name = "lblAccountid";
            lblAccountid.Size = new Size(85, 20);
            lblAccountid.TabIndex = 0;
            lblAccountid.Text = "Account ID:";
            // 
            // lblAccountName
            // 
            lblAccountName.AutoSize = true;
            lblAccountName.Location = new Point(28, 79);
            lblAccountName.Name = "lblAccountName";
            lblAccountName.Size = new Size(110, 20);
            lblAccountName.TabIndex = 1;
            lblAccountName.Text = "Account Name:";
            // 
            // lblDeposit
            // 
            lblDeposit.AutoSize = true;
            lblDeposit.Location = new Point(385, 41);
            lblDeposit.Name = "lblDeposit";
            lblDeposit.Size = new Size(61, 20);
            lblDeposit.TabIndex = 2;
            lblDeposit.Text = "Deposit";
            // 
            // lblDateCreated
            // 
            lblDateCreated.AutoSize = true;
            lblDateCreated.Location = new Point(385, 86);
            lblDateCreated.Name = "lblDateCreated";
            lblDateCreated.Size = new Size(97, 20);
            lblDateCreated.TabIndex = 3;
            lblDateCreated.Text = "Date Created";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.LimeGreen;
            btnSave.Location = new Point(80, 185);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 49);
            btnSave.TabIndex = 4;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // txtDeposit
            // 
            txtDeposit.Location = new Point(498, 38);
            txtDeposit.Name = "txtDeposit";
            txtDeposit.Size = new Size(146, 27);
            txtDeposit.TabIndex = 5;
            // 
            // txtAccountName
            // 
            txtAccountName.Location = new Point(137, 79);
            txtAccountName.Name = "txtAccountName";
            txtAccountName.Size = new Size(146, 27);
            txtAccountName.TabIndex = 6;
            // 
            // txtAccountId
            // 
            txtAccountId.Location = new Point(137, 34);
            txtAccountId.Name = "txtAccountId";
            txtAccountId.Size = new Size(146, 27);
            txtAccountId.TabIndex = 7;
            // 
            // txtDateCreated
            // 
            txtDateCreated.Location = new Point(498, 86);
            txtDateCreated.Name = "txtDateCreated";
            txtDateCreated.Size = new Size(146, 27);
            txtDateCreated.TabIndex = 8;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.DeepSkyBlue;
            btnUpdate.Location = new Point(211, 185);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 49);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.Red;
            btnDelete.Location = new Point(336, 185);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 49);
            btnDelete.TabIndex = 10;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click_1;
            // 
            // btnClear
            // 
            btnClear.BackColor = SystemColors.ActiveBorder;
            btnClear.Location = new Point(463, 185);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 49);
            btnClear.TabIndex = 11;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click_1;
            // 
            // dgvAccounts
            // 
            dgvAccounts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvAccounts.Location = new Point(28, 335);
            dgvAccounts.Name = "dgvAccounts";
            dgvAccounts.RowHeadersWidth = 51;
            dgvAccounts.Size = new Size(717, 188);
            dgvAccounts.TabIndex = 12;
            // 
            // btnTotalCount
            // 
            btnTotalCount.BackColor = Color.Orchid;
            btnTotalCount.Location = new Point(586, 185);
            btnTotalCount.Name = "btnTotalCount";
            btnTotalCount.Size = new Size(94, 49);
            btnTotalCount.TabIndex = 13;
            btnTotalCount.Text = "Total Count";
            btnTotalCount.UseVisualStyleBackColor = false;
            btnTotalCount.Click += btnTotalCount_Click_1;
            // 
            // lblTotalCountBg
            // 
            lblTotalCountBg.BackColor = SystemColors.ActiveCaption;
            lblTotalCountBg.BorderStyle = BorderStyle.FixedSingle;
            lblTotalCountBg.Location = new Point(578, 268);
            lblTotalCountBg.Name = "lblTotalCountBg";
            lblTotalCountBg.Size = new Size(176, 51);
            lblTotalCountBg.TabIndex = 14;
            lblTotalCountBg.Text = "Total Count:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(695, 281);
            label6.Name = "label6";
            label6.Size = new Size(0, 20);
            label6.TabIndex = 15;
            // 
            // lblTotalCount
            // 
            lblTotalCount.BackColor = SystemColors.Info;
            lblTotalCount.Location = new Point(667, 281);
            lblTotalCount.Name = "lblTotalCount";
            lblTotalCount.Size = new Size(78, 29);
            lblTotalCount.TabIndex = 16;
            lblTotalCount.Click += lblTotalCount_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 535);
            Controls.Add(lblTotalCount);
            Controls.Add(label6);
            Controls.Add(lblTotalCountBg);
            Controls.Add(btnTotalCount);
            Controls.Add(dgvAccounts);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(txtDateCreated);
            Controls.Add(txtAccountId);
            Controls.Add(txtAccountName);
            Controls.Add(txtDeposit);
            Controls.Add(btnSave);
            Controls.Add(lblDateCreated);
            Controls.Add(lblDeposit);
            Controls.Add(lblAccountName);
            Controls.Add(lblAccountid);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvAccounts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblAccountId;
        private Label lblAccountName;
        private Label lblDeposit;
        private Label lblDateCreated;
        private Button btnSave;
        private TextBox txtDeposit;
        private TextBox txtAccountName;
        private TextBox txtAccountId;
        private TextBox txtDateCreated;
        private Button btnUpdate;
        private Button btnDelete;
        private Button btnClear;
        private DataGridView dgvAccounts;
        private Button btnTotalCount;
        private Label lblTotalCountBg;
        private Label label6;
        private Label lblTotalCount;
        private Label lblAccountid;
    }
}
