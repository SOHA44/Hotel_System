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
    public partial class register : Form
    {

        string constr = login.constr;
        bool open = false;
        public register()
        {
            InitializeComponent();
        }

        private void register_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            OracleConnection conn = new OracleConnection(constr);
            conn.Open();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection= conn;

            cmd.CommandText = "select user_id from Users where username = :username";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add("username", textBox1.Text);

            OracleDataReader rusername = cmd.ExecuteReader();


            if (rusername.Read())
            {
                MessageBox.Show("username already exists, use another username");
                conn.Dispose();
                return;
            }



            OracleCommand cmd1 = new OracleCommand();
            cmd1.Connection = conn;

            cmd1.CommandText = "insert into users values (user_seq.NEXTVAL,:username,:password,'Guest')";
            cmd1.CommandType= CommandType.Text;
            cmd1.Parameters.Add("username", textBox1.Text.ToString());
            cmd1.Parameters.Add("password", textBox2.Text.ToString());

            int r=cmd1.ExecuteNonQuery();

            if (r > 0)
            {
                 MessageBox.Show("user create successful");
                 Application.OpenForms[0].Show();
                 conn.Dispose();
                 open = true;
                 this.Close();
                
            }
            
        }

        private void register_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!open)
            {
                Application.Exit();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            login l = new login();
            l.Show();
            this.Close();
        }
    }
}
