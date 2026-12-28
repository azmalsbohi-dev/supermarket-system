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
    public partial class Dashboard : Form
    {
        public string Username;
        public string fullName;
        public Dashboard()
        {
            InitializeComponent();
        }

        public Dashboard(string fullName)
        {
           
            labelUserName.Text = fullName;
        }

        private void MovePanel(Control btn)
        {
            panelSlide.Top = btn.Top;
            panelSlide.Height = btn.Height;
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            labelDateTime.Text = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            timer1.Start();
            labelUserName.Text = Username;
            panel7.Hide();

          
            string con = "Data Source = Ahmed;" +
             "Initial Catalog = supermarket;" +
            "Integrated Security = True";
            SqlConnection connection = new SqlConnection(con);

            try
            {
                
                connection.Open();

                string command = $"SELECT COUNT(*) From Employees";
                string command_pro = $"SELECT COUNT(*)  From Products";
                string command_salary = $"SELECT SUM(Salary) From Employees";
                SqlCommand query = new SqlCommand(command, connection);
                SqlCommand query_pro = new SqlCommand(command_pro, connection);
                SqlCommand query_salary = new SqlCommand(command_salary, connection);
                int num_emp = (int)query.ExecuteScalar();
                int num_pro = (int)query_pro.ExecuteScalar();
                decimal total_salary = (decimal)query_salary.ExecuteScalar();

               

                label5.Text = "The Number Of Employees :  " + num_emp.ToString();
                label6.Text = "The Number Of Products :  " + num_pro.ToString();
                label7.Text = "The Sum Of Salary  :  " + total_salary.ToString();





            }
            catch (Exception ex)
            {
                MessageBox.Show("The connection faild  "+ ex.Message);

            }

        }

        private void buttonDashBoard_Click(object sender, EventArgs e)
        {
            MovePanel(buttonDashBoard);
            Dashboard d = new Dashboard();
            d.Show();
            this.Hide();
            //panel6.Controls.Clear();



        }

        private void buttonEmployee_Click(object sender, EventArgs e)
        {

            MovePanel(buttonEmployees);
            panel6.Controls.Clear();
            panel7.Show();
            //panel7.Show();
            //ch_op_emp c = new ch_op_emp();
            //c.TopLevel = false;
            //c.Dock = DockStyle.Fill;
            //panel6.Controls.Clear();
            //panel6.Controls.Add(c);
            //c.Show();


        }

      

       
       

        private void panel7_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            add_emp a = new add_emp();
            a.TopLevel = false;
            a.Dock = DockStyle.Fill;
            panel6.Controls.Clear();
            panel6.Controls.Add(a);
            a.Show();
            panel7.Hide();
        }

        private void buttonEmployees_MouseHover(object sender, EventArgs e)
        {
            panel7.Show();


        }

        private void buttonEmployees_MouseLeave(object sender, EventArgs e)
        {
            //panel7.Hide();

        }

        private void panel7_MouseLeave(object sender, EventArgs e)
        {
           // panel7.Hide();

        }

        private void panel7_MouseClick(object sender, MouseEventArgs e)
        {
            panel7.Hide();

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            del_emp d = new del_emp();
            d.TopLevel = false;
            d.Dock = DockStyle.Fill;
            panel6.Controls.Clear();
            panel6.Controls.Add(d);
            d.Show();
            panel7.Hide();
           
        }

        private void buttonProducts_MouseHover(object sender, EventArgs e)
        {
            panel7.Hide();
          



        }
       

        private void buttonEmployees_MouseEnter(object sender, EventArgs e)
        {
            panel7.Hide();

        }

       

        private void buttonEmployees_MouseClick(object sender, MouseEventArgs e)
        {
          

        }

        private void buttonDashBoard_MouseEnter(object sender, EventArgs e)
        {
            panel7.Hide();
          
        }

        private void buttonSales_MouseEnter(object sender, EventArgs e)
        {
            panel7.Hide();
           
        }

        private void buttonBills_MouseEnter(object sender, EventArgs e)
        {
            panel7.Hide();
           
        }

        private void panel6_MouseEnter(object sender, EventArgs e)
        {
            panel7.Hide();
            
        }

        private void panel2_MouseEnter(object sender, EventArgs e)
        {
            panel7.Hide();
           
        }

        private void panel3_MouseEnter(object sender, EventArgs e)
        {
            panel7.Hide();
           
        }

        private void buttonEmployees_Click(object sender, EventArgs e)
        {
            MovePanel(buttonEmployees);
            //ch_op_emp a = new ch_op_emp();
            //a.TopLevel = false;
            //a.Dock = DockStyle.Fill;
            //panel6.Controls.Clear();
            //panel6.Controls.Add(a);
            //a.Show();
        

            //if (panel6 == clear)
            // {

            // }

            // panel6.Controls.Clear();
            //panel7.Show();
            //panel7.Show();
            //ch_op_emp c = new ch_op_emp();
            //c.TopLevel = false;
            //c.Dock = DockStyle.Fill;
            //panel6.Controls.Clear();
            //panel6.Controls.Add(c);
            //c.Show();

        }

       

       

      

        private void button7_Click(object sender, EventArgs e)
        {
           //Application.Exit();
            whoRU l = new whoRU();
            l.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            add_pro a = new add_pro();
            a.TopLevel = false;
            a.Dock = DockStyle.Fill;
            panel6.Controls.Clear();
            panel6.Controls.Add(a);
            a.Show();
            panel7.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            del_pro d = new del_pro();
            d.TopLevel = false;
            d.Dock = DockStyle.Fill;
            panel6.Controls.Clear();
            panel6.Controls.Add(d);
            d.Show();
            panel7.Hide();
        }

      

        private void button2_Click(object sender, EventArgs e)
        {
            Employees a = new Employees();
            a.TopLevel = false;
            a.Dock = DockStyle.Fill;
            panel6.Controls.Clear();
            panel6.Controls.Add(a);
            a.Show();
            panel7.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Product a = new Product();
            a.TopLevel = false;
            a.Dock = DockStyle.Fill;
            panel6.Controls.Clear();
            panel6.Controls.Add(a);
            a.Show();
           
        }

        private void labelDateTime_Click(object sender, EventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
