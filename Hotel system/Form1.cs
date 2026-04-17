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
        OracleDataAdapter adapter1;
        DataSet ds;
      
        OracleCommandBuilder builder;
        OracleCommandBuilder builder1;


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
        DateTime chin;
        DateTime chout;
        DataRow newRow;
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {
            chin = dateTimePicker1.Value;
        }

        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

            chout = dateTimePicker2.Value;
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //string sql = "SELECT * FROM Reservations";
            //adapter1 = new OracleDataAdapter(sql, constr);
            //builder1 = new OracleCommandBuilder(adapter1);
            //ds1 = new DataSet();
            //adapter1.Fill(ds1, "Reservations");

            //DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
            //int roomId = Convert.ToInt32(row.Cells["room_id"].Value);

            //// Create new row in Reservations table
            //DataRow newRow = ds1.Tables["Reservations"].NewRow();
            //newRow["reservation_id"] = textBox5.Text.ToString(); // must be unique
            //newRow["room_id"] = roomId;
            //newRow["guest_name"] = textBox2.Text.ToString();
            //newRow["check_in_date"] = chin;
            //newRow["check_out_date"] = chout;
            //newRow["status"] = "Booked";

            //ds1.Tables["Reservations"].Rows.Add(newRow);

            //// Push changes back to DB
            //adapter1.Update(ds1.Tables["Reservations"]);

            //MessageBox.Show("Room booked successfully");


        }
        //update rooms
        private void button2_Click(object sender, EventArgs e)
        {
            builder = new OracleCommandBuilder(adapter);
            adapter.Update(ds.Tables[0]);
             MessageBox.Show("Update done successfully");
        }
        // booking rooms
        private void button1_Click(object sender, EventArgs e)
        {
        
        }
        // save info 
        private void button3_Click(object sender, EventArgs e)
        {
           string sql = "SELECT * FROM Guests";
            adapter1 = new OracleDataAdapter(sql, constr);
            builder1 = new OracleCommandBuilder(adapter1);
            ds = new DataSet();
            adapter1.Fill(ds);
            adapter1.Update(ds.Tables[0]);
             MessageBox.Show("Guest info saved successfully");

        }
    }
}
