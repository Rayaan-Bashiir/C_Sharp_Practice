using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Bank_Account_Management_System
{
    public partial class Form1 : Form
    {
        SqlConnection con = new SqlConnection(
     @"Server=DESKTOP-0QMCLAL\SQLEXPRESS;Database=Bank;Integrated Security=True;TrustServerCertificate=True;");
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DisplayData();
        }

        private void DisplayData()
        {
            try
            {
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT AccountID, FullName, Deposit, DateOfCreateAccount FROM Accounts", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvAccounts.DataSource = dt;
                lblTotalCount.Text = dt.Rows.Count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void ClearFields()
        {
            txtAccountId.Clear();
            txtAccountName.Clear();
            txtDeposit.Clear();
            dgvAccounts.ClearSelection();
            txtAccountName.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (txtAccountName.Text == "")
            {
                MessageBox.Show("Please enter account name.");
                return;
            }

            decimal deposit;

            if (!decimal.TryParse(txtDeposit.Text, out deposit) || deposit <= 0)
            {
                MessageBox.Show("Deposit must be greater than 0.");
                return;
            }

            try
            {
                con.Open();

                string query;

                if (txtDateCreated.Text == "")
                {
                    query = "INSERT INTO Accounts (FullName, Deposit) VALUES (@fullname, @Deposit)";
                }
                else
                {
                    query = "INSERT INTO Accounts (fullname, Deposit, DateOfCreateAccount) VALUES (@fullname, @Deposit, @DateOfCreateAccount)";
                }

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@fullname", txtAccountName.Text);
                cmd.Parameters.AddWithValue("@Deposit", deposit);

                if (txtDateCreated.Text != "")
                {
                    cmd.Parameters.AddWithValue("@DateOfCreateAccount", txtDateCreated.Text);
                }

                cmd.ExecuteNonQuery();

                con.Close();

                MessageBox.Show("Account saved successfully.");

                READ();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void dgvAccounts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvAccounts.Rows[e.RowIndex];
                txtAccountId.Text = row.Cells[0].Value?.ToString() ?? "";
                txtAccountName.Text = row.Cells[1].Value?.ToString() ?? "";
                txtDeposit.Text = row.Cells[2].Value?.ToString() ?? "";

            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtAccountId.Text == "")
            {
                MessageBox.Show("Please select an account.");
                return;
            }

            try
            {
                decimal deposit;

                if (!decimal.TryParse(txtDeposit.Text, out deposit) || deposit <= 0)
                {
                    MessageBox.Show("Deposit must be greater than 0.");
                    return;
                }

                con.Open();

                string query;

                if (txtDateCreated.Text == "")
                {
                    query = "UPDATE Accounts SET fullname=@fullname, Deposit=@Deposit WHERE AccountID=@AccountID";
                }
                else
                {
                    query = "UPDATE Accounts SET fullname=@fullname, Deposit=@Deposit, DateOfCreateAccount=@DateOfCreateAccount WHERE AccountID=@AccountID";
                }

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@fullname", txtAccountName.Text);
                cmd.Parameters.AddWithValue("@Deposit", deposit);
                cmd.Parameters.AddWithValue("@AccountID", int.Parse(txtAccountId.Text));

                if (txtDateCreated.Text != "")
                {
                    cmd.Parameters.AddWithValue("@DateOfCreateAccount", txtDateCreated.Text);
                }

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                    MessageBox.Show("Updated successfully.");
                else
                    MessageBox.Show("Account not found.");

                con.Close();

                READ();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAccountId.Text))
            {
                MessageBox.Show("Please select an account.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this account?",
                "Confirm Delete",
                MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                try
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Accounts WHERE AccountID=@id", con);
                    cmd.Parameters.Add("@id", SqlDbType.Int).Value = int.Parse(txtAccountId.Text.Trim());

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Deleted successfully.");
                        ClearFields();
                    }
                    else
                    {
                        MessageBox.Show("Account not found.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
                finally
                {
                    con.Close();
                }

                DisplayData();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void btnTotalCount_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Accounts", con);
                int count = Convert.ToInt32(cmd.ExecuteScalar());
                lblTotalCount.Text = count.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        public void READ()
        {
            string query = "SELECT * FROM Accounts";

            SqlDataAdapter da = new SqlDataAdapter(query, con);

            DataTable dt = new DataTable();

            da.Fill(dt);

            dgvAccounts.DataSource = dt;
        }

        private void btnDelete_Click_1(object sender, EventArgs e)
        {
            //validation to check if the txtID is empty
            if (txtAccountId.Text == "")
            {
                MessageBox.Show("Please select an account.");
                return;
            }
            else
            {
                //exception
                try
                {
                    con.Open();

                    string query = "DELETE FROM Accounts WHERE AccountID=@AccountID";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@AccountID", int.Parse(txtAccountId.Text));

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("Delete successfully.");
                    }
                    else
                    {
                        MessageBox.Show("this data not found.");
                    }

                    con.Close();

                    READ();
                }
                catch (Exception ex)
                {
                    con.Close();
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void btnClear_Click_1(object sender, EventArgs e)
        {
            txtAccountId.Clear();
            txtAccountName.Clear();
            txtDeposit.Clear();
            txtDateCreated.Clear();

            dgvAccounts.ClearSelection();

            txtAccountName.Focus();
        }

        private void btnTotalCount_Click_1(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(*) FROM Accounts", con);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                lblTotalCount.Text = count.ToString();

                con.Close();
            }
            catch (Exception ex)
            {
                con.Close();
                MessageBox.Show(ex.Message);
            }
        }

        private void lblTotalCount_Click(object sender, EventArgs e)
        {

        }
    }
}