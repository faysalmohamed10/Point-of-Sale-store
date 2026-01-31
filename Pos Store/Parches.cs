using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace Pos_Store
{
    public partial class Parches : Form
    {
        public Parches()
        {
            InitializeComponent();

            // Load products when form is constructed
            LoadProducts();
        }

        private void purchasebtn_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate inputs
                if (cmbProduct.SelectedItem == null || cmbProduct.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a product from the list.", "Product Required",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    cmbProduct.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtQty.Text) || !int.TryParse(txtQty.Text, out int qty) || qty <= 0)
                {
                    MessageBox.Show("Please enter a valid positive quantity.", "Invalid Quantity",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQty.Focus();
                    txtQty.SelectAll();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtCost.Text) || !decimal.TryParse(txtCost.Text, out decimal cost) || cost <= 0)
                {
                    MessageBox.Show("Please enter a valid positive cost.", "Invalid Cost",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtCost.Focus();
                    txtCost.SelectAll();
                    return;
                }

                using (SqlConnection con = new SqlConnection(
                    @"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True"))
                {
                    string query = @"INSERT INTO Purchases (ProductID, Quantity, Cost, PurchaseDate)
                                     VALUES (@productId, @qty, @cost, @date)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        // Get the selected product ID
                        DataRowView selectedRow = cmbProduct.SelectedItem as DataRowView;
                        int productId = Convert.ToInt32(selectedRow["ProductID"]);

                        cmd.Parameters.AddWithValue("@productId", productId);
                        cmd.Parameters.AddWithValue("@qty", qty);
                        cmd.Parameters.AddWithValue("@cost", cost);
                        cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);

                        con.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        con.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Purchase Saved Successfully", "Success",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Clear inputs
                            txtQty.Clear();
                            txtCost.Clear();

                            // Refresh the DataGridView to show the new data
                            LoadPurchasesData();
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Database Error: {sqlEx.Message}\n\nPlease check your database connection and table structure.",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving purchase: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            frmMain frmMain = new frmMain();
            frmMain.Show();
            this.Hide(); // Optionally hide current form
        }

        private void Laodbtn_Click(object sender, EventArgs e)
        {
            LoadPurchasesData();
        }

        // Method to load data into DataGridView
        private void LoadPurchasesData()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(
                    @"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True"))
                {
                    string query = @"SELECT 
                                        p.PurchaseID,
                                        pr.ProductName,
                                        p.Quantity,
                                        p.Cost,
                                        p.PurchaseDate
                                     FROM Purchases p
                                     INNER JOIN Products pr ON p.ProductID = pr.ProductID
                                     ORDER BY p.PurchaseDate DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        da.SelectCommand.Parameters.AddWithValue(
                   "@name", "%" + txtSearch.Text + "%");
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;

                        // Optional: Format the DataGridView columns
                        if (dataGridView1.Columns.Count > 0)
                        {
                            dataGridView1.Columns["Cost"].DefaultCellStyle.Format = "C2"; // Currency format
                            dataGridView1.Columns["PurchaseDate"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm";
                            dataGridView1.AutoResizeColumns();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading purchases: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Load products into combo box
        private void LoadProducts()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(
                    @"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True"))
                {
                    // First, let's check if Products table exists and has data
                    string checkQuery = "SELECT COUNT(*) FROM Products";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, con))
                    {
                        con.Open();
                        int productCount = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (productCount == 0)
                        {
                            MessageBox.Show("No products found in the database. Please add products first.",
                                "No Products", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            con.Close();
                            return;
                        }

                        // Load products
                        string productQuery = "SELECT ProductID, ProductName, Price FROM Products ORDER BY ProductName";
                        using (SqlCommand cmd = new SqlCommand(productQuery, con))
                        {
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                DataTable dt = new DataTable();
                                dt.Load(reader);

                                // Bind to combo box
                                cmbProduct.DataSource = dt;
                                cmbProduct.DisplayMember = "ProductName"; // What user sees
                                cmbProduct.ValueMember = "ProductID";    // Hidden value for database

                                // Add a default selection
                                if (cmbProduct.Items.Count > 0)
                                {
                                    cmbProduct.SelectedIndex = 0;
                                }

                                // Make it dropdown only (no typing)
                                cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;

                                // Show message about how many products loaded
                                Console.WriteLine($"{productCount} products loaded into combo box.");
                            }
                        }
                        con.Close();
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Database Error: {sqlEx.Message}\n\nPlease ensure:\n" +
                    "1. The database 'POS_DB' exists\n" +
                    "2. There's a 'Products' table with 'ProductID' and 'ProductName' columns\n" +
                    "3. You have read permissions on the table",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}\n\nPlease contact support.",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Form load event
        private void Parches_Load(object sender, EventArgs e)
        {
            try
            {
                // Set default date to today
                dateTimePicker1.Value = DateTime.Now;

                // Load purchases data
                LoadPurchasesData();

                // Products are already loaded in constructor, but we can refresh if needed
                if (cmbProduct.Items.Count == 0)
                {
                    LoadProducts();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error initializing form: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Optional: Display product info when selected
        private void cmbProduct_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProduct.SelectedItem != null && cmbProduct.SelectedItem is DataRowView)
            {
                try
                {
                    DataRowView selectedRow = cmbProduct.SelectedItem as DataRowView;
                    string productName = selectedRow["ProductName"].ToString();

                    // Check if Price column exists before accessing it
                    if (selectedRow.Row.Table.Columns.Contains("Price"))
                    {
                        string price = Convert.ToDecimal(selectedRow["Price"]).ToString("C2");
                        Console.WriteLine($"Selected: {productName} - {price}");
                    }
                    else
                    {
                        Console.WriteLine($"Selected: {productName}");
                    }
                }
                catch (Exception ex)
                {
                    // Silent fail - just don't show anything if there's an error
                    Console.WriteLine($"Error in selection: {ex.Message}");
                }
            }
        }

        // Optional: Add a Refresh button to your form and connect it to this method
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadProducts();
            LoadPurchasesData();
            MessageBox.Show("Data refreshed successfully.", "Refresh Complete",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(
                    @"Data Source=DESKTOP-5I1MK9Q\SQLEXPRESS;Initial Catalog=POS_DB;Integrated Security=True"))
                {
                    string query = @"SELECT 
                                p.PurchaseID,
                                pr.ProductName,
                                p.Quantity,
                                p.Cost,
                                p.PurchaseDate
                             FROM Purchases p
                             INNER JOIN Products pr ON p.ProductID = pr.ProductID
                             WHERE pr.ProductName LIKE @search
                                OR p.PurchaseID LIKE @search
                             ORDER BY p.PurchaseDate DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        da.SelectCommand.Parameters.AddWithValue(
                            "@search", "%" + txtSearch.Text + "%");

                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
    }
