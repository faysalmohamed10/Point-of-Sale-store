using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pos_Store
{
    public partial class Report : Form
    {
        public Report()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
           // Data Source = DESKTOP - 5I1MK9Q\SQLEXPRESS; Initial Catalog = POS_DB; Integrated Security = True; Trust Server Certificate = True
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True");
            // SqlConnection con = DBConnection.GetConnection();
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Products", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            frmMain frmMain = new frmMain();
            frmMain.Show();
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            int saleID = Convert.ToInt32(
        dataGridView1.SelectedRows[0].Cells["SaleID"].Value);

            int qty = Convert.ToInt32(
                dataGridView1.SelectedRows[0].Cells["Quantity"].Value);

            decimal total = Convert.ToDecimal(
                dataGridView1.SelectedRows[0].Cells["TotalPrice"].Value);

            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True");

           // SqlConnection con = DBConnection.GetConnection();
            SqlCommand cmd = new SqlCommand(
                "UPDATE Sales SET Quantity=@q, TotalPrice=@t WHERE SaleID=@id", con);

            cmd.Parameters.AddWithValue("@q", qty);
            cmd.Parameters.AddWithValue("@t", total);
            cmd.Parameters.AddWithValue("@id", saleID);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Record Updated Successfully");
        }

        private void Delatebtn_Click(object sender, EventArgs e)
        {
            int saleID = Convert.ToInt32(
        dataGridView1.SelectedRows[0].Cells["SaleID"].Value);

            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True");

           // SqlConnection con = DBConnection.GetConnection();
            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Sales WHERE SaleID=@id", con);

            cmd.Parameters.AddWithValue("@id", saleID);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Record Deleted Successfully");
        }
    }
}
