using Oracle.DataAccess.Client;
using System;
using System.Data;
using System.Windows.Forms;

namespace Hotel_system
{
    public partial class Guest : Form
    {
        string constr = login.constr;
        int user_id = login.user_id;
        bool open = false;

        int selectedRoomID = 0;
        int selectedprice = 0;
        int lastReservationID = 0;

        public Guest()
        {
            InitializeComponent();
        }
        private OracleConnection OpenConnection()
        {
            OracleConnection conn = new OracleConnection(constr);
            conn.Open();
            return conn;
        }
        private int GetNextReservationID()
        {
            OracleConnection conn = OpenConnection();
            OracleCommand cmd = new OracleCommand("SELECT reservation_seq.NEXTVAL FROM dual", conn);
            int id = Convert.ToInt32(cmd.ExecuteScalar());
            conn.Close();
            return id;
        }
        private int GetNextGuestID()
        {
            OracleConnection conn = OpenConnection();
            OracleCommand cmd = new OracleCommand("SELECT guest_seq.NEXTVAL FROM dual", conn);
            int id = Convert.ToInt32(cmd.ExecuteScalar());
            conn.Close();
            return id;
        }
        private int GetNextPaymentID()
        {
            OracleConnection conn = OpenConnection();
            OracleCommand cmd = new OracleCommand("SELECT payment_seq.NEXTVAL FROM dual", conn);
            int id = Convert.ToInt32(cmd.ExecuteScalar());
            conn.Close();
            return id;
        }
        private void Guest_Load(object sender, EventArgs e)
        {
            OracleConnection conn = OpenConnection();
            OracleCommand cmd = new OracleCommand(
                "SELECT username FROM Users WHERE user_id = :id", conn);
            cmd.Parameters.Add("id", user_id);

            OracleDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
                label2.Text = reader[0].ToString();

            reader.Close();
            conn.Close();
        }
        private void textBox6_TextChanged(object sender, EventArgs e)
        {
            OracleConnection conn = OpenConnection();
            OracleDataAdapter adapter = new OracleDataAdapter(
                "SELECT * FROM Rooms WHERE LOWER(room_type) = LOWER(:type) AND status = 'Available'", conn);
            adapter.SelectCommand.Parameters.Add("type", textBox6.Text);

            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;

            conn.Close();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            OracleConnection conn = OpenConnection();
            OracleCommand cmd = new OracleCommand("GetAvailableRooms", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("room_cursor", OracleDbType.RefCursor).Direction = ParameterDirection.Output;

            OracleDataReader reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;

            reader.Close();
            conn.Close();
        }
        private void button5_Click(object sender, EventArgs e)
        {
            if (selectedRoomID == 0)
            {
                MessageBox.Show("Select a room first.");
                return;
            }

            OracleConnection conn = OpenConnection();
            OracleCommand cmd = new OracleCommand("GetRoomPrice", conn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add("r_id", selectedRoomID);

            OracleParameter outParam = new OracleParameter();
            outParam.ParameterName = "room_price";
            outParam.OracleDbType = OracleDbType.Int32;
            outParam.Direction = ParameterDirection.Output;
            cmd.Parameters.Add(outParam);

            cmd.ExecuteNonQuery();
            //MessageBox.Show("Room Price = " + outParam.Value.ToString());
            string price = outParam.Value.ToString();
            textBox4.Text = price;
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
        private void button3_Click(object sender, EventArgs e)
        {
            if (selectedRoomID == 0)
            {
                MessageBox.Show("Select a room first.");
                return;
            }

            if (dateTimePicker2.Value <= dateTimePicker1.Value)
            {
                MessageBox.Show("Invalid dates.");
                return;
            }

            int guestID = GetNextGuestID();
            int reservationID = GetNextReservationID();
            int paymentID = GetNextPaymentID();
            int days = (dateTimePicker2.Value - dateTimePicker1.Value).Days;
            int totalPrice = selectedprice * days;

            OracleConnection conn = OpenConnection();
            try
            {
                OracleCommand guestCmd = new OracleCommand(
                    @"INSERT INTO Guests (guest_id, user_id, full_name, phone, email)
                      VALUES (:guestId, :userId, :fullName, :phone, :email)", conn);

                guestCmd.Parameters.Add("guestId", guestID);
                guestCmd.Parameters.Add("userId", user_id);
                guestCmd.Parameters.Add("fullName", textBox2.Text);
                guestCmd.Parameters.Add("phone", textBox3.Text);
                guestCmd.Parameters.Add("email", textBox4.Text);
                guestCmd.ExecuteNonQuery();

                OracleCommand resCmd = new OracleCommand(
                    @"INSERT INTO Reservations
                        (reservation_id, room_id, guest_id, full_name,
                         check_in_date, check_out_date, status)
                      VALUES
                        (:resId, :roomId, :guestId, :fullName,
                         :checkIn, :checkOut, 'Booked')", conn);

                resCmd.Parameters.Add("resId", reservationID);
                resCmd.Parameters.Add("roomId", selectedRoomID);
                resCmd.Parameters.Add("guestId", guestID);
                resCmd.Parameters.Add("fullName", textBox2.Text);
                resCmd.Parameters.Add("checkIn", dateTimePicker1.Value);
                resCmd.Parameters.Add("checkOut", dateTimePicker2.Value);
                resCmd.ExecuteNonQuery();

                OracleCommand roomCmd = new OracleCommand(
                    "UPDATE Rooms SET status = 'Occupied' WHERE room_id = :roomId", conn);

                roomCmd.Parameters.Add("roomId", selectedRoomID);
                roomCmd.ExecuteNonQuery();

                OracleCommand payCmd = new OracleCommand(
                    @"INSERT INTO Payments (payment_id, reservation_id, amount, payment_date, payment_method)
                      VALUES (:payId, :resId, :amount,SYSDATE ,'Card')", conn);

                payCmd.Parameters.Add("payId", paymentID);
                payCmd.Parameters.Add("resId", reservationID);
                payCmd.Parameters.Add("amount", totalPrice);
                payCmd.ExecuteNonQuery();

                lastReservationID = reservationID;
                MessageBox.Show("Reservation added successfully.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            conn.Close();
        }
        private void button4_Click(object sender, EventArgs e)
        {
            if (lastReservationID == 0)
            {
                MessageBox.Show("No booking found to cancel.");
                return;
            }

            OracleConnection conn1 = OpenConnection();
            OracleDataAdapter adapter = new OracleDataAdapter(
                "SELECT * FROM Reservations WHERE reservation_id = :rid", conn1);
            adapter.SelectCommand.Parameters.Add("rid", lastReservationID);

            DataTable dt = new DataTable();
            adapter.Fill(dt);
            conn1.Close();

            if (dt.Rows.Count == 0 || dt.Rows[0]["status"].ToString() != "Booked")
            {
                MessageBox.Show("Reservation not found or already cancelled.");
                return;
            }
            int roomId = Convert.ToInt32(dt.Rows[0]["room_id"]);
            dt.Rows[0]["status"] = "Cancelled";

            OracleConnection conn2 = OpenConnection();
            OracleDataAdapter adapter2 = new OracleDataAdapter(
                "SELECT * FROM Reservations WHERE reservation_id = :rid", conn2);
            adapter2.SelectCommand.Parameters.Add("rid", lastReservationID);

            OracleCommandBuilder builder = new OracleCommandBuilder(adapter2);
            adapter2.Update(dt);

            OracleCommand freeCmd = new OracleCommand(
                "UPDATE Rooms SET status = 'Available' WHERE room_id = :roomId", conn2);
            freeCmd.Parameters.Add("roomId", roomId);
            freeCmd.ExecuteNonQuery();

            conn2.Close();

            MessageBox.Show("Booking cancelled successfully!");

            if (!string.IsNullOrWhiteSpace(textBox6.Text))
                textBox6_TextChanged(sender, e);
        }
        private void button1_Click(object sender, EventArgs e)
        {
            open = true;
            Application.OpenForms[0].Show();
            this.Close();
        }
        private void Guest_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!open)
                Application.Exit();
        }
    }
}
