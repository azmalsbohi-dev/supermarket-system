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
    public partial class Sales : Form
    {
        BindingList<Product> selectedProducts = new BindingList<Product>();
        double sum = 0;

        public string Username;
        DataTable sales = new DataTable();


        public Sales()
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

        private void Sales_Load(object sender, EventArgs e)
        {
            textBoxQuantity.Text = 1.ToString();


            //TODO: This line of code loads data into the 'supermarketDataSet.Bills' table.You can move, or remove it, as needed.
            //    this.billsTableAdapter.Fill(this.supermarketDataSet.Bills);
            DataTable dt = Select_Product();
            dataGridViewSale.DataSource = dt;
            // labelUsername.Text = Username;

            dataGridView2.AutoGenerateColumns = false;
            DataGridViewTextBoxColumn column = new DataGridViewTextBoxColumn();
            column.DataPropertyName = "ProductID"; // اسم الخاصية في الكائن المصدر
            column.HeaderText = "رقم المنتج"; // النص الذي سيظهر في رأس العمود
            dataGridView2.Columns.Add(column);

            DataGridViewTextBoxColumn column2 = new DataGridViewTextBoxColumn();
            column2.DataPropertyName = "ProductName"; // اسم الخاصية في الكائن المصدر
            column2.HeaderText = "اسم المنتج"; // النص الذي سيظهر في رأس العمود
            dataGridView2.Columns.Add(column2);

            DataGridViewTextBoxColumn column3 = new DataGridViewTextBoxColumn();
            column3.DataPropertyName = "Price"; // اسم الخاصية في الكائن المصدر
            column3.HeaderText = "سعر المنتج"; // النص الذي سيظهر في رأس العمود
            dataGridView2.Columns.Add(column3);

            // إنشاء عمود جديد
            DataGridViewTextBoxColumn quantityColumn = new DataGridViewTextBoxColumn();

            // تعيين اسم العمود
            quantityColumn.DataPropertyName = "Quantity";

            // تعيين العنوان الذي سيظهر في رأس العمود
            quantityColumn.HeaderText = "الكمية";

            // إضافة العمود إلى DataGridView
            dataGridView2.Columns.Add(quantityColumn);

            //DataGridViewTextBoxColumn column4 = new DataGridViewTextBoxColumn();
            //column4.Name = "Total"; // اسم الخاصية في الكائن المصدر
            //column4.HeaderText = "الاجمالي"; // النص الذي سيظهر في رأس العمود
            //dataGridView2.Columns.Add(column4);


            //dataGridView2.Columns.Add("TotalPrice", "Total Price");






        }


        private void textBoxProductName_TextChanged(object sender, EventArgs e)
        {

        }




        private void btnPay_Click(object sender, EventArgs e)
        {



        }


        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {



        }



        private void textBoxEmployeeID_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxTotal_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBoxQuantity_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {



        }

        private void dataGridViewSale_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }



        private void button6_Click(object sender, EventArgs e)
        {
            DialogResult dr = MessageBox.Show("Are You Sure?", "Confirms", MessageBoxButtons.YesNo);
            if (dr.ToString() == "Yes")
            {

                Application.Exit();

            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            labelDate.Text = DateTime.Now.ToString();

        }

        private void textBox2_TextChanged_1(object sender, EventArgs e)
        {
            (dataGridViewSale.DataSource as DataTable).DefaultView.RowFilter = string.Format("ProductName LIKE '%{0}%'", textBox2.Text);

        }

        private void dataGridViewSale_RowHeaderMouseDoubleClick(object sender, DataGridViewCellMouseEventArgs e)
        {
            dataGridViewSale.RowHeaderMouseDoubleClick += dataGridViewSale_RowHeaderMouseDoubleClick;

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridViewSale.Rows[e.RowIndex];
                string selectValueID = row.Cells["ProductID"].Value.ToString();
                string selectValueName = row.Cells["ProductName"].Value.ToString();
                string selectValuePrice = row.Cells["Price"].Value.ToString();



                textBoxProductName.Text = selectValueName;
                textBoxPrice.Text = selectValuePrice;
                textBoxProductID.Text = selectValueID;
            }
        }

        private void btnPay_Click_1(object sender, EventArgs e)
        {

            foreach (var item in selectedProducts)
            {
                sum += Convert.ToDouble(item.Price * item.Quantity);
            }
            //labelGrandTotal.Text = sum.ToString();


            //MessageBox.Show("Total Price: " + sum.ToString());



            /////////////////////////////////////////////////////////////
            ///

            if (textBoxPrice.Text == "" || textBoxProductID.Text == "" || textBoxProductName.Text == "" || textBoxQuantity.Text == "" )
            {
                MessageBox.Show("The text boxes is empty");
            }
            else
            {





                int pro_id = int.Parse(textBoxProductID.Text);
                //int emp_id = int.Parse(textBoxEmployee.Text);
                string pro_name = textBoxProductName.Text;
                float price = int.Parse(textBoxPrice.Text);
                int Q = int.Parse(textBoxQuantity.Text);
                float total = price * Q;
                //float total_lab = Total;





                DataRowView selectedRow = (DataRowView)dataGridViewSale.CurrentRow.DataBoundItem;



                // تحقق مما إذا كان المنتج موجودًا بالفعل في القائمة
                Product existingProduct = selectedProducts.SingleOrDefault(p => p.Productname == pro_name);

                if (existingProduct != null)
                {
                    //quantity++;
                    // إذا كان المنتج موجودًا بالفعل، قم بزيادة الكمية
                    existingProduct.Quantity += Q;
                    //quantity++;


                }
                else
                {
                    //quantity = 1;
                    // إذا لم يكن المنتج موجودًا، قم بإضافته إلى القائمة
                    selectedProducts.Add(new Product
                    {
                        ProductID = pro_id,
                        Productname = pro_name,
                        Quantity = Q,

                        Price = (decimal)price,
                        Total = (decimal)total

                    });

                }
                // حدث dataGridView2
                dataGridView2.DataSource = null;
                dataGridView2.DataSource = selectedProducts;






                ////////////////////////////////////////////////////////////


                //// تهيئة متغير لحفظ الإجمالي
                //double total = 0;

                //// تكرار على جميع الصفوف في DataGridView
                //foreach (DataGridViewRow row in dataGridView2.Rows)
                //{
                //    // تحقق من أن الصف ليس فارغًا
                //    if (row.Cells["Price"].Value != null)
                //    {
                //        // احصل على السعر من الصف وأضفه إلى الإجمالي
                //        total += Convert.ToDouble(row.Cells["Price"].Value);
                //    }
                //}

                //// الآن، 'total' يحتوي على مجموع جميع الأسعار في DataGridView2
                //// يمكنك عرض هذا الإجمالي في MessageBox أو Label أو أي مكان آخر ترغب فيه
                //MessageBox.Show("Total Price: " + total.ToString());



                //if (textBoxQuantity.Text != "")
                //{

                //    float Price = int.Parse(textBoxPrice.Text);
                //    int Quantity = int.Parse(textBoxQuantity.Text);
                //    float Total = Price * Quantity;
                //    //float total_lab = Total;

                //    textBoxTotal.Text = Total.ToString();
                //    float totalEnd = float.Parse(labelGrandTotal.Text) + float.Parse(textBoxTotal.Text);
                //    labelGrandTotal.Text = totalEnd.ToString();

                //    MessageBox.Show("The Total Price  : " + totalEnd, "Succssfully", MessageBoxButtons.OK, MessageBoxIcon.Information);



                //    textBoxTotal.Text = "";

                //}
            }
        }

        private void btnPrint_Click_1(object sender, EventArgs e)
        {


            if (textBoxPrice.Text == "" || textBoxProductID.Text == "" || textBoxProductName.Text == "" || textBoxQuantity.Text == "" )
            {
                MessageBox.Show("The text boxes is empty");
            }
            else
            {
                labelDate.Text = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");


                int pro_id = int.Parse(textBoxProductID.Text);
                //int emp_id = int.Parse(textBoxEmployee.Text);

                float Price = int.Parse(textBoxPrice.Text);
                int Quantity = int.Parse(textBoxQuantity.Text);
                //float Total = Price * Quantity;
                ////float total_lab = Total;


                //textBoxTotal.Text = Total.ToString();
                //float totalEnd = float.Parse(labelGrandTotal.Text) + float.Parse(textBoxTotal.Text);
                //labelGrandTotal.Text = totalEnd.ToString();

                // MessageBox.Show("The Total is : " + labelGrandTotal);

                double sum = 0;
                foreach (var item in selectedProducts)
                {
                    sum += Convert.ToDouble(item.Price * item.Quantity);

                }

                MessageBox.Show("Total Price : " + sum.ToString());


                string con = "Data Source = Ahmed;" +
                    "Initial Catalog = supermarket;" +
                   "Integrated Security = True";
                SqlConnection connection = new SqlConnection(con);

                try
                {




                    connection.Open();
                    //string command_bill = $"INSERT INTO Bills (BillDate, TotalSaleAmount) OUTPUT INSERTED.BillID VALUES (@val1, @val2)";
                    string command = $"INSERT INTO Sales(SaleDate, Qsold, TotalSaleAmount, ProductID_fk, EmployeeID_fk) VALUES(@val1, @val2, @val3, @val4, @val5)";
                    //string sql = $"SELECT MAX (BillID) FROM Bills";
                    string empID = $"  select EmployeeID From Employees Where Username = @empID";


                    // Execute the command and get the ID of the new bill

                    // SqlCommand query_bill = new SqlCommand(command_bill, connection);
                    //SqlCommand command_id = new SqlCommand(sql, connection);
                    SqlCommand query = new SqlCommand(command, connection);
                    SqlCommand query_empID = new SqlCommand(empID, connection);
                    query_empID.Parameters.AddWithValue("@empID", Username);



                    //query_bill.Parameters.AddWithValue("@val1", labelDate.Text);
                    //query_bill.Parameters.AddWithValue("@val2", labelGrandTotal.Text);
                    ////query_bill.Parameters.AddWithValue("@val3", newBillID);
                    //object result = command_id.ExecuteScalar();
                    object result_emp = query_empID.ExecuteScalar();

                    //connection.Close();
                    //if (result != null)
                    //{
                    //    string newBillID = result.ToString();

                    // int newBill = (int)result;
                    int EmployeeID = (int)result_emp;






                    //}

                    query.Parameters.AddWithValue("@val1", labelDate.Text);
                    query.Parameters.AddWithValue("@val2", Quantity);
                    query.Parameters.AddWithValue("@val3", sum);

                    query.Parameters.AddWithValue("@val4", pro_id);
                    query.Parameters.AddWithValue("@val5", EmployeeID);



                    int RowsAffected = query.ExecuteNonQuery();
                    // int RowsAffected_bill = query_bill.ExecuteNonQuery();
                    //string command_bill_new = $" UPDATE Bills SET TotalSaleAmount = (SELECT SUM(Qsold * Price) FROM Sales " +
                    //    "JOIN Products ON Sales.ProductID_fk = Products.ProductID WHERE BillID_fk = @BillID) WHERE BillID = @BillID";
                    //SqlCommand query_bill_new = new SqlCommand(command_bill_new, connection);

                    //query_bill_new.Parameters.AddWithValue("@BillID", newBill);
                    //int RowsAffected_bill_new = query_bill_new.ExecuteNonQuery();



                    if (RowsAffected > 0)
                    {
                        connection.Close();
                    }
                    else
                    {
                        MessageBox.Show("There is Problem ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("The connection faild  : " + ex.Message);

                }




                dataGridView2.DataSource = null;
                textBoxProductID.Text = "";
                textBoxProductName.Text = "";
                textBoxQuantity.Text = 1.ToString();
                textBoxPrice.Text = "";
                textBoxTotal.Text = "";
                sum = 0;


            }

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

       


        // List<Product> selectedProducts = new List<Product>();

        int quantity = 1;
        //int quantity = 0;
        private void dataGridViewSale_CellClick(object sender, DataGridViewCellEventArgs e)
        {


            //////////////////////////////////

            // احصل على DataRowView المحدد من dataGridView1
            //DataRowView selectedRow = (DataRowView)dataGridViewSale.CurrentRow.DataBoundItem;

            //// احصل على اسم المنتج والكمية من selectedRow
            //string productName = selectedRow["ProductName"].ToString();
            //decimal Price = decimal.Parse(selectedRow["Price"].ToString());

            ////dataGridView2.Rows[quantity].Cells["Quantity"].Value = 1;

            
            ////quantity = int.Parse(selectedRow["Quantity"]) = 1;

            //// تحقق مما إذا كان المنتج موجودًا بالفعل في القائمة
            //Product existingProduct = selectedProducts.SingleOrDefault(p => p.Productname == productName);

            //if (existingProduct != null)
            //{
            //    //quantity++;
            //    // إذا كان المنتج موجودًا بالفعل، قم بزيادة الكمية
            //    existingProduct.Quantity = ++quantity ;
            //    //quantity++;
                

            //}
            //else
            //{
            //    quantity = 1;
            //    // إذا لم يكن المنتج موجودًا، قم بإضافته إلى القائمة
            //    selectedProducts.Add(new Product
            //    {
            //        ProductID = int.Parse(selectedRow["ProductID"].ToString()),
            //        Productname = productName,
            //        Quantity = quantity,

            //        Price = decimal.Parse(selectedRow["Price"].ToString()),
            //        Total = Price * quantity
            //        // قم بتكرار هذه العملية لجميع الخصائص في Product

            //    });
            //}

            //// حدث dataGridView2
            //dataGridView2.DataSource = null;
            //dataGridView2.DataSource = selectedProducts;


        }

        private void dataGridView2_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            //تعيين القيمة الافتراضية للكمية إلى 1 لكل صف جديد
            //for (int i = e.RowIndex; i < e.RowIndex + e.RowCount; i++)
            //{
            //    dataGridView2.Rows[i].Cells["Quantity"].Value = textBoxQuantity.Text;

            //}
            //////////////////////////////////////   


        }


        private void dataGridView2_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Alt)
            {
                // احصل على الصف المحدد
                int rowIndex = dataGridView2.CurrentCell.RowIndex;

                // حذف الصف المحدد
                if (rowIndex != -1)
                {
                    dataGridView2.Rows.RemoveAt(rowIndex);
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Dashboard_employee d = new Dashboard_employee();
            d.Show();
            this.Hide();
        }
    }
}
