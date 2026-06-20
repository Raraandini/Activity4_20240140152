using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CRUDMahasiswaADO
{
    public partial class Form3 : Form
    {
        DAL dbLogic = new DAL();

        private CrystalReport1 listMahasiswa = new CrystalReport1();

        public Form3(string prodi, DateTime tglMasuk)
        {
            InitializeComponent();

            try
            {
                DataTable dtMahasiswa = dbLogic.getDataRekap(prodi, tglMasuk);

                if (dtMahasiswa.Rows.Count > 0)
                {
                    listMahasiswa.SetDataSource(dtMahasiswa);
                    crystalReportViewer1.ReportSource = listMahasiswa;
                    crystalReportViewer1.Refresh();
                }
                else
                {
                    MessageBox.Show("Data tidak ditemukan untuk kriteria tersebut.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal load data: " + ex.Message);
            }
        }        

        private void Form3_Load(object sender, EventArgs e)
        {
            LoadReport();
        }

        private void LoadReport()
        {
           
        }


        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            base.OnFormClosed(e);
            listMahasiswa?.Dispose();
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {

        }
    }
}