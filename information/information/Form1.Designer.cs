namespace information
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
            lblID = new Label();
            btnRead = new Button();
            txtID = new TextBox();
            lblFullName = new Label();
            lblAge = new Label();
            lblMobile = new Label();
            txtMobile = new TextBox();
            txtAge = new TextBox();
            txtFullName = new TextBox();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvStudent = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvStudent).BeginInit();
            SuspendLayout();
            // 
            // lblID
            // 
            lblID.AutoSize = true;
            lblID.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblID.Location = new Point(29, 34);
            lblID.Name = "lblID";
            lblID.Size = new Size(33, 20);
            lblID.TabIndex = 0;
            lblID.Text = "ID :";
            // 
            // btnRead
            // 
            btnRead.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnRead.Location = new Point(94, 229);
            btnRead.Name = "btnRead";
            btnRead.Size = new Size(94, 48);
            btnRead.TabIndex = 1;
            btnRead.Text = "Read";
            btnRead.UseVisualStyleBackColor = true;
            btnRead.Click += btnRead_Click;
            // 
            // txtID
            // 
            txtID.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtID.Location = new Point(137, 31);
            txtID.Name = "txtID";
            txtID.Size = new Size(381, 27);
            txtID.TabIndex = 2;
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblFullName.Location = new Point(29, 76);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(88, 20);
            lblFullName.TabIndex = 3;
            lblFullName.Text = "Full Name :";
            lblFullName.Click += lblFullName_Click;
            // 
            // lblAge
            // 
            lblAge.AutoSize = true;
            lblAge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAge.Location = new Point(29, 122);
            lblAge.Name = "lblAge";
            lblAge.Size = new Size(45, 20);
            lblAge.TabIndex = 4;
            lblAge.Text = "Age :";
            // 
            // lblMobile
            // 
            lblMobile.AutoSize = true;
            lblMobile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblMobile.Location = new Point(29, 164);
            lblMobile.Name = "lblMobile";
            lblMobile.Size = new Size(65, 20);
            lblMobile.TabIndex = 5;
            lblMobile.Text = "Mobile :";
            // 
            // txtMobile
            // 
            txtMobile.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtMobile.Location = new Point(137, 164);
            txtMobile.Name = "txtMobile";
            txtMobile.Size = new Size(381, 27);
            txtMobile.TabIndex = 9;
            // 
            // txtAge
            // 
            txtAge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtAge.Location = new Point(137, 122);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(381, 27);
            txtAge.TabIndex = 10;
            // 
            // txtFullName
            // 
            txtFullName.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            txtFullName.Location = new Point(137, 76);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(381, 27);
            txtFullName.TabIndex = 11;
            // 
            // btnInsert
            // 
            btnInsert.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnInsert.Location = new Point(224, 229);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(94, 48);
            btnInsert.TabIndex = 12;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnUpdate.Location = new Point(348, 229);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 48);
            btnUpdate.TabIndex = 13;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnDelete.Location = new Point(477, 229);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 48);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvStudent
            // 
            dgvStudent.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudent.Location = new Point(47, 306);
            dgvStudent.Name = "dgvStudent";
            dgvStudent.RowHeadersWidth = 51;
            dgvStudent.Size = new Size(633, 222);
            dgvStudent.TabIndex = 15;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 539);
            Controls.Add(dgvStudent);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(txtFullName);
            Controls.Add(txtAge);
            Controls.Add(txtMobile);
            Controls.Add(lblMobile);
            Controls.Add(lblAge);
            Controls.Add(lblFullName);
            Controls.Add(txtID);
            Controls.Add(btnRead);
            Controls.Add(lblID);
            Name = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvStudent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblID;
        private Button btnRead;
        private TextBox txtID;
        private Label lblFullName;
        private Label lblAge;
        private Label lblMobile;
        private TextBox txtMobile;
        private TextBox txtAge;
        private TextBox txtFullName;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvStudent;
    }
}
