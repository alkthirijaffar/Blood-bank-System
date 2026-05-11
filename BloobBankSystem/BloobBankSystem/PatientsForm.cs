using System;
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
using static BloobBankSystem.DB;

namespace BloobBankSystem
{
    public partial class PatientsForm : Form
    {
       

        public PatientsForm()
        {
            InitializeComponent();
            LoadPatients();
        }

        private void PatientsForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'bloodBankDBDataSet2.Patients' table. You can move, or remove it, as needed.
            this.patientsTableAdapter.Fill(this.bloodBankDBDataSet2.Patients);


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
        private void LoadPatients()
        {
            DBConnection.OpenConnection();
            SqlDataAdapter sda = new SqlDataAdapter("SELECT * FROM Patients", DBConnection.con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            DataGridView dgvPatients = (DataGridView)this.Controls["dgvPatients"];
            dgvPatients.DataSource = dt;
            DBConnection.CloseConnection();
        }
        private void ClearForm()
        {
            txtName.Clear();
            cmbBloodType.SelectedIndex = -1;
            txtNeededUnits.Clear();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || cmbBloodType.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtNeededUnits.Text))
            {
                MessageBox.Show("الرجاء إدخال جميع البيانات.");
                return;
            }

            DBConnection.OpenConnection();
            string checkQuery = "SELECT COUNT(*) FROM Patients WHERE Name = @name";
            using (SqlCommand checkCmd = new SqlCommand(checkQuery, DBConnection.con))
            {
                checkCmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("عذراً، هذا الاسم موجود بالفعل في النظام! يرجى التأكد من البيانات.", "تنبيه: سجل مكرر", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    ClearForm();// مسح الحقول عند التكرار
                    return;
                }
            }
                SqlCommand cmd = new SqlCommand("INSERT INTO Patients (Name, BloodType, NeededUnits) VALUES (@Name, @BloodType, @NeededUnits)", DBConnection.con);
            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@BloodType", cmbBloodType.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@NeededUnits", int.Parse(txtNeededUnits.Text));
            cmd.ExecuteNonQuery();
            DBConnection.CloseConnection();
            MessageBox.Show("تم إضافة المريض بنجاح.");
            LoadPatients();
            ClearForm();

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد مريض لتعديله.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) || cmbBloodType.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtNeededUnits.Text))
            {
                MessageBox.Show("الرجاء إدخال جميع البيانات.");
                return;
            }

            int patientId = Convert.ToInt32(dgvPatients.SelectedRows[0].Cells["PatientID"].Value);

            DBConnection.OpenConnection();
            SqlCommand cmd = new SqlCommand("UPDATE Patients SET Name = @Name, BloodType = @BloodType, NeededUnits = @NeededUnits WHERE PatientID = @PatientID", DBConnection.con);
            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@BloodType", cmbBloodType.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@NeededUnits", int.Parse(txtNeededUnits.Text));
            cmd.Parameters.AddWithValue("@PatientID", patientId);
            cmd.ExecuteNonQuery();
            DBConnection.CloseConnection();
            MessageBox.Show("تم تعديل بيانات المريض بنجاح.");
            LoadPatients();
            ClearForm();
        }

        private void dgvPatients_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
           
        }

        private void dgvPatients_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridView dgvPatients = (DataGridView)sender;
                DataGridViewRow row = dgvPatients.Rows[e.RowIndex];
                ((TextBox)this.Controls["txtName"]).Text = row.Cells["namepatient"].Value.ToString();
                ((ComboBox)this.Controls["cmbBloodType"]).SelectedItem = row.Cells["BloodType"].Value.ToString();
                ((TextBox)this.Controls["txtNeededUnits"]).Text = row.Cells["NeededUnits"].Value.ToString();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvPatients.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد مريض لحذفه.");
                return;
            }

            if (MessageBox.Show("هل أنت متأكد من حذف هذا المريض؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int patientId = Convert.ToInt32(dgvPatients.SelectedRows[0].Cells["PatientID"].Value);

                DBConnection.OpenConnection();
                SqlCommand cmd = new SqlCommand("DELETE FROM Patients WHERE PatientID = @PatientID", DBConnection.con);
                cmd.Parameters.AddWithValue("@PatientID", patientId);
                cmd.ExecuteNonQuery();
                DBConnection.CloseConnection();
                MessageBox.Show("تم حذف المريض بنجاح.");
                LoadPatients();
                ClearForm();
            }
        }
        private void SearchPatients(string searchTerm)
        {
            try
            {
                // فتح الاتصال بقاعدة البيانات
                DBConnection.OpenConnection();

                // استعلام البحث بالاسم أو فصيلة الدم في جدول المرضى
                string query = "SELECT * FROM Patients WHERE Name LIKE @Search OR BloodType LIKE @Search";

                SqlDataAdapter sda = new SqlDataAdapter(query, DBConnection.con);
                // إضافة علامة % للبحث المرن
                sda.SelectCommand.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                DataTable dt = new DataTable();
                sda.Fill(dt);

                // ربط النتائج بالـ DataGridView الخاص بالمرضى
                dgvPatients.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء البحث عن المرضى: " + ex.Message);
            }
            finally
            {
                DBConnection.CloseConnection();
            }
        }

        private void txtSearchPatients_TextChanged(object sender, EventArgs e)
        {
           
                // استدعاء ميثود البحث وتمرير النص المدخل
                SearchPatients(txtSearchPatients.Text.Trim());
            

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
