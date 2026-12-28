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

namespace SuperMarket.PL
{
    public partial class Login_manager : Form
    {
        SqlConnection con;
        public Login_manager()
        {
            InitializeComponent();
            con = new SqlConnection("Data Source = Ahmed;" +
               "Initial Catalog = supermarket;" +
               "Integrated Security = True");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            whoRU w = new whoRU();
            w.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string command = $"select * from Managers where " +
              $"Username='{txtUserName.Text}'"
              + $"and Password='{txtPassword.Text}'";
            SqlCommand cmd = new SqlCommand(command, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            if (txtUserName.Text == String.Empty || txtPassword.Text == String.Empty)
                MessageBox.Show("Please fill out all field.", "Required field", MessageBoxButtons.OK, MessageBoxIcon.Information);
            else
            {
                if (dt.Rows.Count > 0)
                {

                    Dashboard d = new Dashboard();
                    d.Username = txtUserName.Text;

                    txtUserName.Clear();
                    txtPassword.Clear();
                    d.Show();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password.", "Username or Password", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }





            }
            //string username = txtUserName.Text;

            //string con = "Data Source = Ahmed;" +
            //   "Initial Catalog = supermarket;" +
            //  "Integrated Security = True";
            //SqlConnection connection = new SqlConnection(con);

            //try
            //{
            //    connection.Open();
            //    string command = $"SELECT EmployeeName From Employees WHERE Username = '@val'";
            //    SqlCommand query = new SqlCommand(command, connection);
            //    query.Parameters.AddWithValue("@val1", username);

            //    object result = query.ExecuteScalar();

            //    if (result != null)
            //    {
            //        connection.Close();
            //        Dashboard d = new Dashboard(result.ToString());

            //        d.Show();
            //    }

            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show("The connection faild  " + ex.Message);
            //}




            ////con.Close();
            ////Dashboard d = new Dashboard();
            ////d.Show();
            ////this.Hide();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;

            }
        }

        private void Login_manager_Load(object sender, EventArgs e)
        {

        }
    }
}
