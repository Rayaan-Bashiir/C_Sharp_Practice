using Microsoft.Data.SqlClient;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace information
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        string constring =
    @"Data Source=DESKTOP-0QMCLAL\SQLEXPRESS;Initial Catalog=University;Integrated Security=True;TrustServerCertificate=True;Connect Timeout=60;
      Initial Catalog=University;
      Integrated Security=True;
      TrustServerCertificate=True;";
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void lblFullName_Click(object sender, EventArgs e)
        {

        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                //sqlconnection
                SqlConnection con = new SqlConnection(constring);

                //string query 
                string query = "select*from student";
                //load data into sqldataadapters
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                // dataset or data datble to store
                DataSet ds = new DataSet();
                //FILL DATASET data using Fill  method
                da.Fill(ds);
                //dispalay data using (DATA Gridview)

                dgvStudent.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(@"Server=DESKTOP-0QMCLAL\SQLEXPRESS;Database=University;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                string sql = "INSERT INTO Student (StID, FullName, Age, Mobile) VALUES (@StID, @FullName, @Age, @Mobile)";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@StID", int.Parse(txtID.Text.Trim()));
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Age", int.Parse(txtAge.Text.Trim()));
                    cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim());

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Added successfully");
            btnRead_Click(sender, e);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(@"Server=DESKTOP-0QMCLAL\SQLEXPRESS;Database=University;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                string sql = "UPDATE Student SET FullName = @FullName, Age = @Age, Mobile = @Mobile WHERE StID = @StID";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@StID", int.Parse(txtID.Text.Trim()));
                    cmd.Parameters.AddWithValue("@FullName", txtFullName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Age", int.Parse(txtAge.Text.Trim()));
                    cmd.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim());

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Updated successfully" : "ID not found");
                }
            }
            btnRead_Click(sender, e);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(@"Server=DESKTOP-0QMCLAL\SQLEXPRESS;Database=University;Trusted_Connection=True;TrustServerCertificate=True;"))
            {
                string sql = "DELETE FROM Student WHERE StID = @StID";
                using (SqlCommand cmd = new SqlCommand(sql, con))
                {
                    cmd.Parameters.AddWithValue("@StID", int.Parse(txtID.Text.Trim()));

                    con.Open();
                    int rows = cmd.ExecuteNonQuery();
                    MessageBox.Show(rows > 0 ? "Deleted successfully" : "ID not found");
                }
            }
            btnRead_Click(sender, e);
        }
    }
}



