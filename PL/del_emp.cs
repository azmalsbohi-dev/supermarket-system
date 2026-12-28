using Newtonsoft.Json;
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

namespace SuperMarket.PL
{
    public partial class del_emp : Form
    {
        public del_emp()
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

        private void del_emp_Load(object sender, EventArgs e)
        {
            DataTable dt = Select_Employee();
            dataGridViewEmp.DataSource = dt;
           

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {

            //(dataGridViewEmp.DataSource as DataTable).DefaultView.RowFilter = string.Format("EmployeeName LIKE '%{0}%' OR Username LIKE '%{0}%' OR Password LIKE '%{0}%' OR Email LIKE '%{0}%' OR EmployeePhoneNumber LIKE '%{0}%' OR Salary LIKE '%{0}%'", txtSearch.Text);
            (dataGridViewEmp.DataSource as DataTable).DefaultView.RowFilter = string.Format("EmployeeName LIKE '%{0}%' OR Username LIKE '%{0}%'" +
                " OR Email LIKE '%{0}%'", txtSearch.Text);

            //(dataGridViewEmp.DataSource as DataTable).DefaultView.RowFilter = string.Format("EmployeeName LIKE '%{0}%' OR Username LIKE '%{0}%'", txtSearch.Text);



            //string searchVal = txtSearch.Text;

            //foreach (DataGridViewRow dataGridViewRow in dataGridViewEmp.Rows)
            //{
            //    foreach (DataGridViewCell cell in dataGridViewRow.Cells)
            //    {
            //        if (cell.Value != null && cell.Value.ToString().Contains(searchVal))
            //        {
            //            dataGridViewRow.Selected = true;
            //            dataGridViewEmp.FirstDisplayedScrollingRowIndex = dataGridViewRow.Index;
            //            return;
            //        }
            //    }
            //}


        }

        private void dataGridViewEmp_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dataGridViewEmp.RowHeaderMouseDoubleClick += dataGridViewEmp_RowHeaderMouseDoubleClick;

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

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            string Emp_Name = textBoxEmployeeName.Text;
            string con = "Data Source = Ahmed;" +
             "Initial Catalog = supermarket;" +
            "Integrated Security = True";
            SqlConnection connection = new SqlConnection(con);

            try
            {
               
               
                connection.Open();
                string command = $"DELETE FROM Employees WHERE EmployeeName = @val1";
                SqlCommand query = new SqlCommand(command, connection);
                query.Parameters.AddWithValue("@val1", Emp_Name);             
                int RowsAffected = query.ExecuteNonQuery();
                if (RowsAffected > 0)
                {
                    connection.Close();
                    MessageBox.Show("TheDelete is Done ", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            catch(Exception ex)
            {
                MessageBox.Show("The connection faild  ");

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

            Dashboard d = new Dashboard();
            d.Show();
            this.Hide();
        }

        private void textBoxNumEmp_TextChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {

            Dashboard d = new Dashboard();
            d.Show();
            this.Hide();
        }

        private void dataGridViewEmp_DoubleClick(object sender, EventArgs e)
        {
            
        }

        private void dataGridViewEmp_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void textBoxPassword_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelPassword_Click(object sender, EventArgs e)
        {

        }

        private void textBoxPhoneNum_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelPhoneNumber_Click(object sender, EventArgs e)
        {

        }

        private void textBoxEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxUsername_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelUsername_Click(object sender, EventArgs e)
        {

        }

        private void textBoxEmployeeName_TextChanged(object sender, EventArgs e)
        {

        }

        private void labelEmployeeName_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBoxSalary_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
    

