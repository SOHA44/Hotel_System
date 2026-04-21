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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Hotel_system
{
    public partial class Guest : Form
    {
        string constr = login.constr;
        int user_id=login.user_id;
        bool open = false;
        public Guest()
        {
            InitializeComponent();
        }

        private void Guest_Load(object sender, EventArgs e)
        {

            OracleConnection conn = new OracleConnection(constr);
            conn.Open();
            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;

            cmd.CommandText = "select username from Users where user_id =:id ";
            cmd.CommandType = CommandType.Text;
            cmd.Parameters.Add("id", user_id);

            OracleDataReader data = cmd.ExecuteReader();

            if (data.Read())
            {
                label2.Text = data[0].ToString();
                conn.Dispose();
            }
            
        }

        private void Guest_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(!open)
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Application.OpenForms[0].Show();
            open=true;
            this.Close();
        }
    }
}
