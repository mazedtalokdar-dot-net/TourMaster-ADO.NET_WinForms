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

namespace WORK_01
{
    public partial class frmGuideData_Storing : Form
    {
        string conStr = "Data Source=.;Integrated Security=True;Initial Catalog=Projectdb;MultipleActiveResultSets=true;TrustServerCertificate=True;";
        SqlConnection sqlCon;
        SqlCommand sqlCmd;
        string GuideId = "";
        public frmGuideData_Storing()
        {
            InitializeComponent();
            sqlCon = new SqlConnection(conStr);
            sqlCon.Open();

        }

        private void frmGuideData_Storing_Load(object sender, EventArgs e)
        {
            LoadLocationCombo();
            LoadTypeCombo();
            dataGridView1.DataSource = FetchGuideData();
        }

        private void LoadLocationCombo()
        {
            SqlDataAdapter sda = new SqlDataAdapter("Select id,locationName from locations", sqlCon);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            cmbLocation.DataSource = dt;
            cmbLocation.ValueMember = "id";
            cmbLocation.DisplayMember = "locationName";

        }
        private void LoadTypeCombo()
        {
            SqlDataAdapter sda = new SqlDataAdapter("select id,Type from GuideType", sqlCon);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            cmbType.DataSource = dt;
            cmbType.ValueMember = "id";
            cmbType.DisplayMember = "Type";

        }
        private DataTable FetchGuideData()
        {
            if (sqlCon.State == ConnectionState.Closed)
            {
                sqlCon.Open();
            }
            DataTable dt = new DataTable();
            sqlCmd = new SqlCommand("spTourGuide", sqlCon);
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.Parameters.AddWithValue("@actionType", "FetchData");
            SqlDataAdapter sda = new SqlDataAdapter(sqlCmd);
            sda.Fill(dt);
            return dt;
        }
        private DataTable FetchRecordData(string GuideId)
        {
            if (sqlCon.State == ConnectionState.Closed)
            {
                sqlCon.Open();
            }
            DataTable dt = new DataTable();
            sqlCmd = new SqlCommand("spTourGuide", sqlCon);
            sqlCmd.CommandType = CommandType.StoredProcedure;
            sqlCmd.Parameters.AddWithValue("@actionType", "FetchRecord");
            sqlCmd.Parameters.AddWithValue("@GuideId", GuideId);
            SqlDataAdapter sda = new SqlDataAdapter(sqlCmd);
            sda.Fill(dt);
            return dt;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGuideName.Text))
            {
                MessageBox.Show("Enter Guide Name!");
                txtGuideName.Select();
            }
            else if (cmbLocation.SelectedIndex <= -1)
            {
                MessageBox.Show("Select Guide's Location!");
                cmbLocation.Select();
            }
            else if (cmbType.SelectedIndex <= -1)
            {
                MessageBox.Show("Select Guides Type!");
                cmbType.Select();
            }
            else if (cmbGender.SelectedIndex <= -1)
            {
                MessageBox.Show("Select Guides Gender!");
                cmbGender.Select();
            }
            else
            {
                try
                {
                    if (sqlCon.State == ConnectionState.Closed)
                    {
                        sqlCon.Open();
                    }
                    DataTable dt = new DataTable();
                    sqlCmd = new SqlCommand("spTourGuide", sqlCon);
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@actionType", "SaveData");
                    sqlCmd.Parameters.AddWithValue("@GuideId", GuideId);
                    sqlCmd.Parameters.AddWithValue("@Name", txtGuideName.Text);
                    sqlCmd.Parameters.AddWithValue("@locationId", cmbLocation.SelectedValue);
                    sqlCmd.Parameters.AddWithValue("@TypeId", cmbType.SelectedValue);
                    sqlCmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem);

                    int num = sqlCmd.ExecuteNonQuery();
                    if (num > 0)
                    {
                        MessageBox.Show("Your Oparetion Succsessfully Compleated!", "Seccess");
                        dataGridView1.DataSource = FetchGuideData();
                    }
                    else
                    {
                        MessageBox.Show("Something is Wrong! Please try Again!", "Failed");
                    }
                }
                catch (Exception ex)
                {

                    MessageBox.Show("Error : " + ex.Message);
                }
            }
        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btnSave.Text = "Update";
                GuideId = dataGridView1.Rows[e.RowIndex].Cells[0].Value.ToString();
                DataTable dataTable = FetchRecordData(GuideId);
                if (dataTable.Rows.Count > 0)
                {
                    GuideId = dataTable.Rows[0][0].ToString();
                    txtGuideName.Text = dataTable.Rows[0][1].ToString();
                    cmbLocation.Text = dataTable.Rows[0][5].ToString();
                    cmbType.Text = dataTable.Rows[0][6].ToString();
                    cmbGender.Text = dataTable.Rows[0][2].ToString();
                }
                else
                {
                    AllClear();
                }
            }
        }

        private void AllClear()
        {
            txtGuideName.Clear();
            cmbLocation.Text = "";
            cmbType.Text = "";
            cmbGender.SelectedIndex = -1;
            GuideId = "";
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = FetchGuideData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(GuideId))
            {
                try
                {
                    if (sqlCon.State == ConnectionState.Closed)
                    {
                        sqlCon.Open();
                    }
                    DataTable dt = new DataTable();
                    sqlCmd = new SqlCommand("spTourGuide", sqlCon);
                    sqlCmd.CommandType = CommandType.StoredProcedure;
                    sqlCmd.Parameters.AddWithValue("@actionType", "DeleteData");
                    sqlCmd.Parameters.AddWithValue("@GuideId", GuideId);

                    int num = sqlCmd.ExecuteNonQuery();
                    if (num > 0)
                    {
                        MessageBox.Show("Your Oparetion Succsessfully Compleated!", "Seccess");
                        dataGridView1.DataSource = FetchGuideData();
                        AllClear();
                    }
                }
                catch (Exception)
                {

                    throw;
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            AllClear();
        }
    }
}
