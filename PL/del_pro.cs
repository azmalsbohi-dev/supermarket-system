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
    public partial class del_pro : Form
    {


        public del_pro()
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

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            string Pro_Name = textBoxProductName.Text;
            string con = "Data Source = Ahmed;" +
             "Initial Catalog = supermarket;" +
            "Integrated Security = True";
            SqlConnection connection = new SqlConnection(con);

            try
            {


                connection.Open();
                string command = $"DELETE FROM Products WHERE ProductName = @val1";
                SqlCommand query = new SqlCommand(command, connection);
                query.Parameters.AddWithValue("@val1", Pro_Name);
                int RowsAffected = query.ExecuteNonQuery();
                if (RowsAffected > 0)
                {
                    connection.Close();
                    MessageBox.Show("The Delete is Done ", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBoxProductName.Text = "";
                    textBoxPrice.Text = "";
                    textBoxDescrip.Text = "";
                    textBoxQuantity.Text = "";
                    //DataTable dt = Select_Product();
                    //dataGridView1.DataSource = dt;

                }
                else
                {
                    MessageBox.Show("There is Problem ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
            catch (Exception ex )
            {
                MessageBox.Show("The connection faild  "+ex);

            }

        }

        private void button2_Click(object sender, EventArgs e)
        {
            Dashboard_employee d = new Dashboard_employee();
            d.Show();
            this.Hide();
        }

        private void del_pro_Load(object sender, EventArgs e)
        {
            DataTable dt = Select_Product();
            dataGridView1.DataSource = dt;
           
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

        private void textBoxProductName_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxNumPro_TextChanged(object sender, EventArgs e)
        {

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Dashboard_employee d = new Dashboard_employee();
            d.Show();
            this.Hide();
        }
    }
}
