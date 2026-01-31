using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Pos_Store
{
    public partial class Product : Form
    {
        SqlConnection con = new SqlConnection(
          @"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True");

        int productId = 0;
        public Product()
        {
            InitializeComponent();
        }


        private void Product_Load(object sender, EventArgs e)
        {

        }


        private void LoadProducts()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                  "SELECT * FROM Sales", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void Savebtn_Click(object sender, EventArgs e)
        {
            // Data Source = DESKTOP - 5I1MK9Q\SQLEXPRESS; Initial Catalog = POS_DB; Integrated Security = True; Trust Server Certificate = True
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True");
            //SqlConnection con = DBConnection.GetConnection();
            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Products VALUES(@n,@p,@q)", con);

            cmd.Parameters.AddWithValue("@n", textName.Text);
            cmd.Parameters.AddWithValue("@p", textprice.Text);
            cmd.Parameters.AddWithValue("@q", textQty.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Product Saved");
        }

           /* SqlCommand cmd = new SqlCommand(
             "INSERT INTO Products(ProductName, Price, Stock) VALUES(@n,@p,@q)", con);

            cmd.Parameters.AddWithValue("@n", textName.Text);
            cmd.Parameters.AddWithValue("@p", decimal.Parse(textprice.Text));
            cmd.Parameters.AddWithValue("@q", int.Parse(textQty.Text));

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Product Saved");
            LoadProducts();
            Clear();
        }*/

        private void button5_Click(object sender, EventArgs e)
        {
            frmMain frmMain = new frmMain();
            frmMain.Show();

        }




        private void dgvProducts_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                //productId = Convert.ToInt32(row.Cells["ProductID"].Value);
                textName.Text = row.Cells["ProductName"].Value.ToString();
                textprice.Text = row.Cells["Price"].Value.ToString();
                textQty.Text = row.Cells["Stock"].Value.ToString();
            }
        }


        private void updatebtn_Click(object sender, EventArgs e)
        {

            if (productId == 0)
            {
                MessageBox.Show("Select product first");
                return;
            }
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True");

            SqlCommand cmd = new SqlCommand(
             "UPDATE Products SET ProductName=@n, Price=@p, Stock=@q WHERE ProductID=@id", con);

            cmd.Parameters.AddWithValue("@n", textName.Text);
            cmd.Parameters.AddWithValue("@p", decimal.Parse(textprice.Text));
            cmd.Parameters.AddWithValue("@q", int.Parse(textQty.Text));
            cmd.Parameters.AddWithValue("@id", productId);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        
        }

        private void Delatebtn_Click(object sender, EventArgs e)
        {


            if (productId == 0)
            {
                MessageBox.Show("Select product first");
                return;
            }
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True");

            SqlCommand cmd = new SqlCommand(
                "DELETE FROM Products WHERE ProductID=@id", con);
            cmd.Parameters.AddWithValue("@id", productId);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Product Deleted");
            LoadProducts();
            Clear();
        }

        private void Clearbtn_Click(object sender, EventArgs e)
        {
            Clear();
        }

        private void Clear()
        {
            productId = 0;
            textName.Clear();
            textprice.Clear();
            textQty.Clear();
        }

        private void Laodbtn_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True");
            // SqlConnection con = DBConnection.GetConnection();
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT * FROM Products", con);

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                MessageBox.Show("Please enter product name to search");
                return;
            }

            SqlDataAdapter da = new SqlDataAdapter(
                @"SELECT * FROM Products 
          WHERE ProductName LIKE @name", con);

            da.SelectCommand.Parameters.AddWithValue(
                "@name", "%" + txtSearch.Text + "%");

            DataTable dt = new DataTable();
            da.Fill(dt);

            dataGridView1.DataSource = dt;
        }
    }
    }

    
