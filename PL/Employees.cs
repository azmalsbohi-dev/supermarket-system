using Newtonsoft.Json;
using SuperMarket.PL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SuperMarket
{
    public partial class Employees : Form
    {
        public Employees()
        {
            InitializeComponent();
        }

        public DataTable Select_Employee()
        {
            //Step 1: Create Sql Connection
            string con = "Data Source = Ahmed;" +
               "Initial Catalog = supermarket;" +
              "Integrated Security = True";
            SqlConnection connection = new SqlConnection(con);

            //Create Datatable to hold the records from the database
            DataTable dt = new DataTable();

            try
            {
                //Step 2; Writing SQL Query
                string sql = "SELECT * FROM Employees";
                //Step 3: Create Sql Command using sql and conn
                SqlCommand cmd = new SqlCommand(sql, connection);
                //Step 4: Create SQL DAta Adapter Using cmd to get records
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                //Step 5: Open Connection
                connection.Open();
                //Step 6: Use Adapter to Fill dt
                adapter.Fill(dt);
            }
            catch (Exception ex)
            {

            }
            finally
            {
                //STep 7:Close Connection
                connection.Close();
            }
            return dt;
        }





        private void Employees_Load(object sender, EventArgs e)
        {

            DataTable dt = Select_Employee();
            dataGridViewEmp.DataSource = dt;
            

           
                
          

        }

      

      
      
       

       

        private void btnModify_Click(object sender, EventArgs e)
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
                string command = $"UPDATE Employees SET EmployeeName = @val1, EmployeePhoneNumber = @val2, Email = @val3, Salary = @val4, Username = @val5, Password = @val6 WHERE EmployeeName = @val7";
                SqlCommand query = new SqlCommand(command, connection);
                query.Parameters.AddWithValue("@val1", EmployeeName);
                query.Parameters.AddWithValue("@val2", EmployeePhoneNumber);
                query.Parameters.AddWithValue("@val3", Email);
                query.Parameters.AddWithValue("@val4", float.Parse(Salary));
                query.Parameters.AddWithValue("@val5", Username);
                query.Parameters.AddWithValue("@val6", Password);
                query.Parameters.AddWithValue("@val7", EmployeeName);

                int RowsAffected = query.ExecuteNonQuery();
                if (RowsAffected > 0)
                {
                    connection.Close();
                    MessageBox.Show("The Modify is Done ", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBoxEmployeeName.Text = "";
                    textBoxEmail.Text = "";
                    textBoxPhoneNum.Text = "";
                    textBoxUsername.Text = "";
                    textBoxSalary.Text = "";
                    textBoxPassword.Text = "";
                    DataTable dt = Select_Employee();
                    dataGridViewEmp.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("There is Problem ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show( ex.Message);

            }
        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            (dataGridViewEmp.DataSource as DataTable).DefaultView.RowFilter = string.Format("EmployeeName LIKE '%{0}%' OR Username LIKE '%{0}%'" +
               " OR Email LIKE '%{0}%'", txtSearch.Text);
        }

        private void dataGridViewEmp_RowHeaderMouseDoubleClick_1(object sender, DataGridViewCellMouseEventArgs e)
        {
            dataGridViewEmp.RowHeaderMouseDoubleClick += dataGridViewEmp_RowHeaderMouseDoubleClick_1;

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewEmp.Rows[e.RowIndex];
                string selectValueName = row.Cells["EmployeeName"].Value.ToString();
                string selectValueEmail = row.Cells["Email"].Value.ToString();
                string selectValuePhone = row.Cells["EmployeePhoneNumber"].Value.ToString();
                string selectValueSalary = row.Cells["Salary"].Value.ToString();
                string selectValueUsername = row.Cells["Username"].Value.ToString();
                string selectValuePassword = row.Cells["Password"].Value.ToString();




                textBoxEmployeeName.Text = selectValueName;
                textBoxUsername.Text = selectValueUsername;
                textBoxPassword.Text = selectValuePassword;
                textBoxEmail.Text = selectValueEmail;
                textBoxPhoneNum.Text = selectValuePhone;
                textBoxSalary.Text = selectValueSalary;

            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Dashboard d = new Dashboard();
            d.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {

            Dashboard d = new Dashboard();
            d.Show();
            this.Hide();
        }
    }
}
