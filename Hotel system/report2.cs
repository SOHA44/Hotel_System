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
    public partial class report2 : Form

    {
        CrystalReport8 rpt;
        public report2()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            rpt = new CrystalReport8();
            rpt.SetParameterValue("FromDate", dateTimePicker1.Value);
            rpt.SetParameterValue("ToDate", dateTimePicker2.Value);

            crystalReportViewer1.ReportSource = rpt;
            crystalReportViewer1.Refresh();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            reports rp = new reports();
            rp.Show();
            this.Close();
        }
    }
}
