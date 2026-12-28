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
    public partial class add_emp : Form
    {
       
        public add_emp()
        {
            InitializeComponent();
           
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            string EmployeeName = textBoxEmployeeName.Text;
            string EmployeePhoneNumber = textBoxPhoneNum.Text;
            string Email = textBoxEmail.Text;
            string Salary = textBoxSalary.Text;
            string Username = textBoxUsername.Text;
            string Password = textBoxPassword.Text;
            string con = "Data Source = Ahmed;" +
                "Initial Catalog = supermarket;" +
               "Integrated Security = True";
            SqlConnection connection = new SqlConnection(con);

            try
            {
                connection.Open();
                string command = $"INSERT INTO Employees(EmployeeName, EmployeePhoneNumber, Email, salary, Username, Password) VALUES(@val1, @val2, @val3, @val4, @val5, @val6)";
                SqlCommand query = new SqlCommand(command, connection);
                query.Parameters.AddWithValue("@val1", EmployeeName);
                query.Parameters.AddWithValue("@val2", EmployeePhoneNumber);
                query.Parameters.AddWithValue("@val3", Email);
                query.Parameters.AddWithValue("@val4", float.Parse(Salary));
                query.Parameters.AddWithValue("@val5", Username);
                query.Parameters.AddWithValue("@val6", Password);
                int RowsAffected = query.ExecuteNonQuery();
                if(RowsAffected > 0)
                {
                    connection.Close();
                    MessageBox.Show("The Add is Done ", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBoxEmployeeName.Text = "";
                    textBoxEmail.Text = "";
                    textBoxPhoneNum.Text = "";
                    textBoxUsername.Text = "";
                    textBoxSalary.Text = "";
                    textBoxPassword.Text = "";
                }
                else
                {
                    MessageBox.Show("There is Problem ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
            catch(Exception ex)
            {
                MessageBox.Show( ex.Message);

            }




            



        }

        private void button2_Click(object sender, EventArgs e)
        {

            Dashboard d = new Dashboard();
            d.Show();
            this.Hide();
        }

        private void add_emp_Load(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

            Dashboard d = new Dashboard();
            d.Show();
            this.Hide();
        }
    }
}
