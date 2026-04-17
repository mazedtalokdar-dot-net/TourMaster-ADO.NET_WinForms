using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WORK_01
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void masterDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddTourist addTourist = new frmAddTourist();
            addTourist.Show();
            addTourist.MdiParent = this;
        }

        private void touristDataToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmDataShow frmDataShow = new frmDataShow();
            frmDataShow.Show();
            frmDataShow.MdiParent=this;
        }

        private void tourGuideToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmGuideData_Storing frmGuide=new frmGuideData_Storing();
            frmGuide.Show();
            frmGuide.MdiParent=this;
        }
    }
}
