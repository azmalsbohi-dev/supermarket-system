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
using SuperMarket.PL;
using SuperMarket.Classes;



namespace SuperMarket
{
    public partial class Login : Form
    {
        SqlConnection con;

        public Login()
        {
            InitializeComponent();
            con = new SqlConnection("Data Source = Ahmed;" +
                "Initial Catalog = supermarket;" +
                "Integrated Security = True");

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            string command = $"select * from Employees where " +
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




                    //con.Open();
                    //string username = txtUserName.Text;
                    //string whoRU = $"SELECT EmployeeName From Employees WHERE Username = '@val'";
                    //SqlCommand query_who = new SqlCommand(whoRU, con);

                    //query_who.Parameters.AddWithValue("@val", username);
                    //object result = query_who.ExecuteScalar();

                    //if (result != null)
                    //{
                    //    Dashboard_employee d = new Dashboard_employee(result.ToString());

                    //    d.Show();
                    //}
                    //else
                    //{
                    //    MessageBox.Show("No");
                    //}
                    //    con.Close();

                    Dashboard_employee d = new Dashboard_employee();
                    d.Username = txtUserName.Text;
                   

                    txtUserName.Clear();
                    txtPassword.Clear();
                    d.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password.", "Username or Password", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
              




            }
        }

        private void Login_Load(object sender, EventArgs e)
        {
           
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked == true)
            {
                txtPassword.UseSystemPasswordChar = false;
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            whoRU w = new whoRU();
            w.Show();
            this.Hide();
        }
    }
}
