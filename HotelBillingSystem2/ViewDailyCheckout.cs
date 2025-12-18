using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HotelBillingSystem2
{
    public partial class ViewDailyCheckout : Form
    {
        public ViewDailyCheckout()
        {
            InitializeComponent();
        }

        private void ViewDailyCheckout_Load(object sender, EventArgs e)
        {
            var customers = CustomerList.GetCustomers();
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = customers;

        }

        private void btnback_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form1 form = new Form1();
            form.ShowDialog();
        }
    }
}
