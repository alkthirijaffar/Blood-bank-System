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
using static BloobBankSystem.DB;

namespace BloobBankSystem
{
    public partial class DonorsForm : Form
    {
       
        public DonorsForm()
        {
            InitializeComponent();
            LoadDonors();
        }

        private void LoadDonors()
        {
            DBConnection.OpenConnection();
            SqlDataAdapter sda = new SqlDataAdapter("SELECT * FROM Donors", DBConnection.con);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            DataGridView dgvDonors = (DataGridView)this.Controls["dgvDonors"];
            dgvDonors.DataSource = dt;
            DBConnection.CloseConnection();
        }

        private void ClearForm(TextBox txtName, TextBox txtAge, ComboBox cmbGender, ComboBox cmbBloodType, TextBox txtPhone, TextBox txtQuantity)
        {
            txtName.Clear();
            txtAge.Clear();
            cmbGender.SelectedIndex = -1;
            cmbBloodType.SelectedIndex = -1;
            txtPhone.Clear();
            txtQuantity.Clear();
            dtpDonationDate.Value = DateTime.Now;
        }

        private void DGVDonors_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridView DGVDonors = (DataGridView)sender;
                DataGridViewRow row = DGVDonors.Rows[e.RowIndex];
                ((TextBox)this.Controls["txtName"]).Text = row.Cells["DonorName"].Value.ToString();
                ((TextBox)this.Controls["txtAge"]).Text = row.Cells["Age"].Value.ToString();
                ((ComboBox)this.Controls["cmbGender"]).SelectedItem = row.Cells["Gender"].Value.ToString();
                ((ComboBox)this.Controls["cmbBloodType"]).SelectedItem = row.Cells["BloodType"].Value.ToString();
                ((TextBox)this.Controls["txtPhone"]).Text = row.Cells["Phone"].Value.ToString();
                ((TextBox)this.Controls["txtQuantity"]).Text = row.Cells["Quantity"].Value.ToString();
            }
        }

        private void DonorsForm_Load(object sender, EventArgs e)
        {
           
            LoadDonors();
            
            cmbBloodType.Items.Clear();
            cmbBloodType.Items.Add("A+");
            cmbBloodType.Items.Add("A-");
            cmbBloodType.Items.Add("B+");
            cmbBloodType.Items.Add("B-");
            cmbBloodType.Items.Add("AB+");
            cmbBloodType.Items.Add("AB-");
            cmbBloodType.Items.Add("O+");
            cmbBloodType.Items.Add("O-");


            cmbGender.Items.Clear();
            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtAge.Text) || cmbGender.SelectedIndex == -1 ||  cmbBloodType.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrEmpty(txtQuantity.Text))
            {
                MessageBox.Show("الرجاء إدخال جميع البيانات.");
                return;
            }

            DBConnection.OpenConnection();
            string checkQuery = "SELECT COUNT(*) FROM Donors WHERE Name = @name";
            using (SqlCommand checkCmd = new SqlCommand(checkQuery, DBConnection.con))
            {
                checkCmd.Parameters.AddWithValue("@name", txtName.Text.Trim());
                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    MessageBox.Show("عذراً، هذا الاسم موجود بالفعل في النظام! يرجى التأكد من البيانات.", "تنبيه: سجل مكرر", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                    ClearForm(txtName, txtAge, cmbGender, cmbBloodType, txtPhone, txtQuantity);// مسح الحقول عند التكرار
                    return;
                }
            }
            SqlCommand cmd = new SqlCommand("INSERT INTO Donors (Name, Age, Gender, BloodType, Phone, Quantity, DonationDate) VALUES (@Name, @Age, @Gender, @BloodType, @Phone, @Quantity, @DonationDate)", DBConnection.con);
            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@Age", int.Parse(txtAge.Text));
            cmd.Parameters.AddWithValue("@Gender", cmbGender.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@BloodType", cmbBloodType.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@Quantity", txtQuantity.Text);
            cmd.Parameters.AddWithValue("@DonationDate", dtpDonationDate.Text);
            cmd.ExecuteNonQuery();
            DBConnection.CloseConnection();
            MessageBox.Show("تم إضافة المتبرع بنجاح.");
            LoadDonors();
            ClearForm(txtName, txtAge, cmbGender, cmbBloodType, txtPhone, txtQuantity);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvDonors.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد متبرع لتعديله.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtAge.Text) || cmbGender.SelectedIndex == -1 || cmbBloodType.SelectedIndex == -1 || string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrEmpty(txtQuantity.Text))
            {
                MessageBox.Show("الرجاء إدخال جميع البيانات.");
                return;
            }

            int donorId = Convert.ToInt32(dgvDonors.SelectedRows[0].Cells["DonorID"].Value);

            DBConnection.OpenConnection();
            SqlCommand cmd = new SqlCommand("UPDATE Donors SET Name = @Name, Age = @Age, Gender = @Gender, BloodType = @BloodType, Phone = @Phone, Quantity = @Quantity, DonationDate = @DonationDate WHERE DonorID = @DonorID", DBConnection.con);
           
            
            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@Age", int.Parse(txtAge.Text));
            cmd.Parameters.AddWithValue("@Gender", cmbGender.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@BloodType", cmbBloodType.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@Quantity", txtQuantity.Text);
            cmd.Parameters.AddWithValue("@DonationDate", dtpDonationDate.Text);
            cmd.Parameters.AddWithValue("@DonorID", donorId);
            cmd.ExecuteNonQuery();
            DBConnection.CloseConnection();
            MessageBox.Show("تم تعديل بيانات المتبرع بنجاح.");
            LoadDonors();
            ClearForm(txtName, txtAge, cmbGender, cmbBloodType, txtPhone, txtQuantity);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvDonors.SelectedRows.Count == 0)
            {
                MessageBox.Show("الرجاء تحديد متبرع لحذفه.");
                return;
            }

            
                if (MessageBox.Show("هل أنت متأكد من حذف هذا المتبرع؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    int donorId = Convert.ToInt32(dgvDonors.SelectedRows[0].Cells["DonorID"].Value);

                    DBConnection.OpenConnection();
                    SqlCommand cmd = new SqlCommand("DELETE FROM Donors WHERE DonorID = @DonorID", DBConnection.con);
                    cmd.Parameters.AddWithValue("@DonorID", donorId);
                    cmd.ExecuteNonQuery();
                    DBConnection.CloseConnection();
                    MessageBox.Show("تم حذف المتبرع بنجاح.");
                    LoadDonors();
                    // ClearForm after deletion is handled by LoadDonors implicitly refreshing
                }

            ClearForm(txtName, txtAge, cmbGender, cmbBloodType, txtPhone, txtQuantity);
        }     


        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void SearchDonors(string searchTerm)
        {
            try
            {
                // فتح الاتصال بقاعدة البيانات
                DBConnection.OpenConnection();

                // استعلام البحث بالاسم أو فصيلة الدم
                string query = "SELECT * FROM Donors WHERE Name LIKE @Search OR BloodType LIKE @Search";

                SqlDataAdapter sda = new SqlDataAdapter(query, DBConnection.con);
                // إضافة علامة % للبحث عن أي نص يحتوي على الكلمة المدخلة
                sda.SelectCommand.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                DataTable dt = new DataTable();
                sda.Fill(dt);

                // ربط البيانات بالجدول
                dgvDonors.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ أثناء البحث: " + ex.Message);
            }
            finally
            {
                DBConnection.CloseConnection();
            }
        }

        private void SearchDonors_TextChanged(object sender, EventArgs e)
        {
           
            
                // استدعاء ميثود البحث وتمرير النص الموجود في مربع البحث
                SearchDonors(txtSearch.Text.Trim());
            

        }

        private void dgvDonors_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }

}
