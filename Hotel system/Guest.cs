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
        int user_id = login.user_id;
        bool open = false;
        OracleDataAdapter adapter;   // Search
        OracleDataAdapter adapter0;  // Rooms
        OracleDataAdapter adapter1;  // Guests
        OracleDataAdapter adapter2;  // Reservations
        OracleDataAdapter adapter3;  // Payments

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

        int selectedRoomID;
        int selectedprice;
        int lastReservationID = 0;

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
            string query0 = "SELECT * FROM Rooms";
            adapter0 = new OracleDataAdapter(query0, constr);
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




        private void button1_Click(object sender, EventArgs e)
        {
            Application.OpenForms[0].Show();
            open = true;
            this.Close();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            string comstr = "SELECT * FROM Rooms WHERE LOWER(room_type) = LOWER(:type) AND status = 'Available'";
            adapter = new OracleDataAdapter(comstr, constr);
            adapter.SelectCommand.Parameters.Add("type", textBox6.Text);
            ds = new DataSet();
            adapter.Fill(ds);
            dataGridView1.DataSource = ds.Tables[0];

            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            textBox5.Text = "";
        }


        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                selectedRoomID = Convert.ToInt32(row.Cells["room_id"].Value);
                selectedprice = Convert.ToInt32(row.Cells["price"].Value);
            }
        }
        private int GetNextReservationID()
        {
            OracleConnection con = new OracleConnection(constr);
            con.Open();
            OracleCommand cmd = new OracleCommand(
                "SELECT reservation_seq.NEXTVAL FROM dual", con);
            int id = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
            return id;
        }
        private int GetNextguestID()
        {
            OracleConnection con = new OracleConnection(constr);
            con.Open();
            OracleCommand cmd = new OracleCommand(
                "SELECT guest_seq.NEXTVAL FROM dual", con);
            int id = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
            return id;
        }
        private int GetNextpaymentID()
        {
            OracleConnection con = new OracleConnection(constr);
            con.Open();
            OracleCommand cmd = new OracleCommand(
                "SELECT payment_seq.NEXTVAL FROM dual", con);
            int id = Convert.ToInt32(cmd.ExecuteScalar());
            con.Close();
            return id;
        }
        private void Guest_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!open)
                Application.Exit();
        }

        private void button3_Click(object sender, EventArgs e)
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
            int reservationID = GetNextReservationID();
            int paymentID = GetNextpaymentID();

            // Insert Guest
            DataTable dtGuests = ds1.Tables["Guests"];
            DataRow guestRow = dtGuests.NewRow();
            guestRow["guest_id"] = guestID;
            guestRow["user_id"] = user_id;
            guestRow["full_name"] = textBox2.Text;
            guestRow["phone"] = textBox3.Text;
            guestRow["email"] = textBox4.Text;
            // Insert Reservation
            DataTable dtRes = ds2.Tables["Reservations"];
            DataRow resRow = dtRes.NewRow();
            resRow["reservation_id"] = reservationID;
            resRow["room_id"] = selectedRoomID;
            resRow["guest_id"] = guestID;
            resRow["full_name"] = textBox2.Text;
            resRow["check_in_date"] = dateTimePicker1.Value;
            resRow["check_out_date"] = dateTimePicker2.Value;
            resRow["status"] = "Booked";

            // Update Room ( Occupied)
            DataTable dtRooms = ds0.Tables["Rooms"];
            DataRow[] roomRows = dtRooms.Select("room_id = " + selectedRoomID.ToString());
            if (roomRows.Length > 0)
                roomRows[0]["status"] = "Occupied";
            // Insert Payment
            DataTable dtpay = ds3.Tables["Payments"];
            DataRow payRow = dtpay.NewRow();
            payRow["payment_id"] = paymentID;
            payRow["reservation_id"] = reservationID;
            int days = (dateTimePicker2.Value - dateTimePicker1.Value).Days;
            int totalprice = selectedprice * days;
            payRow["amount"] = totalprice;
            payRow["payment_method"] = "Card";
            textBox4.Text = totalprice.ToString();
            lastReservationID = reservationID;
            MessageBox.Show("Reservation added successfully");

            // 1. Guests
            dtGuests.Rows.Add(guestRow);
            builder1 = new OracleCommandBuilder(adapter1);
            adapter1.Update(ds1, "Guests");
            // 2. Reservations
            dtRes.Rows.Add(resRow);
            builder2 = new OracleCommandBuilder(adapter2);
            adapter2.Update(ds2, "Reservations");

            // 3. Rooms
            builder0 = new OracleCommandBuilder(adapter0);
            adapter0.Update(ds0, "Rooms");

            // 4. Payments
            dtpay.Rows.Add(payRow);
            builder3 = new OracleCommandBuilder(adapter3);
            adapter3.Update(ds3, "Payments");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int reservationID = lastReservationID;
            if (reservationID == 0)
            {
                MessageBox.Show("No booking found to cancel");
                return;

            }
            OracleConnection con = new OracleConnection(constr);
            try
            {
                con.Open();
                OracleCommand getRoomCmd = new OracleCommand(
                   "SELECT room_id FROM Reservations WHERE reservation_id = :rid AND status = 'Booked'", con);
                getRoomCmd.Parameters.Add("rid", reservationID);
                object result = getRoomCmd.ExecuteScalar();

                if (result == null)
                {
                    MessageBox.Show("Reservation not found or already cancelled");
                    return;
                }

                int roomID = Convert.ToInt32(result);
                OracleCommand cancelCmd = new OracleCommand(
                   "UPDATE Reservations SET status = 'Cancelled' WHERE reservation_id = :rid", con);
                cancelCmd.Parameters.Add("rid", reservationID);
                cancelCmd.ExecuteNonQuery();

                OracleCommand freeRoomCmd = new OracleCommand(
                    "UPDATE Rooms SET status = 'Available' WHERE room_id = :roomid", con);
                freeRoomCmd.Parameters.Add("roomid", roomID);
                freeRoomCmd.ExecuteNonQuery();

                MessageBox.Show("Booking cancelled successfully!");

                ds0.Clear(); adapter0.Fill(ds0, "Rooms");
                ds2.Clear(); adapter2.Fill(ds2, "Reservations");

                if (!string.IsNullOrWhiteSpace(textBox1.Text))
                    textBox6_TextChanged(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

        }


    }
}