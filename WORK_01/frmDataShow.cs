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
    public partial class frmDataShow : Form
    {
        BindingSource TD = new BindingSource();
        BindingSource SD = new BindingSource();
        DataSet ds;

        public frmDataShow()
        {
            InitializeComponent();
        }

        private void frmDataShow_Load(object sender, EventArgs e)
        {
            DataBindinSource();
        }

        public void DataBindinSource()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["db"].ConnectionString))
            {
                using (SqlDataAdapter sda=new SqlDataAdapter("select * from tourist",con))
                {
                    ds=new DataSet();
                    sda.Fill(ds,"Tourist");
                    sda.SelectCommand.CommandText = "Select * from spot";
                    sda.Fill(ds, "spot");

                    ds.Tables["Tourist"].Columns.Add(new DataColumn("image", typeof(byte[])));
                    for (int i = 0; i < ds.Tables["Tourist"].Rows.Count; i++)
                    {

                        ds.Tables["Tourist"].Rows[i]["image"] = File.ReadAllBytes($@"..\..\Images\{ds.Tables["Tourist"].Rows[i]["picture"]}");
                    }

                        DataRelation relation = new DataRelation("Foregin_Tourist", ds.Tables["Tourist"].Columns["TouristId"], ds.Tables["spot"].Columns["TouristID"]);
                        ds.Relations.Add(relation);
                        TD.DataSource = ds;
                        TD.DataMember = "Tourist";

                        SD.DataSource = TD;
                        SD.DataMember = "Foregin_Tourist";
                        dataGridView1.DataSource= SD;


                        AddDataBindings();
                    
                }
            }
        }
        private void AddDataBindings()
        {
            lblTouristId.DataBindings.Clear();
            lblTouristId.DataBindings.Add("Text", TD, "TouristId");

            lblTouristName.DataBindings.Clear();
            lblTouristName.DataBindings.Add("Text", TD, "TouristName");


            
            Binding binding= new Binding("Text", TD, "DateOfBirth", true); 
            binding.Format += Bm_Format;
            lblDateOfBirth.DataBindings.Clear();
            lblDateOfBirth.DataBindings.Add(binding);

            pictureBox1.DataBindings.Clear();
            pictureBox1.DataBindings.Add(new Binding("Image", TD, "image", true));

            chkStratInDhaka.DataBindings.Clear();
            chkStratInDhaka.DataBindings.Add("Checked", TD, "InsideDhaka", true);



        }

        private void Bm_Format(object sender, ConvertEventArgs e)
        {
            DateTime d = (DateTime)e.Value;
            e.Value = d.ToString("dd-MM-yyyy");
        }

        private void btnFirst_Click(object sender, EventArgs e)
        {
            TD.MoveFirst();
        }

        private void btnLast_Click(object sender, EventArgs e)
        {
            TD.MoveLast();
        }

        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (TD.Position >0)
            {
                TD.MovePrevious();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (TD.Position < TD.Count - 1)
            {
                TD.MoveNext();
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
             int v=int.Parse((TD.Current as DataRowView).Row[0].ToString());
             new frmEdit { TheForm = this, IdToEdit = v }.ShowDialog(); 
        }
    }
}
