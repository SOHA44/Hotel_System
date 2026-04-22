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
            }
            data.Close();
            conn.Close();
        }
        private void button1_Click(object sender, EventArgs e)
        {
            Application.OpenForms[0].Show();
            open = true;
            this.Close();
        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            OracleConnection conn = new OracleConnection(constr);
            conn.Open();

            string sql = "SELECT * FROM Rooms WHERE LOWER(room_type)=LOWER(:type) AND status='Available'";

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = sql;
            cmd.CommandType = CommandType.Text;

            cmd.Parameters.Add("type", textBox6.Text);

            OracleDataReader dr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(dr);

            dataGridView1.DataSource = dt;

            dr.Close();
            conn.Close();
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

            OracleConnection conn = new OracleConnection(constr);

            try
            {
                conn.Open();

                int guestID = GetNextguestID();
                int reservationID = GetNextReservationID();
                int paymentID = GetNextpaymentID();
                // Insert Guest
                OracleCommand guestCmd = new OracleCommand();
                guestCmd.Connection = conn;
                guestCmd.CommandText = @"
                 INSERT INTO Guests
                 (guest_id, user_id, full_name, phone, email)
                VALUES
                (:p_guestid, :p_userid, :p_fullname, :p_phone, :p_email)";

                guestCmd.Parameters.Add("p_guestid", guestID);
                guestCmd.Parameters.Add("p_userid", user_id);
                guestCmd.Parameters.Add("p_fullname", textBox2.Text);
                guestCmd.Parameters.Add("p_phone", textBox3.Text);
                guestCmd.Parameters.Add("p_email", textBox4.Text);

                guestCmd.ExecuteNonQuery();

                // Insert Reservation
                OracleCommand resCmd = new OracleCommand();
                resCmd.Connection = conn;
                resCmd.CommandText = @"
                 INSERT INTO Reservations
                  (reservation_id, room_id, guest_id, full_name,
                    check_in_date, check_out_date, status)
                     VALUES
                   (:p_resid, :p_roomid, :p_guestid, :p_fullname,
                   :p_checkin, :p_checkout, 'Booked')";

                resCmd.Parameters.Add("p_resid", reservationID);
                resCmd.Parameters.Add("p_roomid", selectedRoomID);
                resCmd.Parameters.Add("p_guestid", guestID);
                resCmd.Parameters.Add("p_fullname", textBox2.Text);
                resCmd.Parameters.Add("p_checkin", dateTimePicker1.Value);
                resCmd.Parameters.Add("p_checkout", dateTimePicker2.Value);

                resCmd.ExecuteNonQuery();

                // Update Room Status
                OracleCommand roomCmd = new OracleCommand();
                roomCmd.Connection = conn;
                roomCmd.CommandText = "UPDATE Rooms SET status='Occupied' WHERE room_id=:id";

                roomCmd.Parameters.Add("id", selectedRoomID);
                roomCmd.ExecuteNonQuery();

                // Insert Payment
                int days = (dateTimePicker2.Value - dateTimePicker1.Value).Days;
                int totalprice = selectedprice * days;

                OracleCommand payCmd = new OracleCommand();
                payCmd.Connection = conn;
                payCmd.CommandText = @"
                 INSERT INTO Payments
                 (payment_id, reservation_id, amount, payment_method)
                  VALUES
                    (:p_paymentid, :p_resid, :p_amount, 'Card')";

                payCmd.Parameters.Add("pid", paymentID);
                payCmd.Parameters.Add("rid", reservationID);
                payCmd.Parameters.Add("amount", totalprice);

                payCmd.ExecuteNonQuery();
                lastReservationID = reservationID;

                MessageBox.Show("Reservation added successfully");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }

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

        private void button5_Click(object sender, EventArgs e)
        {
            OracleConnection conn = new OracleConnection(constr);
            conn.Open();

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "GetRoomPrice";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("r_id", selectedRoomID);

            OracleParameter outParam = new OracleParameter();
            outParam.ParameterName = "room_price";
            outParam.OracleDbType = OracleDbType.Int32;
            outParam.Direction = ParameterDirection.Output;

            cmd.Parameters.Add(outParam);

            cmd.ExecuteNonQuery();

            MessageBox.Show("Room Price = " + outParam.Value.ToString());

            conn.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OracleConnection conn = new OracleConnection(constr);
            conn.Open();

            OracleCommand cmd = new OracleCommand();
            cmd.Connection = conn;
            cmd.CommandText = "GetAvailableRooms";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("room_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleDataReader dr = cmd.ExecuteReader();

            DataTable dt = new DataTable();
            dt.Load(dr);

            dataGridView1.DataSource = dt;

            dr.Close();
            conn.Close();
        }
    }
}
