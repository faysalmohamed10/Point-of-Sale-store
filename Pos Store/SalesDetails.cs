using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pos_Store
{
    public partial class SalesDetails : Form
    {
        SqlConnection con = new SqlConnection(
            @"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True");

        public SalesDetails()
        {
            InitializeComponent();
            LoadSalesIDs();
        }
        private void LoadSalesIDs()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT SaleID FROM Sales", con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbSaleID.DisplayMember = "SaleID";
            cmbSaleID.ValueMember = "SaleID";
            cmbSaleID.DataSource = dt;
        }

        private void loadbtn_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter(
               @"SELECT sd.SaleDetailID,
                         p.ProductName,
                         sd.Quantity,
                         sd.Price,
                         sd.SubTotal
                  FROM SalesDetails sd
                  JOIN Products p ON sd.ProductID = p.ProductID
                  WHERE sd.SaleID = @sid", con);

            da.SelectCommand.Parameters.AddWithValue(
                "@sid", cmbSaleID.SelectedValue);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvSalesDetails.DataSource = dt;

        }

        private void closebtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
