using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MARQUEZ_IT201NS_LABACT2_MIDTERM
{
    public partial class HospitalDashboard : Form
    {
        public HospitalDashboard()
        {
            InitializeComponent();
        }

        private void OpenPatientForm()
        {
            PatientForm pf = new PatientForm();
            pf.MdiParent = this;
            pf.Show();
        }

        private void newPatientToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenPatientForm();
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            OpenDoctorForm();
        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            OpenBillingForm();
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void closeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }

        private void openPatientFormToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenPatientForm();
        }

        private void openDoctorFormToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            OpenDoctorForm();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            OpenPatientForm();
        }

        private void newDoctorToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenDoctorForm();
        }

        private void newBillingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenBillingForm();
        }

        private void arrangeWindowsToolStripButton_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void toolStripToolStripMenuItem_Click(object sender, EventArgs e)
        {
            toolStrip1.Visible = !toolStrip1.Visible;
            toolStripToolStripMenuItem.Checked = toolStrip1.Visible;
        }

        private void closeAllWindowsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in this.MdiChildren)
            {
                child.Close();
            }
        }

        private void OpenDoctorForm()
        {
            DoctorForm df = new DoctorForm();
            df.MdiParent = this;
            df.Show();
        }

        private void OpenBillingForm()
        {
            BillingForm bf = new BillingForm();
            bf.MdiParent = this;
            bf.Show();
        }
    }
}
