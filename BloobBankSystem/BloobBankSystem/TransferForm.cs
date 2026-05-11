using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static BloobBankSystem.DB;

namespace BloobBankSystem
{
    public partial class TransferForm : Form
    {
        public TransferForm()
        {
            InitializeComponent();
            GenerateReport();
        }

        private void GenerateReport()
        {
            DBConnection.OpenConnection();
            SqlDataAdapter sda = new SqlDataAdapter("SELECT BloodType, SUM(Quantity) AS TotalQuantity FROM BloodBags GROUP BY BloodType", DBConnection.con);
            DataTable dt = new DataTable();
            sda.Fill(dt);

            DataGridView dgvReport = (DataGridView)this.Controls["dgvReport"];
            dgvReport.DataSource = dt;

            // Add columns if not already added by DataSource
            if (!dgvReport.Columns.Contains("BloodType"))
            {
                dgvReport.Columns.Add("BloodType", "فصيلة الدم");
            }
            if (!dgvReport.Columns.Contains("TotalQuantity"))
            {
                dgvReport.Columns.Add("TotalQuantity", "الكمية الكلية");
            }

            // Set column headers
            dgvReport.Columns["BloodType"].HeaderText = "فصيلة الدم";
            dgvReport.Columns["TotalQuantity"].HeaderText = "الكمية الكلية";

            DBConnection.CloseConnection();
        }

        private void dgvReport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void TransferForm_Load(object sender, EventArgs e)
        {

        }
    }
}
