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
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
          
            booking b = new booking();
            b.Show();
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            manage_services ms = new manage_services();
            ms.Show();
            this.Close();
        }
        private void button3_Click(object sender, EventArgs e)
        {

            booking b = new booking();
            b.Show();
            this.Close();
        }

        private void Menu_Load(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {
            reports rps = new reports();
            rps.Show();
            this.Close();
        }
    }
}
