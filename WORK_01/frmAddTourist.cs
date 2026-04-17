using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WORK_01
{
    public partial class frmAddTourist : Form
    {
        List<SpotDetails> details = new List<SpotDetails>();
        string currentFile = "";

        public frmAddTourist()
        {
            InitializeComponent();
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

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                this.pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
                currentFile = openFileDialog1.FileName;
            }
        }

        private void frmAddTourist_Load(object sender, EventArgs e)
        {
            dataGridView1.AutoGenerateColumns = false;
        }

        private void btnSaveData_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                con.Open();
                using(SqlTransaction trx = con.BeginTransaction())
                {
                    using (SqlCommand cmd = new SqlCommand())
                    {
                        cmd.Connection = con;
                        cmd.Transaction = trx;

                        //Insert data into tourist Table

                        string ext=Path.GetExtension(currentFile);
                        string ff = Path.GetFileNameWithoutExtension(Guid.NewGuid().ToString()) + ext;
                        if (string.IsNullOrEmpty(currentFile))
                        {
                            MessageBox.Show("Please select an image first.");
                            return;
                        }
                        string savepath = @"..\..\Images\" + ff;
                        MemoryStream ms= new MemoryStream(File.ReadAllBytes(currentFile));
                        byte[] bytes =ms.ToArray();


                        using (FileStream fs = new FileStream(savepath, FileMode.Create))
                        {
                            fs.Write(bytes, 0, bytes.Length);
                        } 
                        cmd.CommandText = "INSERT INTO tourist(TouristName,DateOfBirth,InsideDhaka,Picture,Photo) VALUES(@TouristName,@DateOfBirth,@InsideDhaka,@Picture,@Photo) SELECT SCOPE_IDENTITY()";

                        cmd.Parameters.AddWithValue("@TouristName", txtTouristName.Text);
                        cmd.Parameters.AddWithValue("@DateOfBirth", dtpDateofBirth.Value);
                        cmd.Parameters.AddWithValue("@InsideDhaka", chkStratInDhaka.Checked);
                        cmd.Parameters.AddWithValue("@Picture", ff);
                        cmd.Parameters.AddWithValue("@Photo",bytes.Length);


                        //insert into Spot table

                        try
                        {
                            int tId = Convert.ToInt32(cmd.ExecuteScalar());
                            foreach (var s in details)
                            {
                                cmd.CommandText = "INSERT INTO spot(SpotName,StartingDate,EndingDate,TourFee,TouristID) VALUES(@SpotName,@StartingDate,@EndingDate,@TourFee,@TouristID)";

                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@SpotName", s.spotName);
                                cmd.Parameters.AddWithValue("@StartingDate", s.startingDate);
                                cmd.Parameters.AddWithValue("@EndingDate", s.endingDate);
                                cmd.Parameters.AddWithValue("@TourFee", s.tourFee);
                                cmd.Parameters.AddWithValue("@TouristID", tId);

                                cmd.ExecuteNonQuery();
                            }
                            trx.Commit();
                            MessageBox.Show("Data Inserted Succsesfully!", "Done!");
                            this.Close();
                        }
                        catch 
                        {
                            trx.Rollback();
                            MessageBox.Show("Something is wrong!Please Try Again later!");
                        }
                        
                    }
                }
                con.Close();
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
    }
    public class SpotDetails
    {
        public string spotName { get; set; }
        public DateTime startingDate { get; set; }
        public DateTime endingDate { get; set; }
        public decimal tourFee { get; set; }
    }
}
