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
using Oracle.DataAccess.Types;
namespace Hotel_system
{
    public partial class login : Form
    {
        public static string constr = "Data Source=orcl2;User Id=scott;Password=scott;";
        public static int user_id=0;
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

            cmd.CommandText = "login";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("p_username", textBox1.Text.ToString());
            cmd.Parameters.Add("p_password", textBox2.Text.ToString());
            cmd.Parameters.Add("p_user_id", OracleDbType.Int32, ParameterDirection.Output);
            cmd.ExecuteNonQuery();
            user_id = Convert.ToInt32(cmd.Parameters["p_user_id"].Value.ToString());

            if (user_id != -1)
            {
                textBox1.Text = "";
                textBox2.Text = "";
                OracleCommand cmd1 = new OracleCommand();
                cmd1.Connection = conn;
                cmd1.CommandText = "select role from users where user_id = :id";
                cmd1.CommandType = CommandType.Text;
                cmd1.Parameters.Add("id", user_id);
                OracleDataReader data = cmd1.ExecuteReader();

                string role = "";
                if (data.Read())
                    role = data[0].ToString();
                

                if (role == "Receptionist" || role == "Admin")
                {
                    Menu m = new Menu();
                    m.Show();
                    conn.Dispose();
                    this.Hide();


                }
                else if (role == "Guest")
                {

                    Guest g = new Guest();
                    g.Show();
                    conn.Dispose();
                    this.Hide();
                }
            }
            else
            {
                MessageBox.Show("username or password is incorrect");
                textBox1.Text = "";
                textBox2.Text = "";
                conn.Dispose();
                return;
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
