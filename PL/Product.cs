using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using Newtonsoft.Json;
using SuperMarket.Classes;
using SuperMarket.PL;

namespace SuperMarket
{
    public partial class Product : Form
    {
        public int ProductID { get; internal set; }
        public string Productname { get; internal set; }
        public decimal Price { get; internal set; }
        public int Quantity { get; internal set; }
        public decimal Total { get; internal set; }

        public Product()
        {
            InitializeComponent();
        }

        public DataTable Select_Product()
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
                string sql = "SELECT * FROM Products";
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

        private void Form1_Load(object sender, EventArgs e)
        {
            DataTable dt = Select_Product();
            dataGridView1.DataSource = dt;
           


        }

        private void button4_Click(object sender, EventArgs e)
        {
          
        }

        private void textBoxProductID_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
          


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void textBoxQuantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
           

        }

        private void buttonUpdate_Click(object sender, EventArgs e)
        {

        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
           
        }

        private void textSearch_TextChanged(object sender, EventArgs e)
        {
            (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Format("ProductName LIKE '%{0}%'", textSearch.Text);
        }

       

        private void dataGridView1_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dataGridView1.RowHeaderMouseDoubleClick += dataGridView1_RowHeaderMouseDoubleClick;

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                string selectValueName = row.Cells["ProductName"].Value.ToString();
                string selectValuePrice = row.Cells["Price"].Value.ToString();
                string selectValueDes = row.Cells["Description"].Value.ToString();
                string selectValueQ = row.Cells["Quantity"].Value.ToString();



                textBoxProductName.Text = selectValueName;
                textBoxPrice.Text = selectValuePrice;
                textBoxDescrip.Text = selectValueDes;
                textBoxQuantity.Text = selectValueQ;
            }
        }

        private void btnModify_Click(object sender, EventArgs e)
        {
            string ProductName = textBoxProductName.Text;
            string Description = textBoxDescrip.Text;
            string Quantity = textBoxQuantity.Text;
            string Price = textBoxPrice.Text;
            string con = "Data Source = Ahmed;" +
             "Initial Catalog = supermarket;" +
            "Integrated Security = True";
            SqlConnection connection = new SqlConnection(con);

            try
            {


                connection.Open();
                string command = $"UPDATE Products SET ProductName = @val1, Description = @val2, Quantity = @val3, Price = @val4 WHERE ProductName = @val5";
                SqlCommand query = new SqlCommand(command, connection);
                query.Parameters.AddWithValue("@val1", ProductName);
                query.Parameters.AddWithValue("@val2", Description);
                query.Parameters.AddWithValue("@val3", Quantity);
                query.Parameters.AddWithValue("@val4", float.Parse(Price));
                query.Parameters.AddWithValue("@val5", ProductName);

                int RowsAffected = query.ExecuteNonQuery();
                if (RowsAffected > 0)
                {
                    connection.Close();
                    MessageBox.Show("The Modify is Done ", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                   // dataGridView1.Rows.Clear();
                    textBoxProductName.Text = "";
                    textBoxDescrip.Text = "";
                    textBoxQuantity.Text = "";
                    textBoxPrice.Text = "";
                    DataTable dt = Select_Product();
                    dataGridView1.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("There is Problem ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);

            }
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Dashboard_employee d = new Dashboard_employee();
            d.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Dashboard_employee d = new Dashboard_employee();
            d.Show();
            this.Hide();
        }
    }
}
