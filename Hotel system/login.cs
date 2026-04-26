using Oracle.DataAccess.Client;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_system
{
    public partial class login : Form
    {
        public static string constr = "Data Source=orcl2;User Id=scott;Password=scott;";
        public static int user_id;
        public login()
        {
            InitializeComponent();
        }

        private void login_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OracleConnection conn = new OracleConnection(constr);
            conn.Open();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;

            cmd.CommandText = "select role,user_id from Users where username = :username and password =:password";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add("username", textBox1.Text);
            cmd.Parameters.Add("password", textBox2.Text);

            OracleDataReader data = cmd.ExecuteReader();

            string role=null;
            

            if (data.Read())
            {
                role = data[0].ToString();
                user_id = Convert.ToInt32(data[1]);
                conn.Dispose();
                textBox1.Text = "";
                textBox2.Text = "";
            }
            else
            {
                MessageBox.Show("username or password is incorrect");
                conn.Dispose();
                textBox1.Text = "";
                textBox2.Text = "";
                return;
            }

            if (role == "Receptionist" || role == "Admin") {
           
                Menu m = new Menu();
                m.Show();
                this.Hide();

            
            }else if(role == "Guest")
            {

                Guest g=new Guest();
                g.Show();
                this.Hide();
            }






        }

       

        private void button2_Click(object sender, EventArgs e)
        {
            
            register reg = new register();
            reg.Show();
            this.Hide();
        }

      
    }
}
