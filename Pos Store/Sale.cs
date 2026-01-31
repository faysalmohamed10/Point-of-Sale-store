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
    public partial class Sale : Form
    {
        public Sale()
        {
            InitializeComponent();
        }

        private void salebtn_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True");
            int qty = int.Parse(txtQty.Text);
            decimal price = decimal.Parse(txtPrice.Text);
            decimal total = qty * price;

           // SqlConnection con = DBConnection.GetConnection();
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Sales(ProductID,Quantity,TotalPrice) VALUES(@p,@q,@t)", con);

            cmd.Parameters.AddWithValue("@p", cmbProduct.SelectedValue);
            cmd.Parameters.AddWithValue("@q", qty);
            cmd.Parameters.AddWithValue("@t", total);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Sale Completed");
        }

        private void Sale_Load(object sender, EventArgs e)
        {
           SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True");
            //SqlConnection con = DBConnection.GetConnection();
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT ProductID, ProductName FROM Products", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbProduct.DataSource = dt;
            cmbProduct.DisplayMember = "ProductName";
            cmbProduct.ValueMember = "ProductID";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            frmMain frmMain = new frmMain();
            frmMain.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void txtQty_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void Laodbtn_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True");
            // SqlConnection con = DBConnection.GetConnection();
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Sales", con);
            da.SelectCommand.Parameters.AddWithValue(
        "@name", "%" + txtSearch.Text + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void buttonsearch_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True");

            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT Sales.SaleID, Products.ProductName, Sales.Quantity, Sales.TotalPrice " +
                "FROM Sales INNER JOIN Products ON Sales.ProductID = Products.ProductID " +
                "WHERE Products.ProductName LIKE @search OR Sales.ProductID LIKE @search",
                con);

            da.SelectCommand.Parameters.AddWithValue("@search", "%" + txtSearch.Text + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void txtSearch_Click(object sender, EventArgs e)
        {

        }
    }
}
