using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WORK_01
{
    public partial class frmEdit : Form
    {
        List<SpotDetails> details = new List<SpotDetails>();
        string currentFile = "";
        string oldfile = "";
        public frmEdit()
        {
            InitializeComponent();
        }
        public frmDataShow TheForm { get; set; }
        public int IdToEdit { get; set; }

        private void frmEdit_Load(object sender, EventArgs e)
        {
            
            dataGridView1.AutoGenerateColumns=false;
            LoadInForm();
        }

        private void LoadInForm()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString)) 
            {
                using (SqlCommand cmd = new SqlCommand("Select * from tourist where TouristId=@TouristId",con))
                {
                    cmd.Parameters.AddWithValue("@TouristId", IdToEdit);
                    con.Open();
                    SqlDataReader dataReader=cmd.ExecuteReader();
                    if (dataReader.Read())
                    {
                        txtTouristName.Text = dataReader.GetString(1);
                        dtpDateofBirth.Value = dataReader.GetDateTime(2).Date;
                        chkStratInDhaka.Checked= dataReader.GetBoolean(3);
                        pictureBox1.Image = Image.FromFile(@"..\..\Images\" + dataReader.GetString(4));
                        oldfile = dataReader.GetString(4);
                    }
                    dataReader.Close();
                    cmd.CommandText = "select * from spot where TouristId=@TouristId";
                    cmd.Parameters.Clear();
                    cmd.Parameters.AddWithValue("@TouristId", IdToEdit);
                    SqlDataReader dataReader2 = cmd.ExecuteReader();
                    while (dataReader2.Read()) 
                    {
                        details.Add(new SpotDetails
                        {
                            spotName = dataReader2.GetString(1),
                            startingDate = dataReader2.GetDateTime(2).Date,
                            endingDate = dataReader2.GetDateTime(3).Date,
                            tourFee = dataReader2.GetDecimal(4)
                        });
                    }
                    SetDataSource();

                    con.Close();
                }
            }
        }

        private void SetDataSource()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = details;

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                this.pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                currentFile = openFileDialog1.FileName;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 4)
            {
                details.RemoveAt(e.RowIndex);
                dataGridView1.DataSource = null;
                dataGridView1.DataSource = details;
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                con.Open();
                using(SqlTransaction transaction = con.BeginTransaction())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.Transaction = transaction;
                        string ff = oldfile;
                        if(currentFile!= "")
                        {
                            string ext = Path.GetExtension(currentFile);
                            ff = Path.GetFileNameWithoutExtension(Guid.NewGuid().ToString()) + ext;

                            string savepath = @"..\..\Images\" + ff;
                            MemoryStream ms = new MemoryStream(File.ReadAllBytes(currentFile));
                            byte[] bytes = ms.ToArray();
                            FileStream fs = new FileStream(savepath, FileMode.Create);
                            fs.Write(bytes, 0, bytes.Length);
                            fs.Close();
                        }
                        cmd.CommandText = "UPDATE tourist SET TouristName=@TouristName,DateOfBirth=@DateOfBirth,InsideDhaka=@InsideDhaka,Picture=@Picture WHERE TouristId=@TouristId";
                        cmd.Parameters.AddWithValue("@TouristId", IdToEdit);
                        cmd.Parameters.AddWithValue("@TouristName", txtTouristName.Text);
                        cmd.Parameters.AddWithValue("@DateOfBirth", dtpDateofBirth.Value);
                        cmd.Parameters.AddWithValue("@InsideDhaka", chkStratInDhaka.Checked);
                        cmd.Parameters.AddWithValue("@Picture", ff);

                        try
                        {
                            cmd.ExecuteNonQuery();
                            cmd.CommandText = "DELETE  FROM spot WHERE TouristID=@TouristID";
                            cmd.Parameters.Clear();
                            cmd.Parameters.AddWithValue("@TouristId", IdToEdit);
                            cmd.ExecuteNonQuery();
                            foreach(var s in details)
                            {
                                cmd.CommandText = "INSERT INTO spot(SpotName,StartingDate,EndingDate,TourFee,TouristID) VALUES(@SpotName,@StartingDate,@EndingDate,@TourFee,@TouristID)";

                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@SpotName", s.spotName);
                                cmd.Parameters.AddWithValue("@StartingDate", s.startingDate);
                                cmd.Parameters.AddWithValue("@EndingDate", s.endingDate);
                                cmd.Parameters.AddWithValue("@TourFee", s.tourFee);
                                cmd.Parameters.AddWithValue("@TouristID", IdToEdit);

                                cmd.ExecuteNonQuery();
                            }
                            transaction.Commit();
                            TheForm.DataBindinSource();
                            MessageBox.Show("Data Updated Succssfully!!", "Succsess");
                            this.Close();

                        }
                        catch 
                        {

                            transaction.Rollback();
                        }
                    }
                }
                con.Close();
            }
        }

        private void btnAddSpot_Click(object sender, EventArgs e)
        {
            details.Add(new SpotDetails
            {
                spotName = txtSpotName.Text,
                startingDate = dtpStartingDate.Value,
                endingDate = dtpEndingDate.Value,
                tourFee = Convert.ToDecimal(txtTourFee.Text)
            });
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = details;
        }

        private void btnDeleteData_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                con.Open();
                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    string sql = "DELETE FROM spot WHERE TouristID=@TouristID";
                    using (SqlCommand cmd = new SqlCommand(sql, con,transaction))
                    {
                        cmd.Parameters.AddWithValue("@TouristID", IdToEdit);
                        try
                        {
                            cmd.ExecuteNonQuery();
                            cmd.Parameters.Clear();
                            cmd.CommandText = "DELETE FROM tourist WHERE TouristId=@TouristId";
                            cmd.Parameters.AddWithValue("@TouristId", IdToEdit);
                            cmd.ExecuteNonQuery();
                            transaction.Commit();
                            MessageBox.Show("Data Deleted Successfully", "Deleted");
                            TheForm.DataBindinSource();
                            this.Close();
                        }
                        catch 
                        {

                            transaction.Rollback();
                            MessageBox.Show("Data delete request failed! Try again.", "Error");
                        }
                    }
                    con.Close();
                }
            }
        }
    }
}
