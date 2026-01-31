using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Pos_Store
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void productbutton_Click(object sender, EventArgs e)
        {
            Product product = new Product();
            product.Show();
        }

        private void Salebutton_Click(object sender, EventArgs e)
        {
           Sale sale = new Sale();
            sale.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Parches parches = new Parches();
            parches.Show();
        }

        private void reportsbutton_Click(object sender, EventArgs e)
        {
            Report sb = new Report();
            sb.Show();
        }

        private void dashbordbutton_Click(object sender, EventArgs e)
        {
            Dashboard dash = new Dashboard();
            dash.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SalesDetails salesDetails   = new SalesDetails();
            salesDetails.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            PurchaseDetails purchaseDetails = new PurchaseDetails();
            purchaseDetails.Show();
        }
    }
}
