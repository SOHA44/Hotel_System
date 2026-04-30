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
    public partial class report1 : Form
    {
        Availabilityrooms cr;
        public report1()
        {
            InitializeComponent();
        }

        

        private void Form1_Load(object sender, EventArgs e)
        {
            cr = new Availabilityrooms();
            crystalReportViewer1.ReportSource = cr;
        }
        private void button1_Click(object sender, EventArgs e)
        {

            
        }

        private void listView1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            reports rp = new reports();
            rp.Show();
            this.Close();
        }
    }
}
