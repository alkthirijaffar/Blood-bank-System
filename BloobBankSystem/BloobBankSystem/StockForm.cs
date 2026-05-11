using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.Odbc;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static BloobBankSystem.DB;

namespace BloobBankSystem
{
    public partial class StockForm : Form
    {
        

        public StockForm()
        {
            InitializeComponent();
            LoadBloodBags();
        }


        private void LoadBloodBags()
        {
            DBConnection.OpenConnection();
            SqlDataAdapter sda = new SqlDataAdapter("SELECT * FROM BloodBags", DBConnection.con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            DataGridView dgvBloodBags = (DataGridView)this.Controls["dgvBloodBags"];
            dgvBloodBags.DataSource = dt;
            DBConnection.CloseConnection();
        }

        private void ClearForm(ComboBox cmbBloodType, TextBox txtQuantity, DateTimePicker dtpExpiryDate)
        {
            cmbBloodType.SelectedIndex = -1;
            txtQuantity.Clear();
            dtpExpiryDate.Value = DateTime.Now;
        }

        private void StockForm_Load(object sender, EventArgs e)
        {
            cmbBloodType.Items.Clear();
            cmbBloodType.Items.Add("A+");
            cmbBloodType.Items.Add("A-");
            cmbBloodType.Items.Add("B+");
            cmbBloodType.Items.Add("B-");
            cmbBloodType.Items.Add("AB+");
            cmbBloodType.Items.Add("AB-");
            cmbBloodType.Items.Add("O+");
            cmbBloodType.Items.Add("O-");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbBloodType.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("الرجاء إدخال جميع البيانات.");
                return;
            }

            DBConnection.OpenConnection();
            SqlCommand cmd = new SqlCommand("INSERT INTO BloodBags (BloodType, Quantity, ExpiryDate) VALUES (@BloodType, @Quantity, @ExpiryDate)", DBConnection.con);
            cmd.Parameters.AddWithValue("@BloodType", cmbBloodType.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));
            cmd.Parameters.AddWithValue("@ExpiryDate", dtpExpiryDate.Value);
            cmd.ExecuteNonQuery();
            DBConnection.CloseConnection();
            MessageBox.Show("تم إضافة كيس الدم بنجاح.");
            LoadBloodBags();
            ClearForm(cmbBloodType, txtQuantity, dtpExpiryDate);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (dgvBloodBags.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد كيس دم لتعديله.");
                return;
            }

            if (cmbBloodType.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("الرجاء إدخال جميع البيانات.");
                return;
            }

            int bagId = Convert.ToInt32(dgvBloodBags.SelectedRows[0].Cells["BagID"].Value);

            DBConnection.OpenConnection();
            SqlCommand cmd = new SqlCommand("UPDATE BloodBags SET BloodType = @BloodType, Quantity = @Quantity, ExpiryDate = @ExpiryDate WHERE BagID = @BagID", DBConnection.con);
            cmd.Parameters.AddWithValue("@BloodType", cmbBloodType.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@Quantity", int.Parse(txtQuantity.Text));
            cmd.Parameters.AddWithValue("@ExpiryDate", dtpExpiryDate.Value);
            cmd.Parameters.AddWithValue("@BagID", bagId);
            cmd.ExecuteNonQuery();
            DBConnection.CloseConnection();
            MessageBox.Show("تم تعديل بيانات كيس الدم بنجاح.");
            LoadBloodBags();
            ClearForm(cmbBloodType, txtQuantity, dtpExpiryDate);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvBloodBags.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد كيس دم لحذفه.");
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من حذف كيس الدم هذا؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int bagId = Convert.ToInt32(dgvBloodBags.SelectedRows[0].Cells["BagID"].Value);

                DBConnection.OpenConnection();
                SqlCommand cmd = new SqlCommand("DELETE FROM BloodBags WHERE BagID = @BagID", DBConnection.con);
                cmd.Parameters.AddWithValue("@BagID", bagId);
                cmd.ExecuteNonQuery();
                DBConnection.CloseConnection();
                MessageBox.Show("تم حذف كيس الدم بنجاح.");
                LoadBloodBags();
            }
        }

        private void dgvBloodBags_CellClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridView dgvBloodBags = (DataGridView)sender;
                DataGridViewRow row = dgvBloodBags.Rows[e.RowIndex];
                ((ComboBox)this.Controls["cmbBloodType"]).SelectedItem = row.Cells["BloodType"].Value.ToString();
                ((TextBox)this.Controls["txtQuantity"]).Text = row.Cells["Quantity"].Value.ToString();
                ((DateTimePicker)this.Controls["dtpExpiryDate"]).Value = Convert.ToDateTime(row.Cells["ExpiryDate"].Value);
            }
        }
    }
}
