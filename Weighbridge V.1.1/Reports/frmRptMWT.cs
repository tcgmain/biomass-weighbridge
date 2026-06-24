using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace Weighbridge_V._1._0.Reports
{
    public partial class frmRptMWT : MetroFramework.Forms.MetroForm

    {
        private MySqlDataAdapter mySqlDataAdapter;
        public frmRptMWT()
        {
            InitializeComponent();

        }

        private void frmRptMWT_Load(object sender, EventArgs e)
        {
            Functions.FillComboBox(@"select distinct product from tblticket;", cmbProduct);
            Functions.FillComboBox(@"select distinct Transaction from tblticket;", cmbTrans);
            Functions.FillComboBox(@"select distinct company from tblticket;", cmbCompany);
            //metroComboBox1.SelectedIndex = 0;
        }

        private void metroComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            frmHome frmhome = new frmHome();
            String sql = @"select * from tblticket where SecondWeightCreatedDateTime >= '" + dtFrom.Value.ToString("yyyy-MM-dd") +
                            "' and SecondWeightCreatedDateTime <= '" + dtTo.Value.ToString("yyyy-MM-dd") + " 23:59:59' ";

            sql += !String.IsNullOrEmpty(cmbProduct.Text) ? " and product = '"+ cmbProduct.Text + "' " : null  ;
            sql += !String.IsNullOrEmpty(cmbTrans.Text)   ? " and Transaction ='" + cmbTrans.Text + "' " : null;
            sql += !String.IsNullOrEmpty(cmbCompany.Text) ? " and company ='" + cmbCompany.Text + "' " : null;
            sql += ";";
      
            frmhome.fillGrid(metroGrid1, dataSet1, sql);

        }

    }
}
