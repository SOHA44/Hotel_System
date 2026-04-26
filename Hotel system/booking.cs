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
    public partial class booking : Form
    {
        string constr = login.constr;
        bool open = false;
        OracleDataAdapter adapter;
        OracleDataAdapter adapter0;
        OracleDataAdapter adapter1;
        OracleDataAdapter adapter2;
        OracleDataAdapter adapter3;
        DataSet ds;
        DataSet ds0;
        DataSet ds1;
        DataSet ds2;
        DataSet ds3;
        OracleCommandBuilder builder;
        OracleCommandBuilder builder0;
        OracleCommandBuilder builder1;
        OracleCommandBuilder builder2;
        OracleCommandBuilder builder3;

        public booking()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            string query= "SELECT * FROM Rooms";
            adapter0 = new OracleDataAdapter(query, constr);

            ds0 = new DataSet();
            adapter0.Fill(ds0, "Rooms");

            string query1 = "SELECT * FROM Guests";
            adapter1 = new OracleDataAdapter(query1, constr);

            ds1 = new DataSet();
            adapter1.Fill(ds1, "Guests");


            string query2 = "SELECT * FROM Reservations";
            adapter2 = new OracleDataAdapter(query2, constr);

            ds2 = new DataSet();
            adapter2.Fill(ds2, "Reservations");

            string query3 = "SELECT * FROM Payments";
            adapter3 = new OracleDataAdapter(query3, constr);

            ds3 = new DataSet();
            adapter3.Fill(ds3, "Payments");


        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            string comstr = "select * from Rooms where LOWER(room_type) =  LOWER(:type) and status = 'Available'";
            adapter = new OracleDataAdapter(comstr, constr);
            adapter.SelectCommand.Parameters.Add("type", textBox1.Text.ToString());
            ds = new DataSet();
            adapter.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox6.Text = "";
        }
 
        //update rooms
        private void button2_Click(object sender, EventArgs e)
        {
            builder = new OracleCommandBuilder(adapter);
            adapter.Update(ds.Tables[0]);
             MessageBox.Show("Update done successfully");
        }

        int selectedRoomID;
        int selectedprice;
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

                if (e.RowIndex >= 0)
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                    selectedRoomID = Convert.ToInt32(row.Cells["room_id"].Value);
                   selectedprice = Convert.ToInt32(row.Cells["price"].Value);
            }

        }
        // booking rooms
        private int GetNextReservationID()
        {
            OracleConnection con = new OracleConnection(constr);
            con.Open();
            string com = "SELECT reservation_seq.NEXTVAL FROM dual";
            OracleCommand cmd = new OracleCommand(com, con);
            int id = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();
            return id;
        }
        private int GetNextguestID()
        {
            OracleConnection con = new OracleConnection(constr);
            con.Open();
            string com = "SELECT guest_seq.NEXTVAL FROM dual";
            OracleCommand cmd = new OracleCommand(com, con);
            int id = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();
            return id;
        }
        private int GetNextpaymentID()
        {
            OracleConnection con = new OracleConnection(constr);
            con.Open();
            string com = "SELECT payment_seq.NEXTVAL FROM dual";
            OracleCommand cmd = new OracleCommand(com, con);
            int id = Convert.ToInt32(cmd.ExecuteScalar());

            con.Close();
            return id;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            if (selectedRoomID == 0)
            {
                MessageBox.Show("Select a room first");
                return;
            }

            if (dateTimePicker2.Value <= dateTimePicker1.Value)
            {
                MessageBox.Show("Invalid dates");
                return;
            }

            
            int guestID = GetNextguestID();

            ////////////////////////////////////////////
            // Insert Guest
            DataTable dtGuests = ds1.Tables["Guests"];
            DataRow guestRow = dtGuests.NewRow();

            guestRow["guest_id"] = guestID;
            guestRow["user_id"] = DBNull.Value;
            guestRow["full_name"] = textBox2.Text;
            guestRow["phone"] = textBox3.Text;
            guestRow["email"] = textBox4.Text;

     

            ////////////////////////////////////////////
            // Insert Reservation
            DataTable dtRes = ds2.Tables["Reservations"];
            DataRow resRow = dtRes.NewRow();

            resRow["reservation_id"] = GetNextReservationID();
            resRow["room_id"] = selectedRoomID;
            resRow["guest_id"] = guestID;
            resRow["full_name"] = textBox2.Text;
            resRow["check_in_date"] = dateTimePicker1.Value;
            resRow["check_out_date"] = dateTimePicker2.Value;
            resRow["status"] = "Booked";

          
            ///////rooms///////
            DataTable dtRooms = ds0.Tables["Rooms"];

            DataRow[] row = dtRooms.Select("room_id = " + selectedRoomID.ToString());

            if (row.Length > 0)
            {
                row[0]["status"] = "Occupied";
            }

           
            ////////////payment/////////////
            DataTable dtpay = ds3.Tables["Payments"];
            DataRow payRow = dtpay.NewRow();
            payRow["payment_id"] = GetNextpaymentID();
            payRow["reservation_id"] = GetNextReservationID();
            DateTime checkinDate = dateTimePicker1.Value;
            DateTime checkoutDate = dateTimePicker2.Value;

            TimeSpan duration = checkoutDate - checkinDate;
            int days = duration.Days;
            int totalprice = selectedprice * days; ;
            payRow["amount"] = totalprice;
            payRow["payment_method"] = "Card";
            textBox6.Text = totalprice.ToString();
      
            MessageBox.Show("Reservation added successfully");
           

            // update db 
            dtGuests.Rows.Add(guestRow);
            builder1 = new OracleCommandBuilder(adapter1);
            adapter1.Update(ds1, "Guests");

            dtRes.Rows.Add(resRow);
            builder2 = new OracleCommandBuilder(adapter2);
            adapter2.Update(ds2, "Reservations");

            builder0 = new OracleCommandBuilder(adapter0);
            adapter0.Update(ds0, "Rooms");

            dtpay.Rows.Add(payRow);
            builder3 = new OracleCommandBuilder(adapter3);
            adapter3.Update(ds3, "payments");
        }
          

        private void button3_Click(object sender, EventArgs e)
        {
            Application.OpenForms[0].Show();
            open = true;

            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            open = true; 
            Menu m = new Menu();
            m.Show();
            this.Close();
        }
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if(!open)
                Application.Exit();
        }

      
    }
}
