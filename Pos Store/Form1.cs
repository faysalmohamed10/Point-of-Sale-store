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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Loginbutton1_Click(object sender, EventArgs e)
        {



            if (string.IsNullOrWhiteSpace(textuser.Text) || string.IsNullOrWhiteSpace(textpassword.Text))
            {
                MessageBox.Show("please enter all fields.", "validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string correctUserName = "faysal";
            string correctPassword = "123";


            if (textuser.Text == correctUserName && textpassword.Text == correctPassword)
            {

                MessageBox.Show("Login successfully", "success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmMain frmMain = new frmMain();
                frmMain.Show();

            }
            else
            {

                MessageBox.Show("invalid username or password.", "Login failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }
    }
}
