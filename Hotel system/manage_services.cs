using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Oracle.DataAccess.Client;
using Oracle.DataAccess.Types;

namespace Hotel_system
{
    public partial class manage_services : Form
    {
        string constr = "Data Source=orcl2;User Id=scott;Password=scott;";
        OracleConnection conn;
        public manage_services()
        {
            InitializeComponent();
        }

        private void manage_services_Load(object sender, EventArgs e)
        {
            conn = new OracleConnection(constr);
            conn.Open();
            OracleCommand cmd = new OracleCommand("SELECT service_id, service_name FROM services", conn);
            OracleDataReader dr = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(dr);
            comboBox1.DisplayMember = "service_name";
            comboBox1.ValueMember = "service_id";
            comboBox1.DataSource = dt;


        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int serviceId = Convert.ToInt32(comboBox1.SelectedValue);

            OracleCommand cmd = new OracleCommand(
                "SELECT * FROM services WHERE service_id = :id", conn);
            cmd.Parameters.Add(":id", serviceId);
            OracleDataAdapter da = new OracleDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int reservation_id;
            OracleCommand cmd2 = new OracleCommand(@"
        SELECT res.reservation_id 
        FROM Reservations res
        JOIN Rooms rm ON res.room_id = rm.room_id
        WHERE rm.room_number = :r_num", conn);
            cmd2.Parameters.Add(":r_num", textBox1.Text);

            object result = cmd2.ExecuteScalar();
            if (result == null)
            {
                MessageBox.Show("No reservation found for this room.");
                return;
            }
            reservation_id = Convert.ToInt32(result);


            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (row.Cells["service_id"].Value != null)
                {
                    // Get service price from services table
                    OracleCommand pricecmd = new OracleCommand(
                        "SELECT price FROM Services WHERE service_id = :sid", conn);
                    pricecmd.Parameters.Add(":sid", row.Cells["service_id"].Value);
                    decimal price = Convert.ToDecimal(pricecmd.ExecuteScalar());

                    int quantity = 1; 

                    OracleCommand cmd = new OracleCommand(@"
            INSERT INTO Reservation_Services (id, reservation_id, service_id, quantity, total_price)
            VALUES (res_service_seq.NEXTVAL, :res_id, :service_id, :quantity, :total_price)", conn);
                    cmd.Parameters.Add(":res_id", reservation_id);
                    cmd.Parameters.Add(":service_id", row.Cells["service_id"].Value);
                    cmd.Parameters.Add(":quantity", quantity);
                    cmd.Parameters.Add(":total_price", price * quantity);
                    cmd.ExecuteNonQuery();
                }
            }
            MessageBox.Show("Services added successfully.");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Menu m = new Menu();
            m.Show();
            this.Close();
        }
    }
}
