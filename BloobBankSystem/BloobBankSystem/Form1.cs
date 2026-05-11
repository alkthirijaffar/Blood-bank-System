using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BloobBankSystem
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnDonors_Click(object sender, EventArgs e)
        {
            DonorsForm donorsForm = new DonorsForm();
            donorsForm.Show();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnStock_Click(object sender, EventArgs e)
        {
           StockForm DonationsForm = new StockForm();
            DonationsForm.ShowDialog();
        }

        private void btnPatients_Click(object sender, EventArgs e)
        {
            PatientsForm patientsForm = new PatientsForm();
            patientsForm.Show();
        }

        private void btnDonations_Click(object sender, EventArgs e)
        {
        
        }

        private void btnTransfers_Click(object sender, EventArgs e)
        {
            TransferForm reportForm = new TransferForm();
            reportForm.Show();
        }
    }
}
