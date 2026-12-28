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
    public partial class add_pro : Form
    {
        public add_pro()
        {
            InitializeComponent();
        }

        private void buttonSave_Click(object sender, EventArgs e)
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
                string command = $"INSERT INTO Products(ProductName, Description, Quantity, Price) VALUES(@val1, @val2, @val3, @val4)";
                SqlCommand query = new SqlCommand(command, connection);
                query.Parameters.AddWithValue("@val1", ProductName);
                query.Parameters.AddWithValue("@val2", Description);
                query.Parameters.AddWithValue("@val3", Quantity);
                query.Parameters.AddWithValue("@val4", float.Parse(Price));
                
                int RowsAffected = query.ExecuteNonQuery();
                if (RowsAffected > 0)
                {
                    connection.Close();
                    MessageBox.Show("The Add is Done ", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    textBoxProductName.Text = "";
                    textBoxDescrip.Text = "";
                    textBoxQuantity.Text = "";
                    textBoxPrice.Text = "";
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

       
       

        private void button7_Click_1(object sender, EventArgs e)
        {
            Dashboard_employee d = new Dashboard_employee();
            d.Show();
            this.Hide();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Dashboard_employee d = new Dashboard_employee();
            d.Show();
            this.Hide();
        }

        private void add_pro_Load(object sender, EventArgs e)
        {

        }
    }
}
