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
    public partial class PurchaseDetails : Form
    {
        SqlConnection con = new SqlConnection(
          @"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True");

        public PurchaseDetails()
        {
            InitializeComponent();
            LoadPurchaseIDs();
        }
        // Load Purchase IDs
        private void LoadPurchaseIDs()
        {
            SqlDataAdapter da = new SqlDataAdapter(
                "SELECT PurchaseID FROM Purchases", con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbPurchaseID.DisplayMember = "PurchaseID";
            cmbPurchaseID.ValueMember = "PurchaseID";
            cmbPurchaseID.DataSource = dt;
        }

        private void loadbtn_Click(object sender, EventArgs e)
        {
            SqlDataAdapter da = new SqlDataAdapter(
              @"SELECT pd.PurchaseDetailID,
                         p.ProductName,
                         pd.Quantity,
                         pd.CostPrice,
                         (pd.Quantity * pd.CostPrice) AS TotalCost
                  FROM PurchaseDetails pd
                  JOIN Products p ON pd.ProductID = p.ProductID
                  WHERE pd.PurchaseID = @pid", con);

            da.SelectCommand.Parameters.AddWithValue(
                "@pid", cmbPurchaseID.SelectedValue);

            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvPurchaseDetails.DataSource = dt;
        }

        private void clodebtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
