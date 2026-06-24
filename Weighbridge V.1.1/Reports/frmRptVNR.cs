using CrystalDecisions.CrystalReports.Engine;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using MySql.Data.MySqlClient;

namespace Weighbridge_V._1._0.Reports
{
    public partial class frmRptVNR : MetroFramework.Forms.MetroForm
    {
        private MySqlDataAdapter mySqlDataAdapter;
        public frmRptVNR()
        {
            InitializeComponent();
        }

        private void frmRptVNR_Load(object sender, EventArgs e)
        {
            Functions.FillComboBox(@"select idtblticket from tblticket;",metroComboBox1);
            metroComboBox1.SelectedIndex = 0;
        }

        private void metroComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {          
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {

            
            if (Functions.con.State == ConnectionState.Closed) 
            { 

             /*   MySqlCommand myCommand = (MySqlCommand)Functions.con.CreateCommand();
                myCommand.CommandText = "SELECT idtblticket FROM tblticket";
                Functions.con.Open();
                MySqlDataReader myReader = myCommand.ExecuteReader();*/
                
                // String ticket = metroComboBox1.Text;

                DataSet1 ds = new DataSet1();
                DataTable t = ds.Tables.Add("Ticket");
                t.Columns.Add("ID", Type.GetType("System.String"));
                t.Columns.Add("LorryNo", Type.GetType("System.String"));
                t.Columns.Add("Company", Type.GetType("System.String"));
                t.Columns.Add("ERPRef", Type.GetType("System.String"));
                t.Columns.Add("FirstWeight", Type.GetType("System.String"));
                t.Columns.Add("SecondWeight", Type.GetType("System.String"));
                t.Columns.Add("NetWeight", Type.GetType("System.String"));
                t.Columns.Add("FirstWeightCreatedDateTime", Type.GetType("System.String"));
                t.Columns.Add("SecondWeightCreatedDateTime", Type.GetType("System.String"));
                t.Columns.Add("SecondWeightCreatedBy", Type.GetType("System.String"));
                t.Columns.Add("User", Type.GetType("System.String"));
                t.Columns.Add("noofbags", Type.GetType("System.String"));
                t.Columns.Add("avgweight", Type.GetType("System.String"));
                t.Columns.Add("noofcopies", Type.GetType("System.String"));
                t.Columns.Add("remark", Type.GetType("System.String"));
                t.Columns.Add("product", Type.GetType("System.String"));

                DataRow r;

              //  while (myReader.Read())
            //    {
                // String ticket = myReader.GetString(0);

                String ticket = metroComboBox1.Text;
                r = t.NewRow();
                    r["ID"] = Functions.tickteInfo("idtblticket", ticket);
                   
                    r["LorryNo"] = Functions.tickteInfo("LorryNo", ticket);
                    r["Company"] = Functions.tickteInfo("Company", ticket);
                    r["ERPRef"] = Functions.tickteInfo("ERPRef", ticket);
                    r["FirstWeight"] = Functions.tickteInfo("FirstWeight", ticket);

                r["FirstWeight"] = Functions.getData("select round(FirstWeight,2) from tblticket  where idtblTicket=" + ticket + "; ");
                
                 r["SecondWeight"] = Functions.getData("select round(SecondWeight,2) from tblticket  where idtblTicket=" + ticket + "; ");
                 r["NetWeight"] = Functions.getData(@"select if (FirstWeight > SecondWeight , 
                         round(FirstWeight - SecondWeight,2) , 
                         round(SecondWeight - FirstWeight,2))  
                         as netweight 
                         from tblticket  where idtblTicket=" + ticket + "; ");

                 r["FirstWeightCreatedDateTime"] = Functions.tickteInfo("FirstWeightCreatedDateTime", ticket);
                 r["SecondWeightCreatedDateTime"] = Functions.tickteInfo("SecondWeightCreatedDateTime", ticket);
                 r["SecondWeightCreatedBy"] = Functions.getData(@"select tblUserName  
                         from tbluser where idtblUser=" + Functions.tickteInfo("SecondWeightCreatedBy", ticket));
                 r["User"] = LoginInfo.UserName;
                 r["noofbags"] = Functions.tickteInfo("NoOfBags", ticket);
                 r["avgweight"] = Functions.tickteInfo("avgweight", ticket);
                 r["noofcopies"] = Functions.getData("select noofcopies from tblticket  where idtblTicket=" + ticket);

                 r["remark"] = Functions.tickteInfo("remark", ticket);
                 r["product"] = Functions.tickteInfo("product", ticket);

                 t.Rows.Add(r);

             /*      ReportDocument cryRpt = new ReportDocument();
                   cryRpt.Load(System.Windows.Forms.Application.StartupPath + "\\ticket2.rpt");
                   cryRpt.SetDataSource(ds.Tables[1]);
                   cryRpt.PrintToPrinter(1, false, 0, 0);
                   //   }
                   Functions.con.Close();*/

                ReportDocument cryRpt = new ReportDocument();
                cryRpt.Load(System.Windows.Forms.Application.StartupPath + "\\Reports\\crRptVNR.rpt");
                cryRpt.SetDataSource(ds.Tables[1]);
                //cryRpt.PrintToPrinter(1, false, 0, 0);
               // ReportViewer rpt = new ReportViewer();
                this.crystalReportViewer1.ReportSource = cryRpt;
                this.crystalReportViewer1.Refresh();
                //rpt.Visible = true;

            }





        }
    }
}
