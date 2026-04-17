using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;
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
    public partial class Form1 : Form
    {
        string constr = "Data Source=orcl2;User Id=scott;Password=scott;";
        OracleDataAdapter adapter;
        DataSet ds;
        OracleCommandBuilder builder;
       

        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            string comstr = "select * from Rooms where LOWER(room_type) =  LOWER(:type) and status = 'Available'";
            adapter = new OracleDataAdapter(comstr, constr);
            adapter.SelectCommand.Parameters.Add("type", textBox1.Text.ToString());
            ds = new DataSet();
            adapter.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];

        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
           
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {
            

        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
       
        }

        private void button2_Click(object sender, EventArgs e)
        {
            builder = new OracleCommandBuilder(adapter);
            adapter.Update(ds.Tables[0]);
             MessageBox.Show("Update done successfully");
        }
    }
}
