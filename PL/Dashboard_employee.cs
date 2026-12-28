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
    public partial class Dashboard_employee : Form
    {
        public string Username;
        public string fullName;
        private string v;

        public Dashboard_employee()
        {
            InitializeComponent();
        }

        public Dashboard_employee(string v)
        {
            this.v = v;
            labelUserName.Text = v;

        }

        private void MovePanel(Control btn)
        {
            panelSlide.Top = btn.Top;
            panelSlide.Height = btn.Height;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            labelDateTime.Text = DateTime.Now.ToString("dd-MMM-yyyy hh:mm:ss tt");

        }

        private void Dashboard_employee_Load(object sender, EventArgs e)
        {
            timer1.Start();
            labelUserName.Text = Username;
            panel8.Hide();


            string con = "Data Source = Ahmed;" +
             "Initial Catalog = supermarket;" +
            "Integrated Security = True";
            SqlConnection connection = new SqlConnection(con);

            try
            {

                connection.Open();

               
                string command_pro = $"SELECT COUNT(*)  From Products";
               
                SqlCommand query_pro = new SqlCommand(command_pro, connection);
                
                int num_pro = (int)query_pro.ExecuteScalar();



                label6.Text = "The Number Of Products :  " + num_pro.ToString();





            }
            catch (Exception ex)
            {
                MessageBox.Show("The connection faild  " + ex.Message);

            }

        }

        private void buttonDashBoard_Click(object sender, EventArgs e)
        {
            MovePanel(buttonDashBoard);
            Dashboard_employee d = new Dashboard_employee();
            d.Show();
            this.Hide();
        }

        private void buttonProducts_Click(object sender, EventArgs e)
        {
           
            MovePanel(buttonProducts);

            panel8.Show();
        }

        private void buttonSales_Click(object sender, EventArgs e)
        {
            MovePanel(buttonSales);
            Sales a = new Sales();
            a.Username = labelUserName.Text;
            a.TopLevel = false;
            a.Dock = DockStyle.Fill;
            panel6.Controls.Clear();
            panel6.Controls.Add(a);
            a.Show();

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
            panel8.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Product a = new Product();
            a.TopLevel = false;
            a.Dock = DockStyle.Fill;
            panel6.Controls.Clear();
            panel6.Controls.Add(a);
            a.Show();
            panel8.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            del_pro d = new del_pro();
            d.TopLevel = false;
            d.Dock = DockStyle.Fill;
            panel6.Controls.Clear();
            panel6.Controls.Add(d);
            d.Show();
            panel8.Hide();
        }

        private void labelUserName_Click(object sender, EventArgs e)
        {

        }

        private void panel6_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
