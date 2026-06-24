using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using System.IO.Ports;
using System.Threading;
using System.IO;
using System.Net;
using System.Net.Sockets;
using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.Shared;
using Timer = System.Windows.Forms.Timer;
using System.Linq;
using System.Web.UI.WebControls;
using System.Drawing;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Weighbridge_V._1._0
{
    public partial class frmHome : MetroFramework.Forms.MetroForm
    {
       
        int wbemty = 0;
        private MySqlDataAdapter mySqlDataAdapter;
        String txtRcveData;
        decimal recvVal;
        string Weight = "0.00";
        decimal ConvertionFactor;
        Boolean firstWeight = true;
        String sql;
        Boolean master;
        String lorry;
        String ticket;
        String cardNo;

        public SerialPort port1;
        public String[] port;
        public String mode = "View";

        public string vehicleNo;

        Boolean zeroWt;




        public frmHome()
        {
            
            InitializeComponent();
            Functions.FillComboBox("SELECT companyName  FROM tblcompany", cmbCompany);
            Functions.FillComboBox("SELECT companyName  FROM tblcompany", cmbToCompany);
            Functions.FillComboBox("SELECT tblProductName FROM tblproduct order by tblProductName", cmbProduct);
            Functions.FillComboBox("SELECT tblWbName FROM tblwb", cmbWb);
            //Functions.FillComboBox("select tblsuppliername FROM tblsupplier order by tblsuppliername", cmbSupplier);
            Functions.FillComboBox("select distinct tblsuppliername as supplier FROM tblsupplier union all select distinct supplier FROM tblticket", cmbSupplier);
            Functions.FillComboBox("SELECT value1 FROM tblAdditional WHERE type='producttype'", cmbProductType);
            Functions.FillComboBox("SELECT value1 FROM tblAdditional WHERE type='producttype'", cmbDfltProdtyp);
            Functions.FillComboBox("SELECT value1 FROM tblAdditional WHERE type='trans'", cmbDflttrans);
            Functions.FillComboBox("SELECT value1 FROM tblAdditional WHERE type='trans'", cmbPathTrn);
            Functions.FillComboBox("SELECT companyName FROM tblcompany", cmbPathCom);
            Functions.FillComboBox("SELECT tblWbName FROM tblwb", cmbPathWb1);
            Functions.FillComboBox("SELECT tblWbName FROM tblwb", cmbPathWb2);
            Functions.FillComboBox("SELECT value1 FROM tblAdditional WHERE type='producttype'", cmbPathPrTyp);
            //Functions.FillComboBox("SELECT name FROM tbllocation order by name", cmbLocation);
            Functions.FillComboBox("select distinct name as location FROM tbllocation union all select distinct location FROM tblticket", cmbLocation);
            Functions.FillComboBox("SELECT distinct process FROM tblfilepath WHERE company ='"+ cmbCompany.Text+"'", cmbTrans);
            //fillAdditional("producttype");
            //cmbDfltProdtyp.Text = Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='prodtype'");
            
            port = SerialPort.GetPortNames();
            cmbPort.Items.AddRange(port);
            // cmbPort.SelectedIndex = 0;
          
           
        }
        private void frmHome_Load(object sender, EventArgs e)
        {

            txtFirstWeight.ForeColor = Color.Red;

            // metroLabel2.BackColor = System.Drawing.Color.Transparent;
            // metroLabel21.Visible = false;
            dataGridView1.Visible = false;
            metroGrid1.Visible = true;
            metroGrid4.ReadOnly = true;
            metroGrid5.ReadOnly = true;
            /*pravin*/ // txtFirstWeight.Enabled = false;
            /*pravin*/ //  txtSecondWeight.Enabled = false;
            /*pravin*/ // txtNetWeight.Enabled = false;

            /*pravin*/
            txtFirstWeight.ReadOnly = true;           
            txtFirstWeight.ForeColor = Color.Red;
            txtSecondWeight.ReadOnly = true;
            txtSecondWeight.ForeColor = Color.Red;
            txtNetWeight.ReadOnly = true;
            txtNetWeight.ForeColor = Color.Red;/*pravin*/





            this.TopMost = false;
            // this.txtEntrycard.Focus();
            this.txtEntrycard.Enabled = false;
            this.txtLorryNo.Enabled = false;
            this.txtLorryNo.CharacterCasing = CharacterCasing.Upper;
            this.txtErpRef.CharacterCasing = CharacterCasing.Upper;
            tbcMain.SelectedTab = tpgWeighbridge;
            this.lblUser.Text = LoginInfo.UserName;
            this.lblUser.Text += "   " + DateTime.Now.ToString();
            //this.cmbTrans.SelectedIndex = 0;
            metroPanel3.Visible = false;
            cmbToCompany.SelectedIndex = 1;
            /* if (cmbProcess.Text == "RMC")
             { label16.Visible = true; }*/



            // ? :
            if(Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='Theame'") == "Dark")
            { 
                metroStyleManager1.Theme = MetroFramework.MetroThemeStyle.Dark; 
            }
            else
            {
                metroStyleManager1.Theme = MetroFramework.MetroThemeStyle.Light;
            }

            visbleIcon();
            disableIcon();
            initilizeWeighbridgeTab();
            loadDefaults();

            //txtEntrycard.Enabled = true;
            //txtLorryNo.Enabled = true;

            Timer tmr = new Timer();
            tmr.Interval = 1000;
            tmr.Tick += new EventHandler(tmr_Tick);
            tmr.Start();

       

        }

        private void tmr_Tick(object sender, EventArgs e)
        {
            
           
           lblLocalTime.Text = DateTime.Now.ToString("HH:mm:ss    ddd, dd/MMM/yyyy");
            string continuousReading = null;
            label3.Text = ipGetWt().ToString();
                continuousReading = Functions.readXML(System.Windows.Forms.Application.StartupPath + "\\wbconfig.xml", "WB", "ContinuousReading");

              if (continuousReading == "True")
               {
                   label3.Text = ipGetWt().ToString();
               }

          
           

        }

        


        private void frmHome_FormClosed(object sender, FormClosedEventArgs e)
        {
            List<Form> openForms = new List<Form>();

            foreach (Form f in Application.OpenForms)
                openForms.Add(f);

            foreach (Form f in openForms)
            {
                if (f.Name != "Menu")
                    f.Close();
            }
        }
        private void tbcMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tbcMain.SelectedTab == tpgWeighbridge)
            {
                initilizeWeighbridgeTab();
                loadDefaults();
            }
            if (tbcMain.SelectedTab == tbpMaster)
            {
                viewTbpMaster();
            }
            if (tbcMain.SelectedTab == tbpSetting)
            {
               // tbcSettings.SelectedTab = tbpDefault;
                enableIcon("tblsettings");
                loadDefaults();
                viewTbpSetting();
                tbcSettings_SelectedIndexChanged(sender, e);
            }
            visbleIcon();
        }
       
        private void fillAdditional(String typ)
        {
            DataSet dsAdditional = new DataSet();
            if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
            mySqlDataAdapter = new MySqlDataAdapter("SELECT value1 FROM tblAdditional WHERE type= '" + typ + "'", Functions.con);
            Functions.con.Close();
            mySqlDataAdapter.Fill(dsAdditional);
            cmbProductType.DataSource = dsAdditional.Tables[0];
            cmbProductType.DisplayMember = "value1";
        }
        private void fillGridData()
        {
            this.dataGridView1.DataSource = null;
            dataSet1.Clear();
            dataGridView1.AutoGenerateColumns = true;
            if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
            mySqlDataAdapter = new MySqlDataAdapter("SELECT * FROM tblfirstweight", Functions.con);
            mySqlDataAdapter.Fill(dataSet1);
            dataGridView1.DataSource = dataSet1.Tables[0];
            this.dataGridView1.Refresh();
            dataGridView1.Columns[0].Visible = false;
            /*
            dataGridView1.Columns[1].HeaderText = "Vehicle No";
            dataGridView1.Columns[1].DataPropertyName = "VehicleNo";
            dataGridView1.Columns[2].HeaderText = "First Weight";
            dataGridView1.Columns[2].DataPropertyName = "FirstWeight";
            dataGridView1.Columns[3].HeaderText = "Product";
            dataGridView1.Columns[3].DataPropertyName = "Product";
            */

            Functions.con.Close();
        }
        public void fillGrid(MetroFramework.Controls.MetroGrid mg, DataSet ds, string sql)
        {
            mg.DataSource = null;
            ds.Clear();
            mg.AutoGenerateColumns = true;
            if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
            mySqlDataAdapter = new MySqlDataAdapter(sql, Functions.con);
            mySqlDataAdapter.Fill(ds);
            mg.DataSource = ds.Tables[0];
            mg.Refresh();
            // mg.Columns[0].Visible = false;
            Functions.con.Close();
        }

        private void cmbCompany_DropDown(object sender, EventArgs e)
        {
            Functions.FillComboBox("select companyName  FROM tblcompany", cmbCompany);
        }
        private void cmbProduct_DropDown(object sender, EventArgs e)
        {
            Functions.FillComboBox("SELECT tblProductName FROM tblproduct", cmbProduct);
        }
        private void cmbSupplier_DropDown(object sender, EventArgs e)
        {

            Functions.FillComboBox("select distinct tblsuppliername as supplier FROM tblsupplier union all select distinct supplier FROM tblticket", cmbSupplier);


            /*            if (cmbTrans.Text == "Sales")
                        {
                            Functions.FillComboBox("select tblcustomername FROM tblcustomer", cmbSupplier);
                        }
                        else
                        {
                            Functions.FillComboBox("select tblsuppliername FROM tblsupplier", cmbSupplier);
                        }*/


        }
        private void cmbSupplier_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbTrans.Text == "Sales")
            {

            }
            if (cmbTrans.Text == "Despatch")
            {
                //cmbLocation.Text = Functions.getData(@"select tblCustomerLocation from tblsupplier WHERE tblcustomer='" + cmbSupplier.Text + " ';");
            }
            else 
            {
               /* cmbProduct.Text = "";
                if (!string.IsNullOrEmpty(cmbSupplier.Text))
                {
                    Functions.selData(@"select tblproductname from tblproduct p 
                join (select * from tblsupply 
                where supplier =(
                SELECT idtblsupplier FROM tblsupplier WHERE tblSupplierName='" + cmbSupplier.Text +
                    @"')) s on s.product = p.idtblproduct;", setSupply);
                }
               */
            }
            // select tblproductname from tblproduct

            //Functions.FillComboBox(@"select tblSupplierLocation from tblsupplier WHERE tblSupplierName='" + cmbSupplier.Text + " ';", cmbLocation);
            //Functions.FillComboBox(@"SELECT tblSupplierLocation FROM tblsupplier;", cmbLocation);
            
        }
        
        private void setSupply()
        {
            cmbProduct.Text = Functions.reader[0].ToString();
        }
        private void setLocation()
        {
            cmbLocation.Text = Functions.reader[0].ToString();
        }
        public string readData()
        {
            try
            {
                txtRcveData = null;
                ConvertionFactor = Convert.ToDecimal(txtConversionFactor.Text);

                getWeight();

                recvVal = Decimal.Parse(txtRcveData);
                
                try
                {
                    Weight = (recvVal / ConvertionFactor).ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("##ERR1"+ex.ToString());
                }

            }
            catch (ArgumentOutOfRangeException outOfRange)
            {
                MessageBox.Show("Please check the connection. " + outOfRange.ToString());
                Weight = "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("##ERR2" + ex.ToString());
                Weight = "0";
            }
            return Weight;
            
        }

        private void port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
           
        }
        private void read_Data(String port)
        {

            port1 = new SerialPort(port, 9600, Parity.None, 8, StopBits.One);
            port1.DataReceived += new SerialDataReceivedEventHandler(port_DataReceived);
            port1.Open();
            if (port1.IsOpen)
            {
                txtFirstWeight.Text = txtFirstWeight.Text + port1.ReadExisting();
              //  MessageBox.Show(txtFirstWeight.Text);
            }

            port1.Close();

        }

        private void getWeight()
        {

            String ipadd;
            String port;
            if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
            ipadd = new MySqlCommand("select tblWbIP from tblWb where tblWbName='" + cmbWb.Text + "';", Functions.con).ExecuteScalar().ToString();
            port = new MySqlCommand("select tblWbPort from tblWb where tblWbName='" + cmbWb.Text + "';", Functions.con).ExecuteScalar().ToString();
            Functions.con.Close();
            // txtRcveData = "100";
            //if (string.IsNullOrEmpty(ipadd))
            
         //*   txtFirstWeight.Text = null;
            if (string.IsNullOrEmpty(ipadd))
            {
                txtFirstWeight.Text = null;
                try
                {
                    String txtConvert = "1000";
               

                    while (true)
                    {
                        read_Data(port);
                        if (!string.IsNullOrEmpty(txtFirstWeight.Text)) { break; }
                    }

                    recvVal = Decimal.Parse(txtFirstWeight.Text.Substring(2, 8));
                    txtFirstWeight.Text = recvVal.ToString();


                    try
                    {
                        txtFirstWeight.Text = (recvVal / Decimal.Parse(txtConvert)).ToString();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.ToString()); 
                    }

                }
                catch (ArgumentOutOfRangeException outOfRange)
                {
                    MessageBox.Show("Please check the connection.  " + outOfRange.ToString());
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }


            }

            else
            {
                
                IPAddress ipAddress = IPAddress.Parse(ipadd);
                Int32 portno = Int32.Parse(port);                

                IPEndPoint localEndPoint = new IPEndPoint(ipAddress, portno);
                Socket listener = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                listener.Connect(localEndPoint);

                StringBuilder sbContent = new StringBuilder();
                byte[] data = new byte[1024];
                int numBytes;

                while ((numBytes = listener.Receive(data)) > 0)

                {
                    sbContent.Append(Encoding.UTF8.GetString(data));
                    String val = sbContent.ToString();

                    if (val.Trim().Substring(0, 1) == "S")
                    {
                        txtRcveData = val.Trim().Substring(1, 15).Trim();
                        txtRcveData = txtRcveData.Replace(Functions.WBsurfix.Replace("\r\n", ""), "");
                        txtRcveData = System.Text.RegularExpressions.Regex.Replace(txtRcveData, "[A-Za-z]", "");

                        listener.Disconnect(true);

                        if (Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='WBWeight'") == "Auto")
                        {
                            zeroWt = false;
                            txtEntrycard.Enabled = false;
                            txtLorryNo.Enabled = false;
                        }

                        break;
                    }
                   
                        if (Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='WBWeight'") == "Auto")
                        {
                            zeroWt = false;
                            txtEntrycard.Enabled = false;
                            txtLorryNo.Enabled = false;
                        }

                    

                }
            }


        }


        private string ipGetWt()
        {
            String wt=null;
            String ipadd;
            String port;
            if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
            ipadd = new MySqlCommand("select tblWbIP from tblWb where tblWbName='" + cmbWb.Text + "';", Functions.con).ExecuteScalar().ToString();
            port = new MySqlCommand("select tblWbPort from tblWb where tblWbName='" + cmbWb.Text + "';", Functions.con).ExecuteScalar().ToString();
            Functions.con.Close();

            IPAddress ipAddress = IPAddress.Parse(ipadd);
                Int32 portno = Int32.Parse(port);                

                IPEndPoint localEndPoint = new IPEndPoint(ipAddress, portno);
                Socket listener = new Socket(ipAddress.AddressFamily, SocketType.Stream, ProtocolType.Tcp);
                listener.Connect(localEndPoint);

                StringBuilder sbContent = new StringBuilder();
                byte[] data = new byte[1024];
                int numBytes;

            while ((numBytes = listener.Receive(data)) > 0)

            {
                sbContent.Append(Encoding.UTF8.GetString(data));
                String val = sbContent.ToString();

                //if (val.Trim().Substring(0, 1)=="S")
                {
                    txtRcveData = val.Trim().Substring(1, 15).Trim();
                    txtRcveData = txtRcveData.Replace(Functions.WBsurfix.Replace("\r\n", ""), "");
                    txtRcveData = System.Text.RegularExpressions.Regex.Replace(txtRcveData, "[A-Za-z]", "");
                    wt = txtRcveData;
                    listener.Disconnect(true);
                    break;
                }

            }

            return wt;
        }


        private void writeFile()
        {
            try
            {
                String path1, path2, fullPath, fullPath2, wbData, prefix, surfix;
                Boolean isencrypt;

                wbData = null;

                path1 = Functions.getData(
                    @"select path1 from tblfilepath where company='" + cmbCompany.Text +
                    "' and process='" + cmbTrans.Text + "'");
                path2 = Functions.getData(
                    @"select path2 from tblfilepath where company='" + cmbCompany.Text +
                    "' and process='" + cmbTrans.Text + "'");
                prefix = Functions.getData(
                    @"select fileprefix from tblfilepath where company='" + cmbCompany.Text +
                    "' and process='" + cmbTrans.Text + "'");
                surfix = Functions.getData(
                  @"select filesurfix from tblfilepath where company='" + cmbCompany.Text +
                  "' and process='" + cmbTrans.Text + "'");


                isencrypt = Functions.getData(
                    @"select fileencrypt from tblfilepath where company='" + cmbCompany.Text +
                    "' and process='" + cmbTrans.Text + "'") == "True" ? true : false;


                fullPath = null;
                fullPath2 = null;

                if (Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='FileName'") == "VehicleNo")
                {
                    fullPath = (path1 + prefix + txtLorryNo.Text.Replace("-", "")).Replace(" ", "")+ surfix;
                    fullPath2 = (path2 + prefix + txtLorryNo.Text.Replace("-", "")).Replace(" ", "") + surfix;
                }
                else if (Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='FileName'") == "TicketNo")
                {
                    fullPath = path1 + prefix + Functions.getData("select idtblTicket from tblticket order by idtblTicket desc limit 1") + surfix;
                    fullPath2 = path2 + prefix + Functions.getData("select idtblTicket from tblticket order by idtblTicket desc limit 1") + surfix;
                }



            //MessageBox.Show(fullPath);

                switch (cmbTrans.Text)
                {
                    case "Sales":
                        wbData = salesFile();
                        break;
                    case "Purchasing":
                        wbData = purchasingFile();
                        break;
                    case "Consignment":
                        wbData = consignmentFile();
                        break;
                    case "Internal Handling":
                        wbData = internalFile();
                        break;

                    default: wbData = salesFile();
                        break;

                }


                if (isencrypt)
                {
                    byte[] ba = Encoding.Default.GetBytes(wbData);
                    var hexString = BitConverter.ToString(ba);
                    wbData = hexString.ToString();
                }

                using (StreamWriter writer = new StreamWriter(fullPath))
                {
                    writer.WriteLine(wbData);
                }
                using (StreamWriter writer = new StreamWriter(fullPath2))
                {
                    writer.WriteLine(wbData);
                }

                MessageBox.Show("File export successfully. Ticket No: " + Functions.tickteInfo("idtblticket"));
            }
            catch (Exception ex)
            { 
                MessageBox.Show("Please check output file configurations."); 
            }
            
        }
        private string salesFile()
        {
            ///txtOutFile1.Text = @"Weighbridge Ticket No#Company#Lorry Number###First Extraction Date Time#First Wight#Second Extraction Date Time#Second Weight#Net Weight# Product Type";

            var outputFields = new List<string>();
            outputFields.Insert(0, Functions.tickteInfo("idtblticket"));
            outputFields.Insert(1, Functions.tickteInfo("company"));
            outputFields.Insert(2, Functions.tickteInfo("LorryNo "));
            outputFields.Insert(3, "");
            outputFields.Insert(4, "");
            //MessageBox.Show(DateTime.Parse(Functions.tickteInfo("FirstWeightCreatedDateTime")).ToString("dd/MM/yyyy HH:mm:ss"));
            outputFields.Insert(5, DateTime.Parse(Functions.tickteInfo("FirstWeightCreatedDateTime")).ToString("dd/MM/yyyy HH:mm:ss"));
            outputFields.Insert(6, Functions.tickteInfo("FirstWeight"));
            outputFields.Insert(7, DateTime.Parse(Functions.tickteInfo("SecondWeightCreatedDateTime")).ToString("dd/MM/yyyy HH:mm:ss"));
            outputFields.Insert(8, Functions.tickteInfo("SecondWeight"));
           
            Decimal netweight = Decimal.Parse(Functions.tickteInfo("SecondWeight")) - Decimal.Parse(Functions.tickteInfo("FirstWeight"));
            outputFields.Insert(9, netweight.ToString());

            if (cmbProductType.Text == "Bulk")
            {
                netweight /= 1000;
                outputFields.Insert(10, netweight.ToString());
            }
            else
            {
                outputFields.Insert(10, Functions.tickteInfo("noofbags"));
            }
            
            outputFields.Insert(11, Functions.tickteInfo("avgweight"));
            outputFields.Insert(12, cmbProductType.Text);

            String Data = string.Join(",", outputFields.ToArray());
            return Data;
        }
        private string purchasingFile()
        {
            ///txtOutFile1.Text = @"PO Number,Weighbridge Ticket No,Lorry Number,Product,First Extraction Date,Time,First Wight,Second Extraction Date,Time,Second Weight,Net Weight, Adjusted Weight,Moisture Factor,Driver Name,";      

            var outputFields = new List<string>();
            outputFields.Insert(0, Functions.tickteInfo("pono"));
            outputFields.Insert(1, Functions.tickteInfo("idtblticket"));
            outputFields.Insert(2, Functions.tickteInfo("LorryNo "));
            outputFields.Insert(3, Functions.tickteInfo("Product"));
            outputFields.Insert(4, DateTime.Parse(Functions.tickteInfo("FirstWeightCreatedDateTime")).ToString("dd/MM/yyyy"));
            outputFields.Insert(5, DateTime.Parse(Functions.tickteInfo("FirstWeightCreatedDateTime")).ToString("HH:mm"));
            outputFields.Insert(6, Functions.tickteInfo("FirstWeight"));
            outputFields.Insert(7, DateTime.Parse(Functions.tickteInfo("SecondWeightCreatedDateTime")).ToString("dd/MM/yyyy"));
            outputFields.Insert(8, DateTime.Parse(Functions.tickteInfo("SecondWeightCreatedDateTime")).ToString("HH:mm"));
            outputFields.Insert(9, Functions.tickteInfo("SecondWeight"));
            Decimal netweight = Decimal.Parse(Functions.tickteInfo("FirstWeight")) - Decimal.Parse(Functions.tickteInfo("SecondWeight"));
            outputFields.Insert(10, netweight.ToString("#.##"));
           // outputFields.Insert(10, Functions.tickteInfo("NetWeight"));
            outputFields.Insert(11, Functions.tickteInfo("AdjustedWeight"));
            outputFields.Insert(12, Functions.tickteInfo("MoistureFactor"));
            outputFields.Insert(13, Functions.tickteInfo("DriverName"));




            String Data = string.Join(",", outputFields.ToArray());
            return Data;
        }
        private string consignmentFile()
        {
            var outputFields = new List<string>();
            outputFields.Insert(0, Functions.tickteInfo("idtblticket"));
            outputFields.Insert(1, Functions.tickteInfo("company"));
            outputFields.Insert(2, Functions.tickteInfo("LorryNo "));
            outputFields.Insert(3, "");
            outputFields.Insert(4, "");
            outputFields.Insert(5, DateTime.Parse(Functions.tickteInfo("FirstWeightCreatedDateTime")).ToString("dd/MM/yyyy HH:mm:ss").Replace("-","/"));
            outputFields.Insert(6, Functions.tickteInfo("FirstWeight"));
            outputFields.Insert(7, DateTime.Parse(Functions.tickteInfo("SecondWeightCreatedDateTime")).ToString("dd/MM/yyyy HH:mm:ss").Replace("-", "/"));
            outputFields.Insert(8, Functions.tickteInfo("SecondWeight"));

            Decimal netweight = Decimal.Parse(Functions.tickteInfo("FirstWeight")) - Decimal.Parse(Functions.tickteInfo("SecondWeight"));
            netweight = netweight < 0 ? netweight * -1 : netweight;
            


            outputFields.Insert(9, netweight.ToString("#.##"));
            //outputFields.Insert(10, Functions.tickteInfo("Product"));

            if (cmbProductType.Text == "Bulk")
            {
                netweight /= 1000;
                outputFields.Insert(10, netweight.ToString());
            }
            else
            {
                outputFields.Insert(10, Functions.tickteInfo("noofbags"));
            }

            outputFields.Insert(11, Functions.tickteInfo("avgweight"));
            outputFields.Insert(12, cmbProductType.Text);

            String Data = string.Join(",", outputFields.ToArray());
            return Data;
        }
        private string internalFile()
        {
            var outputFields = new List<string>();
            outputFields.Insert(0, Functions.tickteInfo("idtblticket"));
            outputFields.Insert(1, Functions.tickteInfo("company"));
            outputFields.Insert(2, Functions.tickteInfo("LorryNo "));
            outputFields.Insert(3, "");
            outputFields.Insert(4, "");
            outputFields.Insert(5, DateTime.Parse(Functions.tickteInfo("FirstWeightCreatedDateTime")).ToString());
            outputFields.Insert(6, Functions.tickteInfo("FirstWeight"));
            outputFields.Insert(7, DateTime.Parse(Functions.tickteInfo("SecondWeightCreatedDateTime")).ToString());
            outputFields.Insert(8, Functions.tickteInfo("SecondWeight"));

            Decimal netweight = Decimal.Parse(Functions.tickteInfo("FirstWeight")) - Decimal.Parse(Functions.tickteInfo("SecondWeight"));
            netweight = netweight < 0 ? netweight * -1 : netweight;
            outputFields.Insert(9, netweight.ToString("#.##"));
            //outputFields.Insert(10, Functions.tickteInfo("Product"));
            outputFields.Insert(10, Functions.tickteInfo("noofbags"));
            outputFields.Insert(11, Functions.tickteInfo("avgweight"));
            outputFields.Insert(12, cmbProductType.Text);

            String Data = string.Join(",", outputFields.ToArray());
            return Data;
        }
        private void setProgress(decimal x)
        {


        }
        private void btnLoadWeightData_Click(object sender, EventArgs e)
        {
            readData();
        }

        // Remember the last entry card for which the user confirmed the tap-location prompt.
        // When the card changes, the prompt will be shown again.
    

        private string _lastProcessedCard = "";

        private bool _isProcessing = false;

        private void txtLorryNo_Leave(object sender, EventArgs e)
        {
            if (_isProcessing)
                return;

            if (string.IsNullOrEmpty(cmbWb.Text))
                return;

            if (string.IsNullOrEmpty(txtLorryNo.Text))
                return;

            try
            {
                _isProcessing = true;

                txtFirstWeight.ForeColor = Color.Red;

                refreshWB();
                CheckFirstWeight();

                string VMSLoca = TapLocation(cardNo);

                // =========================
                // FIRST WEIGHT FLOW
                // =========================
                if (firstWeight)
                {
                    string vmsLIDFW_result = GetLocationValue(Functions.vmsLIDFW);

                    if (VMSLoca != vmsLIDFW_result && !string.IsNullOrEmpty(txtEntrycard.Text))
                    {
                        var result = MessageBox.Show(
                            "Invalid Tap Location. Do you want to proceed!",
                            "Confirm",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning,
                            MessageBoxDefaultButton.Button2);

                        if (result == DialogResult.No)
                        {
                            ClearAllFields();
                            txtEntrycard.Focus();
                            return;
                        }
                    }

                    txtFirstWeight.Text = readData();
                   // txtFirstWeight.Text = System.IO.File.ReadAllText(
                   //    Application.StartupPath + "\\weight.txt").Trim();

                    if (!decimal.TryParse(txtFirstWeight.Text, out decimal firstWt))
                        txtFirstWeight.Text = "0.00";

                    txtFirstWeight.Focus();
                    editWB();
                }

                // =========================
                // SECOND WEIGHT FLOW
                // =========================
                else
                {
                    string vmsLIDSW_result = GetLocationValue(Functions.vmsLIDSW);

                    if (VMSLoca != vmsLIDSW_result && !string.IsNullOrEmpty(txtEntrycard.Text))
                    {
                        var result = MessageBox.Show(
                            "Invalid Tap Location. Do you want to proceed!",
                            "Confirm",
                            MessageBoxButtons.YesNo,
                            MessageBoxIcon.Warning,
                            MessageBoxDefaultButton.Button2);

                        if (result == DialogResult.No)
                        {
                            ClearSecondFields();
                            txtEntrycard.Focus();
                            return;
                        }
                    }

                    txtSecondWeight.Text = readData();
                    //txtSecondWeight.Text = System.IO.File.ReadAllText(
                    //    Application.StartupPath + "\\weight2.txt").Trim();

                    if (!decimal.TryParse(txtSecondWeight.Text, out decimal secondWt))
                        txtSecondWeight.Text = "0.00";

                    decimal firstWt = 0;
                    decimal secondWeight = 0;

                    decimal.TryParse(txtFirstWeight.Text, out firstWt);
                    decimal.TryParse(txtSecondWeight.Text, out secondWeight);

                    txtNetWeight.Text = Math.Abs(secondWeight - firstWt).ToString("0.00");

                    txtSecondWeight.Focus();
                    viewWB();
                }
            }
            finally
            {
                _isProcessing = false;
            }
        }
        private void ClearAllFields()
        {
            txtEntrycard.Text = "";
            txtLorryNo.Text = "";

            txtFirstWeight.Text = "0.00";
            txtSecondWeight.Text = "0.00";
            txtNetWeight.Text = "0.00";
        }

        private void ClearSecondFields()
        {
            txtEntrycard.Text = "";
            txtLorryNo.Text = "";
            txtFirstWeight.Text = "0.00";
            txtSecondWeight.Text = "0.00";
            txtNetWeight.Text = "0.00";
        }

        private void LoadFirstWeight()
        {
            string path = System.IO.Path.Combine(Application.StartupPath, "weight.txt");

            if (System.IO.File.Exists(path))
            {
                txtFirstWeight.Text = System.IO.File.ReadAllText(path).Trim();
            }
            else
            {
                txtFirstWeight.Text = "0.00";
            }

            if (!decimal.TryParse(txtFirstWeight.Text, out _))
            {
                txtFirstWeight.Text = "0.00";
            }
        }

        private void LoadSecondWeight()
        {
            string path = System.IO.Path.Combine(Application.StartupPath, "weight.txt");

            if (System.IO.File.Exists(path))
            {
                txtSecondWeight.Text = System.IO.File.ReadAllText(path).Trim();
            }
            else
            {
                txtSecondWeight.Text = "0.00";
            }

            if (!decimal.TryParse(txtSecondWeight.Text, out _))
            {
                txtSecondWeight.Text = "0.00";
            }
        }

        private void CalculateNetWeight()
        {
            decimal firstWt = 0;
            decimal secondWt = 0;

            decimal.TryParse(txtFirstWeight.Text, out firstWt);
            decimal.TryParse(txtSecondWeight.Text, out secondWt);

            txtNetWeight.Text = Math.Abs(secondWt - firstWt).ToString("0.00");
        }

        private void ResetAllState()
        {
            ClearAllFields();
            txtEntrycard.Focus();
        }
        private string GetLocationValue(string vmsValue)
        {
            string[] parts = vmsValue.Split('=');

            if (parts.Length > 1)
                return parts[1].Trim();

            string cleanString = vmsValue.Trim();

            if (!string.IsNullOrEmpty(cleanString))
                return cleanString;

            return "0";
        }

      
      
        private void txtLorryNo_Enter(object sender, EventArgs e)
        {
            //btnSave.Enabled = false;
        }

        private void editWB()
        {
            cmbTrans.Enabled = true;
            cmbWb.Enabled = true;
            cmbProductType.Enabled = true;
            cmbProduct.Enabled = true;
            cmbCompany.Enabled = true;
            cmbSupplier.Enabled = true;
            txtErpRef.Enabled = true;
        }
        private void viewWB()
        {
            cmbTrans.Enabled = false;
            // cmbWb.Enabled = false;
            //txtLorryNo.Enabled = false;
            /*pravin*/
            //txtFirstWeight.Enabled = false;
            /*pravin*/
            txtFirstWeight.ReadOnly = true;
            // txtNoOfBags.Enabled = false;
            // txtAvgWht.Enabled = false;
            cmbProductType.Enabled = false;
            //cmbProduct.Enabled = false;
           // cmbCompany.Enabled = false;
            cmbSupplier.Enabled = false;
            /*Pravin*/     // txtSecondWeight.Enabled = false;
            /*Pravin*/     txtSecondWeight.ReadOnly = true;
            /*Pravin*/     //     txtNetWeight.Enabled = false;
            /*Pravin */            txtNetWeight.ReadOnly = true;
            txtErpRef.Enabled = false;
        }
        private void CheckFirstWeight()
        {
            if (dataGridView1.Rows.Count == 0)
            { firstWeight = true; }

            else
            {

                for (int i = 1; i < (dataGridView1.Rows.Count + 1); i++)
                {
                    dataGridView1.Rows[i - 1].Selected = false;

                    if (txtLorryNo.Text == dataGridView1.Rows[i - 1].Cells["Vehicle No"].Value.ToString())

                    {
                        firstWeight = false;
                        txtFirstWeight.Text = dataGridView1.Rows[i - 1].Cells["Weight"].Value.ToString();



                 dataGridView1_CellClick(this, new DataGridViewCellEventArgs(1, i - 1));
                //  dataGridView1.Rows[i - 1].Cells["VehicleNo"].Style.BackColor = Color.BurlyWood;
                 dataGridView1.Rows[i - 1].Selected = true;
            }
                }
            }
        }
        private void updateFirstWeightData()
        {
            try
            {
                string sql = @"INSERT INTO tblfirstweight( process, Transaction, WB, VehicleNo, FirstWeight,                
                ProductType, Product, Company, Supplier, ERPRef, remark, tocompany, Date, User ,  location,
                contractor, transporter, remarks2 , docno) 
                VALUES (@process, @Transaction, @WB, @VehicleNo, @FirstWeight,               
                @ProductType, @Product, @Company, @Supplier, @ERPRef, @remark, @tocompany, @Date, @User , @location,
                @contractor, @transporter, @remarks2, @docno)";

                // NoOfBags, AvrgWeight,   @NoOfBags, @AvrgWeight, 
                MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
                if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
                cmd.Parameters.AddWithValue("@process", cmbProcess.Text);
                cmd.Parameters.AddWithValue("@Transaction", cmbTrans.Text);
                cmd.Parameters.AddWithValue("@WB", cmbWb.Text);
                cmd.Parameters.AddWithValue("@VehicleNo", txtLorryNo.Text);
                cmd.Parameters.AddWithValue("@FirstWeight", txtFirstWeight.Text);
              //  cmd.Parameters.AddWithValue("@NoOfBags", txtNoOfBags.Text);
              //  cmd.Parameters.AddWithValue("@AvrgWeight", txtAvgWht.Text);
                cmd.Parameters.AddWithValue("@ProductType", cmbProductType.Text);
                cmd.Parameters.AddWithValue("@Product", cmbProduct.Text);
                cmd.Parameters.AddWithValue("@Company", cmbCompany.Text);
                cmd.Parameters.AddWithValue("@Supplier", cmbSupplier.Text);
                cmd.Parameters.AddWithValue("@ERPRef", txtErpRef.Text);
                cmd.Parameters.AddWithValue("@remark", txtremark.Text);
                cmd.Parameters.AddWithValue("@tocompany", cmbToCompany.Text);
                //
                cmd.Parameters.AddWithValue("@Date", DateTime.Now);
                cmd.Parameters.AddWithValue("@User", LoginInfo.UserID);
                cmd.Parameters.AddWithValue("@location", cmbLocation.Text);
                //
                cmd.Parameters.AddWithValue("@contractor", comboBox1.Text);
                cmd.Parameters.AddWithValue("@transporter", comboBox2.Text);
                cmd.Parameters.AddWithValue("@remarks2", txtremark2.Text);
                cmd.Parameters.AddWithValue("@docno", txtdocno.Text);
                //
                cmd.ExecuteNonQuery();
                Functions.con.Close();

                if (Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='VMS'") == "Active")
                {
                    setVms(Functions.vmsIPFW);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Functions.con.Close();
            }

            
        }
        private void updateTicketData()
        {
            // MessageBox.Show(txtSecondWeight.Text);
            try
            {
                string sql = @"INSERT INTO tblticket( 
                                TicketNumber,Transaction,process,
                                Product,Company,LorryNo, 
                                ERPRef,
                                FirstWeight,FirstWeightCreatedBy,FirstWeightCreatedDateTime,
                                SecondWeight,SecondWeightCreatedBy,SecondWeightCreatedDateTime,
                                remark,tocompany , location, supplier,
                                contractor, transporter, remarks2, docno ) 
                                VALUES (
                                @TicketNumber,@Transaction,@process,
                                @Product,@Company,@LorryNo, 
                                @ERPRef,
                                @FirstWeight,@FirstWeightCreatedBy,@FirstWeightCreatedDateTime, 
                                @SecondWeight,@SecondWeightCreatedBy,@SecondWeightCreatedDateTime,
                                @remark,@tocompany,@location,@supplier,
                                @contractor, @transporter, @remarks2, @docno)";
                MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
                if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
                cmd.Parameters.AddWithValue("@TicketNumber", new MySqlCommand(
                        @"select ticketno from tblfilepath 
                        where company='" + cmbCompany.Text + "' and " +
                        "process='" + cmbTrans.Text + "'; "
                        , Functions.con).ExecuteScalar().ToString());
                cmd.Parameters.AddWithValue("@Transaction", cmbTrans.Text);
                cmd.Parameters.AddWithValue("@process", cmbProcess.Text);
                cmd.Parameters.AddWithValue("@Product", cmbProduct.Text);
                cmd.Parameters.AddWithValue("@Company", cmbCompany.Text);
                cmd.Parameters.AddWithValue("@LorryNo", txtLorryNo.Text);
                cmd.Parameters.AddWithValue("@ERPRef", txtErpRef.Text);
                cmd.Parameters.AddWithValue("@FirstWeight", txtFirstWeight.Text);
                cmd.Parameters.AddWithValue("@FirstWeightCreatedBy", new MySqlCommand(
                        @"select user from tblfirstweight where VehicleNo='" + txtLorryNo.Text + "'; "
                        , Functions.con).ExecuteScalar().ToString());
                cmd.Parameters.AddWithValue("@FirstWeightCreatedDateTime", DateTime.Parse(new MySqlCommand(
                        @"select Date from tblfirstweight where VehicleNo='" + txtLorryNo.Text + "'; "
                        , Functions.con).ExecuteScalar().ToString()));
                cmd.Parameters.AddWithValue("@SecondWeight", txtSecondWeight.Text);
                cmd.Parameters.AddWithValue("@SecondWeightCreatedDateTime", DateTime.Now);
                cmd.Parameters.AddWithValue("@SecondWeightCreatedBy", LoginInfo.UserID);
                cmd.Parameters.AddWithValue("@Remark", txtremark.Text);
                 cmd.Parameters.AddWithValue("@tocompany", cmbToCompany.Text);
                //
                cmd.Parameters.AddWithValue("@location", cmbLocation.Text);
                cmd.Parameters.AddWithValue("@supplier", cmbSupplier.Text);
                //
                cmd.Parameters.AddWithValue("@contractor", comboBox1.Text);
                cmd.Parameters.AddWithValue("@transporter", comboBox2.Text);
                cmd.Parameters.AddWithValue("@remarks2", txtremark2.Text);
                cmd.Parameters.AddWithValue("@docno", txtdocno.Text);
                //
                cmd.ExecuteNonQuery();

                sql = @"UPDATE tblfilepath set ticketno=ticketno+1 
                        where company='" + cmbCompany.Text + "' and " +
                        "process='" + cmbTrans.Text + "'; ";
                cmd = new MySqlCommand(sql, Functions.con);
                cmd.ExecuteNonQuery();
                /* ticketNo = new MySqlCommand(
                         @"select idtblticket from tblticket order by idtblticket desc limit 1;"
                         , con).ExecuteScalar().ToString();
                */
                Functions.con.Close();

                if (Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='VMS'") == "Active")
                {
                    setVms(Functions.vmsIPSW);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Functions.con.Close();
            }


        }
        private void deleteFirstWeightData(String lorry)
        {
            try
            {
                string sql = "DELETE FROM tblfirstweight WHERE VehicleNo = @VehicleNo";
                MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
                if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }

                cmd.Parameters.AddWithValue("@VehicleNo", lorry);

                cmd.ExecuteNonQuery();
                Functions.con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Functions.con.Close();
            }

        }
        private void deleteSecondWeightData(String ticket)
        {
            try
            {
                string sql = @"Update tblticket SET 
                    active=0, 
                    canceledby=@CanceleddBy,
                    CanceledDateTime=@CanceledDateTime 
                    WHERE idtblTicket = @Ticket";

                MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
                if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }

                cmd.Parameters.AddWithValue("@Ticket", ticket);
                cmd.Parameters.AddWithValue("@CanceledDateTime", DateTime.Now);
                cmd.Parameters.AddWithValue("@CanceleddBy", LoginInfo.UserID);

                cmd.ExecuteNonQuery();
                Functions.con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
                Functions.con.Close();
            }

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
           // initilizeWeighbridgeTab();
            if (e.RowIndex >= 0)
            {

                DataGridViewRow row = this.dataGridView1.Rows[e.RowIndex];
                /*     cmbCompany.Text = row.Cells["Company"].Value.ToString();
                     cmbTrans.Text = row.Cells["Transaction"].Value.ToString();
                     //cmbWb.Text = row.Cells["WB"].Value.ToString();
                     lorry     = row.Cells["Vehicle No"].Value.ToString();
                     txtFirstWeight.Text = row.Cells["Weight"].Value.ToString();
                     cmbProductType.Text = row.Cells["ProductType"].Value.ToString();                

                     cmbSupplier.Text = row.Cells["Customer/Supplier"].Value.ToString();
                     cmbProduct.Text = row.Cells["Product"].Value.ToString();
                     txtErpRef.Text = row.Cells["ERP Ref."].Value.ToString();
                     txtremark.Text = row.Cells["remark"].Value.ToString();
                     txtremark2.Text = row.Cells["remark2"].Value.ToString();
                     cmbLocation.Text= row.Cells["location"].Value.ToString();*/

                cmbCompany.Text = String.IsNullOrEmpty(Functions.getFirstwtdata("Company", txtLorryNo.Text)) ? cmbCompany.Text : Functions.getFirstwtdata("Company", txtLorryNo.Text); 
                cmbTrans.Text = String.IsNullOrEmpty( Functions.getFirstwtdata("Transaction", txtLorryNo.Text)) ? cmbTrans.Text : Functions.getFirstwtdata("Transaction", txtLorryNo.Text) ;
                lorry = String.IsNullOrEmpty(Functions.getFirstwtdata("VehicleNo", txtLorryNo.Text)) ? lorry : Functions.getFirstwtdata("VehicleNo", txtLorryNo.Text);
                txtFirstWeight.Text = String.IsNullOrEmpty(Functions.getFirstwtdata("FirstWeight", txtLorryNo.Text)) ? txtFirstWeight.Text : Functions.getFirstwtdata("FirstWeight", txtLorryNo.Text);
                cmbProductType.Text = String.IsNullOrEmpty(Functions.getFirstwtdata("ProductType", txtLorryNo.Text)) ? cmbProductType.Text : Functions.getFirstwtdata("ProductType", txtLorryNo.Text);
                cmbSupplier.Text = String.IsNullOrEmpty(Functions.getFirstwtdata("Supplier", txtLorryNo.Text)) ? cmbSupplier.Text : Functions.getFirstwtdata("Supplier", txtLorryNo.Text);
                cmbProduct.Text = String.IsNullOrEmpty(Functions.getFirstwtdata("Product", txtLorryNo.Text)) ? cmbProduct.Text : Functions.getFirstwtdata("Product", txtLorryNo.Text) ;
                txtErpRef.Text = String.IsNullOrEmpty(Functions.getFirstwtdata("ERPRef", txtLorryNo.Text)) ? txtErpRef.Text : Functions.getFirstwtdata("ERPRef", txtLorryNo.Text) ;
                txtremark.Text = String.IsNullOrEmpty(Functions.getFirstwtdata("remark", txtLorryNo.Text)) ? txtremark.Text : Functions.getFirstwtdata("remark", txtLorryNo.Text);
                txtremark2.Text = String.IsNullOrEmpty(Functions.getFirstwtdata("remarks2", txtLorryNo.Text)) ? txtremark2.Text : Functions.getFirstwtdata("remarks2", txtLorryNo.Text);
                cmbLocation.Text = String.IsNullOrEmpty(Functions.getFirstwtdata("location", txtLorryNo.Text)) ? cmbLocation.Text : Functions.getFirstwtdata("location", txtLorryNo.Text);
                txtdocno.Text = String.IsNullOrEmpty(Functions.getFirstwtdata("docno", txtLorryNo.Text)) ? txtdocno.Text : Functions.getFirstwtdata("docno", txtLorryNo.Text);
                comboBox1.Text = String.IsNullOrEmpty(Functions.getFirstwtdata("Contractor", txtLorryNo.Text)) ? comboBox1.Text : Functions.getFirstwtdata("Contractor", txtLorryNo.Text);
                comboBox2.Text = String.IsNullOrEmpty(Functions.getFirstwtdata("Transpoter", txtLorryNo.Text)) ? comboBox2.Text : Functions.getFirstwtdata("Transpoter", txtLorryNo.Text);
                

                ticket = null;

                //getWB();
            }
        }

        private void metroGrid4_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            
            //try
            //{
            //    initilizeWeighbridgeTab();
            //    DataGridViewRow row = this.metroGrid4.Rows[e.RowIndex];
            //    txtLorryNo.Text = row.Cells["Vehicle No"].Value.ToString();
            //    // cmbCompany.Text = Functions.getData("select Company from tblfirstweight where VehicleNo='"+txtLorryNo.Text+"'");
            //    cmbCompany.Text = Functions.getFirstwtdata("Company", txtLorryNo.Text);
            //    cmbTrans.Text = Functions.getFirstwtdata("Transaction", txtLorryNo.Text); 
            //    cmbWb.Text = Functions.getFirstwtdata("WB", txtLorryNo.Text); 
            //    txtFirstWeight.Text = Functions.getFirstwtdata("FirstWeight", txtLorryNo.Text);
            //    cmbProductType.Text = Functions.getFirstwtdata("ProductType", txtLorryNo.Text);
            //    cmbSupplier.Text = Functions.getFirstwtdata("Supplier", txtLorryNo.Text); 
            //    cmbProduct.Text = Functions.getFirstwtdata("Product", txtLorryNo.Text);
            //    txtErpRef.Text = Functions.getFirstwtdata("ERPRef", txtLorryNo.Text); 
            //    txtremark.Text = Functions.getFirstwtdata("remark", txtLorryNo.Text);
            //    txtremark2.Text = Functions.getFirstwtdata("remarks2", txtLorryNo.Text);
            //    cmbLocation.Text = Functions.getFirstwtdata("location", txtLorryNo.Text);
            //    txtdocno.Text = Functions.getFirstwtdata("docno", txtLorryNo.Text);
            //}
            //catch (Exception ex)
            //{ 
            //}
        }

        private void metroGrid5_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //try
            //{
            //    initilizeWeighbridgeTab();
            //    DataGridViewRow row = this.metroGrid5.Rows[e.RowIndex];
            //    txtLorryNo.Text = row.Cells["Vehicle No"].Value.ToString();
            //    //cmbCompany.Text = Functions.getData("select Company from tblfirstweight where VehicleNo='" + txtLorryNo.Text + "'");
            //    cmbCompany.Text = Functions.getFirstwtdata("Company", txtLorryNo.Text);
            //    cmbTrans.Text = Functions.getFirstwtdata("Transaction", txtLorryNo.Text);
            //    cmbWb.Text = Functions.getFirstwtdata("WB", txtLorryNo.Text);
            //    txtFirstWeight.Text = Functions.getFirstwtdata("FirstWeight", txtLorryNo.Text);
            //    cmbProductType.Text = Functions.getFirstwtdata("ProductType", txtLorryNo.Text);
            //    cmbSupplier.Text = Functions.getFirstwtdata("Supplier", txtLorryNo.Text);
            //    cmbProduct.Text = Functions.getFirstwtdata("Product", txtLorryNo.Text);
            //    txtErpRef.Text = Functions.getFirstwtdata("ERPRef", txtLorryNo.Text);
            //    txtremark.Text = Functions.getFirstwtdata("remark", txtLorryNo.Text);
            //    txtremark2.Text = Functions.getFirstwtdata("remarks2", txtLorryNo.Text);
            //    cmbLocation.Text = Functions.getFirstwtdata("location", txtLorryNo.Text);
            //    txtdocno.Text = Functions.getFirstwtdata("docno", txtLorryNo.Text);
            //}
            //catch (Exception ex)
            //{
            //}
        }
        private void metroGrid6_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //try
            //{
            //    initilizeWeighbridgeTab();
            //    DataGridViewRow row = this.metroGrid6.Rows[e.RowIndex];
            //    txtLorryNo.Text = row.Cells["Vehicle No"].Value.ToString();
            //    // cmbCompany.Text = Functions.getData("select Company from tblfirstweight where VehicleNo='" + txtLorryNo.Text + "'");
            //    cmbCompany.Text = Functions.getFirstwtdata("Company", txtLorryNo.Text);
            //    cmbTrans.Text = Functions.getFirstwtdata("Transaction", txtLorryNo.Text);
            //    cmbWb.Text = Functions.getFirstwtdata("WB", txtLorryNo.Text);
            //    txtFirstWeight.Text = Functions.getFirstwtdata("FirstWeight", txtLorryNo.Text);
            //    cmbProductType.Text = Functions.getFirstwtdata("ProductType", txtLorryNo.Text);
            //    cmbSupplier.Text = Functions.getFirstwtdata("Supplier", txtLorryNo.Text);
            //    cmbProduct.Text = Functions.getFirstwtdata("Product", txtLorryNo.Text);
            //    txtErpRef.Text = Functions.getFirstwtdata("ERPRef", txtLorryNo.Text);
            //    txtremark.Text = Functions.getFirstwtdata("remark", txtLorryNo.Text);
            //    txtremark2.Text = Functions.getFirstwtdata("remarks2", txtLorryNo.Text);
            //    cmbLocation.Text = Functions.getFirstwtdata("location", txtLorryNo.Text);
            //    txtdocno.Text = Functions.getFirstwtdata("docno", txtLorryNo.Text);
            //}
            //catch (Exception ex)
            //{
            //}
        }
        private void metroGrid7_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //try
            //{
            //    initilizeWeighbridgeTab();
            //    DataGridViewRow row = this.metroGrid7.Rows[e.RowIndex];
            //    txtLorryNo.Text = row.Cells["Vehicle No"].Value.ToString();
            //    cmbCompany.Text = Functions.getFirstwtdata("Company", txtLorryNo.Text);
            //    cmbTrans.Text = Functions.getFirstwtdata("Transaction", txtLorryNo.Text);
            //    cmbWb.Text = Functions.getFirstwtdata("WB", txtLorryNo.Text);
            //    txtFirstWeight.Text = Functions.getFirstwtdata("FirstWeight", txtLorryNo.Text);
            //    cmbProductType.Text = Functions.getFirstwtdata("ProductType", txtLorryNo.Text);
            //    cmbSupplier.Text = Functions.getFirstwtdata("Supplier", txtLorryNo.Text);
            //    cmbProduct.Text = Functions.getFirstwtdata("Product", txtLorryNo.Text);
            //    txtErpRef.Text = Functions.getFirstwtdata("ERPRef", txtLorryNo.Text);
            //    txtremark.Text = Functions.getFirstwtdata("remark", txtLorryNo.Text);
            //    txtremark2.Text = Functions.getFirstwtdata("remarks2", txtLorryNo.Text);
            //    cmbLocation.Text = Functions.getFirstwtdata("location", txtLorryNo.Text);
            //    txtdocno.Text = Functions.getFirstwtdata("docno", txtLorryNo.Text);
            //}
            //catch (Exception ex)
            //{
            //}
        }

        private void metroGrid1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            txtFirstWeight.ReadOnly = true;
            txtSecondWeight.ReadOnly = true;
            txtNetWeight.ReadOnly = true;   
            DataGridViewRow row = this.metroGrid1.Rows[e.RowIndex];
            lorry = null;
            ticket = row.Cells["Ticket No"].Value.ToString();

            txtLorryNo.Text = Functions.tickteInfo("LorryNo",ticket);
            cmbCompany.Text = Functions.tickteInfo("Company", ticket);
            cmbTrans.Text = Functions.tickteInfo("Transaction", ticket);
            //cmbWb.Text = Functions.tickteInfo("WB", ticket);
            txtFirstWeight.Text = Functions.tickteInfo("FirstWeight", ticket);
            txtSecondWeight.Text = Functions.tickteInfo("SecondWeight", ticket);
            decimal netWt = Decimal.Parse(txtFirstWeight.Text) - Decimal.Parse(txtSecondWeight.Text);
            txtNetWeight.Text = (netWt>0) ? netWt.ToString() : (netWt*-1).ToString();

            //txtLorryNo.Text = String.IsNullOrEmpty(txtEntrycard.Text) ? null : getVehicleNo();
            cmbProductType.Text = Functions.tickteInfo("ProductType", ticket);
            cmbSupplier.Text = Functions.tickteInfo("Supplier", ticket);
            cmbProduct.Text = Functions.tickteInfo("Product", ticket);
            txtErpRef.Text = Functions.tickteInfo("ERPRef", ticket);
            txtremark.Text = Functions.tickteInfo("remark", ticket);
            txtremark2.Text = Functions.tickteInfo("remarks2", ticket);
            cmbLocation.Text = Functions.tickteInfo("location", ticket);
            txtdocno.Text = Functions.tickteInfo("docno", ticket);
            comboBox1.Text =  Functions.tickteInfo("Contractor", ticket);
            comboBox2.Text = Functions.tickteInfo("Transpoter", ticket);


        }
        private void initilizeWeighbridgeTab()
        {
            //cmbTrans.Text = null;
           // cmbWb.Text = null;
            cmbCompany.Text = null;
            cmbSupplier.Text = null;
            cmbProduct.Text = null;
            txtFirstWeight.Text = "0.00";
            txtErpRef.Text = null;
           txtremark.Text = null;
            txtremark2.Text = null;
            cmbLocation.Text = null;
            txtdocno.Text = null;
    

        }

        private void trvMasterData_AfterSelect(object sender, TreeViewEventArgs e)
        {
            master = true;
            cmbId.Text = "";
            clearMaster();
            disableIcon();
            metroPanel3.Visible = true;

            metroPanel1.Visible = true;

            txtLocation.Visible = false;
            lblLocation.Visible = false;

            if (trvMasterData.SelectedNode.Name == "trvNodeCustomers")
            {
                lblScreenName.Text = ": Customer";

                if (dataSetMaster.Tables.Count > 0) { dataSetMaster.Tables[0].Columns.Clear(); }
                dataGridViewMaster.AutoGenerateColumns = true;
                loadMaster();
                viewTbpMaster();
                enableIcon("tblcustomer");
            }

            if (trvMasterData.SelectedNode.Name == "trvNodeSuppliers")
            {
                lblScreenName.Text = ": Supplier";
                if (dataSetMaster.Tables.Count > 0) { dataSetMaster.Tables[0].Columns.Clear(); }
                dataGridViewMaster.AutoGenerateColumns = true;
                loadMaster();
                viewTbpMaster();
                enableIcon("tblsupplier");
                txtLocation.Visible = true;
                lblLocation.Visible = true;
            }

            if (trvMasterData.SelectedNode.Name == "trvNodeProducts")
            {
                lblScreenName.Text = ": Product";
                if (dataSetMaster.Tables.Count > 0) { dataSetMaster.Tables[0].Columns.Clear(); }
                dataGridViewMaster.AutoGenerateColumns = true;
                loadMaster();
                viewTbpMaster();
                enableIcon("tblproduct");
            }

            if (trvMasterData.SelectedNode.Name == "trvNodeDriver")
            {
                lblScreenName.Text = ": Driver";
                if (dataSetMaster.Tables.Count > 0) { dataSetMaster.Tables[0].Columns.Clear(); }
                dataGridViewMaster.AutoGenerateColumns = true;
                loadMaster();
                viewTbpMaster();
                enableIcon("tbldriver");
            }

            if (trvMasterData.SelectedNode.Name == "trvNodeWb")
            {
                lblScreenName.Text = ": Weight Bridge";
                if (dataSetMaster.Tables.Count > 0) { dataSetMaster.Tables[0].Columns.Clear(); }
                dataGridViewMaster.AutoGenerateColumns = true;
                loadMaster();
                viewTbpMaster();
                enableIcon("tblwb");
            }

            if (trvMasterData.SelectedNode.Name == "trvNodeUser")
            {
                // metroPanel1.Visible = false;
                dataGridViewMaster.Visible = false;
                lblScreenName.Visible = false;
                frmUser frmuser = new frmUser();
                frmuser.Show();
                frmuser.TopMost = true;
                this.TopMost = false;
                viewTbpMaster();
            }


        }
        private void cmbId_DropDown(object sender, EventArgs e)
        {

            if (master)
            {
                switch (trvMasterData.SelectedNode.Name)
                {
                    case "trvNodeCustomers":
                        Functions.FillComboBox("SELECT idtblcustomer FROM tblcustomer", cmbId);
                        break;
                    case "trvNodeSuppliers":
                        Functions.FillComboBox("SELECT idtblsupplier FROM tblsupplier", cmbId);
                        break;
                    case "trvNodeProducts":
                        Functions.FillComboBox("SELECT idtblproduct FROM tblproduct", cmbId);
                        break;
                    case "trvNodeDriver":
                        Functions.FillComboBox("SELECT idtbldriver FROM tbldriver", cmbId);
                        break;
                    case "trvNodeWb":
                        Functions.FillComboBox("SELECT idtblwb FROM tblwb", cmbId);
                        break;
                }
            }
            else
            {
            }
        }
        private void cmbId_Leave(object sender, EventArgs e)
        {
            clearMaster();
            fillMaster();
        }
        private void cmbId_SelectedIndexChanged(object sender, EventArgs e)
        {
            clearMaster();
            fillMaster();
        }
        private void setMaster()
        {

            try
            {

                switch (trvMasterData.SelectedNode.Name)

                {
                    case "trvNodeProducts":
                        txtName.Text = Functions.reader[1].ToString();
                        break;
                    case "trvNodeDriver":
                        txtName.Text = Functions.reader[1].ToString();
                        txtAdd1.Text = Functions.reader[2].ToString();
                        break;
                    case "trvNodeWb":
                        txtName.Text = Functions.reader[1].ToString();
                        txtAdd1.Text = Functions.reader[2].ToString();
                        txtAdd2.Text = Functions.reader[3].ToString();
                        break;
                    default:
                        txtName.Text = Functions.reader[1].ToString();
                        txtAdd1.Text = Functions.reader[2].ToString();
                        txtAdd2.Text = Functions.reader[3].ToString();
                        txtConPer.Text = Functions.reader[4].ToString();
                        txtConNo.Text = Functions.reader[5].ToString();
                        txtLocation.Text = Functions.reader[6].ToString();
                        break;

                }
            }
            catch (Exception e)
            {
                cmbId.Text = "";
                MessageBox.Show("2" + e.ToString());
            }
        }
        private void fillMaster()
        {
            if (String.IsNullOrEmpty(cmbId.Text))
            {
            }
            else
            {
                switch (trvMasterData.SelectedNode.Name)
                {
                    case "trvNodeCustomers":
                        Functions.selData(@"SELECT idtblcustomer as id, tblcustomerName  as name,
                                tblcustomerAddress01  as add1,tblcustomerAddress02  as add2,
                                tblcustomerContactPerson as conper,tblcustomerContactNumber  as conno      
                                FROM tblcustomer WHERE idtblcustomer = " + cmbId.Text, setMaster);
                        break;
                    case "trvNodeSuppliers":
                        Functions.selData(@"SELECT idtblsupplier as id, tblsupplierName  as name,
                                tblsupplierAddress01  as add1,tblsupplierAddress02  as add2,
                                tblsupplierContactPerson as conper,tblsupplierContactNumber  as conno,
                                tblSupplierLocation as location 
                                FROM tblsupplier WHERE idtblsupplier = " + cmbId.Text, setMaster);
                        break;
                    case "trvNodeProducts":
                        Functions.selData(@"SELECT idtblproduct as id, tblproductName  as name
                                FROM tblproduct WHERE idtblproduct = " + cmbId.Text, setMaster);
                        break;
                    case "trvNodeDriver":
                        Functions.selData(@"SELECT idtbldriver as id, tbldriverName  as name,
                                tblDriverNIC   as nic 
                                FROM tbldriver WHERE idtbldriver = " + cmbId.Text, setMaster);
                        break;
                    case "trvNodeWb":
                        Functions.selData(@"SELECT idtblWb as id, tblWbName  as name,
                                tblWbIP    as ip, tblWbPort  as port
                                FROM tblWb WHERE idtblWb = " + cmbId.Text, setMaster);
                        break;
                }
            }

        }
        private void delMaster(string sql)
        {
            MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
            if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
            cmd.ExecuteNonQuery();
            Functions.con.Close();
            cmbId.Text = "";

        }
        private void saveMaster(String qry)
        {
            try
            {

                MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
                if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
                cmd.Parameters.AddWithValue("@val2", txtName.Text);
                cmd.Parameters.AddWithValue("@val3", txtAdd1.Text);
                cmd.Parameters.AddWithValue("@val4", txtAdd2.Text);
                cmd.Parameters.AddWithValue("@val5", txtConPer.Text);
                cmd.Parameters.AddWithValue("@val6", txtConNo.Text);
                cmd.Parameters.AddWithValue("@val7", LoginInfo.UserID);
                cmd.Parameters.AddWithValue("@val8", txtLocation.Text);
                cmd.ExecuteNonQuery();
                Functions.con.Close();

            }
/*            catch (MySql.Data.MySqlClient.MySqlException e)
            {
                if (e.Number == 2601)
                {
                    MessageBox.Show(");
                }
            }*/
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }


        }
        private void clearMaster()
        {
            txtName.Text = "";
            txtAdd1.Text = "";
            txtAdd2.Text = "";
            txtConPer.Text = "";
            txtConNo.Text = "";
            cmbPort.Text = "";
            txtLocation.Text = "";
        }
        private void loadMaster()
        {
            dataGridViewMaster.Visible = false;
            lblScreenName.Visible = false;
            string sql;
            switch (trvMasterData.SelectedNode.Name)
            {

                case "trvNodeCustomers":
                    sql = @"SELECT c.idtblcustomer as 'ID', c.tblcustomerName as 'Name',
                                CONCAT (c.tblcustomerAddress01,' ',c.tblcustomerAddress02) as 'Address',
                                c.tblcustomerContactPerson as 'Contact Person',c.tblcustomerContactNumber as 'Contact No',
                                u.tblUserName  as 'Created By', c.tblcustomerCreatedDateTime  as 'Created Date',
                                u2.tblUserName   as 'Edited By', c.tblcustomerEditedDateTime  as 'Edited Date'
                                FROM tblcustomer c 
                                LEFT JOIN tbluser u ON c.tblcustomerCreatedBy=u.idtbluser
                                LEFT JOIN tbluser u2 ON c.tblcustomerEditedBy=u2.idtbluser"; 
                    loadMaster(sql);
                    break;
                case "trvNodeSuppliers":
                    sql = @"SELECT s.idtblsupplier as 'ID', s.tblsupplierName  as 'Name',
                                CONCAT (s.tblsupplierAddress01,' ',s.tblsupplierAddress02)  as 'Address',
                                s.tblsupplierContactPerson as 'Contact Person',s.tblsupplierContactNumber  as 'Contact No' , 
                                s.tblSupplierLocation as 'Location' , 
                                u.tblUserName as 'Created By', s.tblsupplierCreatedDateTime  as 'Created Date',
                                u2.tblUserName  as 'Edited By', s.tblsupplierEditedDateTime  as 'Edited Date'
                                FROM tblsupplier s
                                LEFT JOIN tbluser u ON s.tblsupplierCreatedBy=u.idtbluser
                                LEFT JOIN tbluser u2 ON s.tblsupplierEditedBy=u2.idtbluser";
                    loadMaster(sql);
                    break;
                case "trvNodeProducts":
                    sql = @"SELECT p.idtblproduct as 'ID', p.tblproductName  as 'Name' , p.tblProducterpcode  as 'ERP Code',
                                u.tblUserName as 'Created By', p.tblproductCreatedDateTime  as 'Created Date',
                                u2.tblUserName  as 'Edited By', p.tblproductEditedDateTime  as 'Edited Date'
                                FROM tblproduct p
                                LEFT JOIN tbluser u ON p.tblproductCreatedBy = u.idtbluser
                                LEFT JOIN tbluser u2 ON p.tblproductEditedBy = u2.idtbluser";
                    loadMaster(sql);
                    break;
                case "trvNodeDriver":
                    sql = @"SELECT d.idtbldriver as 'ID', d.tbldriverName  as 'Name',
                                d.tblDriverNIC   as 'NIC',
                                u.tblUserName as 'Created By', d.tbldriverCreatedDateTime  as 'Created Date',
                                u2.tblUserName  as 'Edited By', d.tbldriverEditedDateTime  as 'Edited Date'
                                FROM tbldriver d
                                LEFT JOIN tbluser u ON d.tbldriverCreatedBy = u.idtbluser
                                LEFT JOIN tbluser u2 ON d.tbldriverEditedBy = u2.idtbluser";
                    loadMaster(sql);
                    break;
                case "trvNodeWb":
                    sql = @"SELECT w.idtblWb  as 'ID', w.tblWbName   as 'Name',
                                w.tblWbIP    as 'IP Address', w.tblWbPort     as 'PORT', 
                                u.tblUserName  as 'Created By', w.tblWBCreatedDateTime   as 'Created Date',
                                u2.tblUserName   as 'Edited By', w.tblWBEditedDateTime  as 'Edited Date'
                                FROM tblwb w
                                LEFT JOIN tbluser u ON w.tblWBCreatedBy = u.idtbluser
                                LEFT JOIN tbluser u2 ON w.tblWBEditedBy = u2.idtbluser";
                    loadMaster(sql);
                    break;
            }

            viewMaster();

        }
        private void loadMaster(string sql)
        {
            if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
            dataSetMaster.Clear();
            mySqlDataAdapter = new MySqlDataAdapter(sql, Functions.con);
            mySqlDataAdapter.Fill(dataSetMaster);
            dataGridViewMaster.DataSource = dataSetMaster.Tables[0];
            dataGridViewMaster.Refresh();
            Functions.con.Close();
        }
        private void viewMaster()
        {
            metroPanel3.Visible = true;
            lblScreenName.Visible = true;
            dataGridViewMaster.Visible = true;
            txtAdd1.Visible = true;
            txtAdd2.Visible = true;
            txtConPer.Visible = true;
            txtConNo.Visible = true;
            lblMName.Visible = true;
            lblMConNo.Visible = true;
            lblMConPer.Visible = true;
            lblMAddress.Visible = false;
            lblMAddress2.Visible = false;
            lblMAddress.Text = "Address";
            cmbPort.Visible = false;

            switch (trvMasterData.SelectedNode.Name)

            {
                case "trvNodeCustomers":
                    lblMAddress.Visible = true;
                    break;
                case "trvNodeSuppliers":
                    lblMAddress.Visible = true;
                    break;
                case "trvNodeProducts":
                    //  txtAdd1.Visible = false;
                    txtAdd2.Visible = false;
                    txtConPer.Visible = false;
                    txtConNo.Visible = false;
                    lblMConPer.Visible = false;
                    lblMConNo.Visible = false;

                    lblMAddress.Visible = true;
                    lblMAddress.Text = "ERP Code";
                    break;
                case "trvNodeDriver":
                    txtAdd2.Visible = false;
                    txtConPer.Visible = false;
                    txtConNo.Visible = false;
                    lblMConPer.Visible = false;
                    lblMConNo.Visible = false;

                    lblMAddress.Visible = true;
                    lblMAddress.Text = "NIC";
                    // lblMAddress.Visible = true;
                    break;
                case "trvNodeWb":
                    txtConPer.Visible = false;
                    txtConNo.Visible = false;
                    lblMConPer.Visible = false;
                    lblMConNo.Visible = false;
                    lblMAddress.Visible = true;
                    lblMAddress2.Visible = true;
                    lblMAddress.Text = "IP Address";
                    cmbPort.Visible = true;
                    break;
            }

        }
        private void viewTbpMaster()
        {
            txtName.Enabled = false;
            txtAdd1.Enabled = false;
            txtAdd2.Enabled = false;
            txtConPer.Enabled = false;
            txtConNo.Enabled = false;
            cmbPort.Enabled = false;

            txtLocation.Enabled = false;
            lblLocation.Enabled = false;
        }
        private void editTbpMaster()
        {
            txtName.Enabled = true;
            txtAdd1.Enabled = true;
            txtAdd2.Enabled = true;
            txtConPer.Enabled = true;
            txtConNo.Enabled = true;
            cmbPort.Enabled = true;

            txtLocation.Enabled = true;
            lblLocation.Enabled = true;

        }

        private void visbleIcon()
        {

            if (tbcMain.SelectedTab == tpgWeighbridge)
            {
                lblScreenName.Visible = false;
                btnCopy.Visible = false;
                btnView.Visible = false;
                btnEdit.Visible = false;
                btnNew.Visible = false;
                cmbId.Visible = false;
                

                btnPrint.Visible = true;
                btnDelete.Visible = false;

                if (Functions.chkPermission(LoginInfo.UserID, "tblticket", "tblUserTableDelete"))
                {
                    btnDelete.Visible = true;
                }
                else
                {
                    btnDelete.Visible = false;
                }

            }
            if (tbcMain.SelectedTab == tbpMaster)
            {
                lblScreenName.Visible = false;

                btnCopy.Visible = true;
                btnView.Visible = true;
                btnEdit.Visible = true;
                btnNew.Visible = true;
                cmbId.Visible = true;

                btnPrint.Visible = false;
                btnDelete.Visible = false;
                /*
                btnCopy.Enabled = true;
                btnView.Enabled = true;
                btnNew.Enabled = true;
                cmbId.Enabled = true;
                */
            }
            if (tbcMain.SelectedTab == tbpSetting)
            {
                lblScreenName.Visible = false;
                btnCopy.Visible = true;
                btnView.Visible = true;
                btnEdit.Visible = true;
                btnNew.Visible = true;
                cmbId.Visible = true;

                btnPrint.Visible = false;
                btnDelete.Visible = false;
                /*
                btnCopy.Enabled = false;
                btnView.Enabled = false;
                btnNew.Enabled = false;
                cmbId.Enabled = false;
                */
            }
        }
        private void enableIcon(String db)
        {
            btnView.Enabled = true;
            btnNew.Enabled = Functions.chkPermission(LoginInfo.UserID, db, "tblUserTableNew");
            btnEdit.Enabled = Functions.chkPermission(LoginInfo.UserID, db, "tblUserTableEdit");
            cmbId.Enabled = Functions.chkPermission(LoginInfo.UserID, db, "tblUserTableEdit");
            btnCopy.Enabled = false;
        }
        private void disableIcon()
        {
            btnNew.Enabled = false;
            btnEdit.Enabled = false;
            btnCopy.Enabled = false;
            btnView.Enabled = false;
            cmbId.Enabled = false;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {


            //MessageBox.Show(DateTime.Parse(Functions.tickteInfo("FirstWeightCreatedDateTime")).ToString("dd/MM/yyyy HH:mm"));
            //MessageBox.Show(DateTime.Now.ToString());
            //MessageBox.Show(DateTime.UtcNow.AddMinutes(330).ToString("dd/MM/yyyy HH:mm:ss"));
            if (tbcMain.SelectedTab == tpgWeighbridge)
            {
                initilizeWeighbridgeTab();
                loadDefaults();
                editWB();
                cmbLocation.Text = "";
                cmbProduct.Text = "";
            }
            if (tbcMain.SelectedTab == tbpMaster)
            {
                cmbId.Text = "";
                clearMaster();
            }
            if (tbcMain.SelectedTab == tbpSetting)
            {
                clearSettings();
            }

        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            
            try
            {
                if (tbcMain.SelectedTab == tpgWeighbridge)                
                {
                    if (decimal.Parse(txtFirstWeight.Text) > 0)
                    {
                        //check mandatory 
                        if (
                            !string.IsNullOrEmpty(txtLorryNo.Text) &
                            txtLorryNo.Text.Length >= 7 &
                            !string.IsNullOrEmpty(cmbWb.Text) &
                            //!string.IsNullOrEmpty(cmbCompany.Text) &
                            !string.IsNullOrEmpty(cmbTrans.Text)
                            )

                        {
                            if (string.IsNullOrEmpty(txtErpRef.Text) & cmbProcess.Text == "RMC")
                            {
                                Functions.askmandatory();
                            }
                            else
                            {
                                CheckFirstWeight();
                                if (firstWeight)
                                {
                                    updateFirstWeightData();
                                    initilizeWeighbridgeTab();
                                    loadDefaults();
                                }
                                else
                                {

                                    if (decimal.Parse(txtSecondWeight.Text) > 0)
                                    {
                                        updateTicketData();
                                       // writeFile();
                                        deleteFirstWeightData(txtLorryNo.Text);
                                        Functions.FillComboBox("select distinct tblsuppliername as supplier FROM tblsupplier union all select distinct supplier FROM tblticket", cmbSupplier);
                                        Functions.FillComboBox("select distinct name as location FROM tbllocation union all select distinct location FROM tblticket", cmbLocation);
                                    }

                                    else
                                    {
                                        MessageBox.Show("Weight is zero. Cannot proceed.");
                                    }

                                    initilizeWeighbridgeTab();
                                    loadDefaults();
                                }
                            }
                        }

                        else
                        {
                            Functions.askmandatory();
                        }

                        if (Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='WBWeight'") == "Auto")
                        {
                            zeroWt = false;
                            txtEntrycard.Enabled = false;
                            txtLorryNo.Enabled = false;
                        }
                        //txtEntrycard.Enabled = true;
                        //txtLorryNo.Enabled = true;
                    }
                    else
                    {
                        MessageBox.Show("Weight is zero. Cannot proceed.");
                    }
                }
                if (tbcMain.SelectedTab == tbpMaster)
                {
                    if (String.IsNullOrEmpty(cmbId.Text))
                    {
                        if (string.IsNullOrEmpty(txtName.Text))
                        {
                            MessageBox.Show("Please check mandatory fields.");
                        }
                        else
                        {
                            switch (trvMasterData.SelectedNode.Name)

                            {
                                case "trvNodeCustomers":
                                    sql = @"INSERT INTO tblcustomer(
                            tblcustomerName,
                            tblcustomerAddress01, 
                            tblcustomerAddress02,
                            tblcustomerContactPerson,
                            tblcustomerContactNumber,
                            tblCustomerLocation,
                            tblcustomerCreatedBy,
                            tblcustomerCreatedDateTime,
                            tblcustomerEditedBy,
                            tblcustomerEditedDateTime
                    ) VALUES ( @val2, @val3, @val4, @val5, @val6, @val8, @val7, now(), @val7, now())";
                                    break;
                                case "trvNodeSuppliers":
                                    sql = @"INSERT INTO tblsupplier(
                            tblSupplierName,
                            tblSupplierAddress01, 
                            tblSupplierAddress02,
                            tblSupplierContactPerson,
                            tblSupplierContactNumber,
                            tblSupplierLocation,
                            tblSupplierCreatedBy,
                            tblSupplierCreatedDateTime,
                            tblSupplierEditedBy,
                            tblSupplierEditedDateTime
                    ) VALUES ( @val2, @val3, @val4, @val5, @val6, @val8, @val7, now(), @val7, now())";
                                    break;
                                case "trvNodeProducts":

                                    Functions.chkDuplicate("tblproduct", "tblproductname", txtName.Text, "Product Name alredy exist.");
                                    if (!Functions.duplicaterecord)
                                    {
                                        sql = @"INSERT INTO tblproduct(
                            tblProductName,tblProducterpcode,
                            tblProductCreatedBy,
                            tblProductCreatedDateTime,
                            tblProductEditedBy,
                            tblProductEditedDateTime
                    ) VALUES ( @val2, @val3, @val7, now(), @val7, now())";
                                    }
                                    break;
                                case "trvNodeDriver":
                                    sql = @"INSERT INTO tbldriver(
	                        tblDriverName, 
	                        tblDriverNIC, 
	                        tblDriverCreatedBy, 
	                        tblDriverCreatedDateTime, 
	                        tblDriverEditedBy, 
	                        tblDriverEditedDateTime
                    ) VALUES ( @val2, @val3,@val7, now(), @val7, now())";
                                    break;

                                case "trvNodeWb":
                                    sql = @"INSERT INTO tblwb(
	                        tblWbName, 
	                        tblWbIP, 
	                        tblWbPort, 
	                        tblWBCreatedBy, 
	                        tblWBCreatedDateTime, 
	                        tblWBEditedBy,
                            tblWBEditedDateTime
                    ) VALUES ( @val2, @val3,  @val4, @val7, now(), @val7, now())";
                                    break;
                            }
                        }
                    }
                    else
                    {
                        switch (trvMasterData.SelectedNode.Name)

                        {
                            case "trvNodeCustomers":
                                sql = @"UPDATE tblcustomer SET 
                            tblcustomerName         =   @val2, 
                            tblcustomerAddress01    =   @val3,
                            tblcustomerAddress02    =   @val4,
                            tblcustomerContactPerson=   @val5,
                            tblcustomerContactNumber=   @val6,
                            tblCustomerLocation     =   @val8,
                            tblcustomerEditedBy     =   @val7,
                            tblcustomerEditedDateTime=  now() 
                            WHERE idtblcustomer = " + cmbId.Text;
                                break;
                            case "trvNodeSuppliers":
                                sql = @"UPDATE tblsupplier SET 
                            tblSupplierName         =   @val2, 
                            tblSupplierAddress01    =   @val3,
                            tblSupplierAddress02    =   @val4,
                            tblSupplierContactPerson=   @val5,
                            tblSupplierContactNumber=   @val6,
                            tblSupplierLocation     =   @val8,
                            tblSupplierEditedBy     =   @val7,
                            tblSupplierEditedDateTime=  now() 
                            WHERE idtblsupplier = " + cmbId.Text;
                                break;
                            case "trvNodeProducts":
                                sql = @"UPDATE tblproduct SET
                            tblProductName              =  @val2,
                            tblProducterpcode           =  @val3,
                            tblProductEditedBy          =  @val7,
                            tblProductEditedDateTime    =  now() 
                            WHERE idtblproduct = " + cmbId.Text;
                                break;
                            case "trvNodeDriver":
                                sql = @"UPDATE tbldriver SET
	                        tblDriverName               =  @val2, 
	                        tblDriverNIC                =  @val3, 
	                        tblDriverEditedBy           =  @val7,
	                        tblDriverEditedDateTime     = now()
                            WHERE idtbldriver = " + cmbId.Text;
                                break;
                            case "trvNodeWb":
                                sql = @"UPDATE tblwb SET
	                        tblWbName                   =  @val2, 
	                        tblWbIP                     =  @val3, 
                            tblWbPort                   =  @val4, 
	                        tblWBEditedBy               =  @val7, 
	                        tblWBEditedDateTime         = now()
                            WHERE idtblWb = " + cmbId.Text;
                                break;


                        }
                    }

                    if (String.IsNullOrEmpty(sql)) { }
                    else saveMaster(sql);
                    clearMaster();
                    loadMaster();
                    cmbId.Text = "";
                }
                if (tbcMain.SelectedTab == tbpSetting)
                {
                    if (tbcSettings.SelectedTab == tbpDefault)
                    {
                        // UpdateSettings();
                        // LoadSettings();
                        updateDefaults();
                        loadDefaults();
                        viewTbpSetting();
                    }
                    if (tbcSettings.SelectedTab == tbpSupply)
                    {
                        saveSupply();
                        fillGrid(metroGrid2, dataSet3, "SELECT * FROM tblsupply");
                    }
                    if (tbcSettings.SelectedTab == tbpFie)
                    {

                        if (Functions.ismandatoryfiled(cmbPathCom.Text) &&
                            Functions.ismandatoryfiled(cmbPathTrn.Text) &&
                            Functions.ismandatoryfiled(txtFilePath.Text) &&
                            Functions.ismandatoryfiled(txtprefix.Text)
                            )

                        {
                            if (mode == "New")
                            {
                                Functions.chkDuplicate("tblfilepath", "fileprefix", txtprefix.Text, "Transaction Prefix already exist.");
                                if (!Functions.duplicaterecord)
                                {
                                    Functions.chkDuplicate("tblfilepath", "concat(company,process)", cmbPathCom.Text + cmbPathTrn.Text, "Record already exist.");
                                }
                            }
                               // if (!Functions.duplicaterecord)
                                {
                                savePath(mode);
                                fillGrid(metroGrid3, dataSet4, @"select idtblfilepath as ID, Company,Process,producttype as 'Product Type', wb1 as 'First WB', wb2 as 'Second WB',  Path1,Path2,
                        fileencrypt as 'File Encrypt',fileprefix as 'File Prefix', 
                        ticketno as 'Transaction No' from tblfilepath;");
                            }
                            

                        }
                        else
                        {
                            Functions.askmandatory();
                        }
                        
              
                    }
                    if (tbcSettings.SelectedTab == tbpPW && !String.IsNullOrEmpty(txtPass2.Text))
                    {
                        
                        string sql = @"UPDATE tbluser SET tblUserPassword ='" + txtPass2.Text + "' WHERE idtblUser =" + LoginInfo.UserID;
                        MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
                        if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
                        cmd.ExecuteNonQuery();
                        Functions.con.Close();
                        txtOldPass.Text = "";
                        txtPass1.Text = "";
                        txtPass2.Text = "";
                    }
                }
            }
            catch (Exception ex) { }
          

        }
        private void btnEdit_Click(object sender, EventArgs e)
        {

            mode = "Edit";
            if (tbcMain.SelectedTab == tbpSetting)
            {                
               editTbpSetting();
            }
            if (tbcMain.SelectedTab == tbpMaster)
            {
                editTbpMaster();
                cmbId.Text = "1";
                fillMaster();
            }
        }
        private void btnView_Click(object sender, EventArgs e)
        {
            mode = "View";
            if (tbcMain.SelectedTab == tbpSetting)
            {
                viewTbpSetting();
            }
            if (tbcMain.SelectedTab == tbpMaster)
            {
                viewTbpMaster();
            }
        }
        private void btnNew_Click(object sender, EventArgs e)
        {
            if (tbcMain.SelectedTab == tbpSetting)
            {
                mode = "New";
                editTbpSetting();
            }
            if (tbcMain.SelectedTab == tbpMaster)
            {
                editTbpMaster();
                clearMaster();
                cmbId.Text = null;

            }
        }

        private void LoadSettings()
        {
            try
            {
                if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
                txtFilePath.Text = new MySqlCommand("SELECT SettingValue FROM tblSettings WHERE SettingName='FilePath'", Functions.con).ExecuteScalar().ToString();
                txtFilePath2.Text = new MySqlCommand("SELECT SettingValue FROM tblSettings WHERE SettingName='FilePath2'", Functions.con).ExecuteScalar().ToString();
                cmbDfltWb.Text = new MySqlCommand("SELECT SettingValue FROM tblSettings WHERE SettingName='DefaulttWb'", Functions.con).ExecuteScalar().ToString();
                cmbdfltcom.Text = new MySqlCommand("SELECT SettingValue FROM tblSettings WHERE SettingName='DefaultCompany'", Functions.con).ExecuteScalar().ToString();
                cmbdfltprod.Text = new MySqlCommand("SELECT SettingValue FROM tblSettings WHERE SettingName='DefaultProduct'", Functions.con).ExecuteScalar().ToString();
                txtTolerance.Text = new MySqlCommand("SELECT SettingValue FROM tblSettings WHERE SettingName='Tolarence'", Functions.con).ExecuteScalar().ToString();
                txtConversionFactor.Text = new MySqlCommand("SELECT SettingValue FROM tblSettings WHERE SettingName='ConversionFactor'", Functions.con).ExecuteScalar().ToString();
                cmbWbSceen.Text = new MySqlCommand("SELECT SettingValue FROM tblSettings WHERE SettingName='WbScreen'", Functions.con).ExecuteScalar().ToString();
                cmbSkipVms.Text = new MySqlCommand("SELECT SettingValue FROM tblSettings WHERE SettingName='SkipVMS'", Functions.con).ExecuteScalar().ToString();
                // txtemtywb.Text= new MySqlCommand("SELECT SettingValue FROM tblSettings WHERE SettingName='Emtyweighbridgevalue'", Functions.con).ExecuteScalar().ToString();
                Functions.con.Close();
            }
            catch (Exception ex)
            { }
            /*
            dataSetSettings.Clear();
            mySqlDataAdapter = new MySqlDataAdapter("SELECT * FROM tblSettings", con);
            mySqlDataAdapter.Fill(dataSetSettings);
            txtPortName.Text = dataSetSettings.Tables[0].Rows['DefaulttWb'][2].ToString();
            PortName = txtPortName.Text;

            txtConversionFactor.Text = dataSetSettings.Tables[0].Rows[1][2].ToString();
            ConvertionFactor = Convert.ToDecimal(txtConversionFactor.Text);
            txtFilePath.Text = dataSetSettings.Tables[0].Rows[2][2].ToString();
            con.Close();
            */

        }
        private void UpdateSettings()
        {
            string sql = @"
UPDATE tblSettings
SET
    SettingValue = CASE 
        WHEN SettingName = 'FilePath' THEN @FilePath
        WHEN SettingName = 'FilePath2' THEN @FilePath2
        WHEN SettingName = 'DefaulttWb' THEN @DefaulttWb
        WHEN SettingName = 'DefaultCompany' THEN @DefaultCompany
        WHEN SettingName = 'DefaultProduct' THEN @DefaultProduct
        WHEN SettingName = 'Tolarence' THEN @Tolarence 
        WHEN SettingName = 'ConversionFactor' THEN @ConversionFactor      
        WHEN SettingName = 'WbScreen' THEN @WbScreen 
        WHEN SettingName = 'SkipVms' THEN @SkipVms 
        ELSE SettingValue -- Prevents overwriting unmatched settings
    END,
    LastEditedUser = @LastEditedUser,
    LastEditedTime = @LastEditedTime
WHERE SettingName IN (
    'FilePath', 'FilePath2', 'DefaulttWb', 'DefaultCompany', 'DefaultProduct',
    'Tolarence', 'ConversionFactor', 'WbScreen', 'Emtyweighbridgevalue', 'SkipVms'
);";

            using (MySqlCommand cmd = new MySqlCommand(sql, Functions.con))
            {
                if (Functions.con.State == ConnectionState.Closed)
                    Functions.con.Open();

                // Add all required parameters
                cmd.Parameters.AddWithValue("@FilePath", txtFilePath.Text);
                cmd.Parameters.AddWithValue("@FilePath2", txtFilePath2.Text);
                cmd.Parameters.AddWithValue("@DefaulttWb", cmbDfltWb.Text);
                cmd.Parameters.AddWithValue("@DefaultCompany", cmbdfltcom.Text);
                cmd.Parameters.AddWithValue("@DefaultProduct", cmbdfltprod.Text);
                cmd.Parameters.AddWithValue("@Tolarence", txtTolerance.Text);
                cmd.Parameters.AddWithValue("@ConversionFactor", txtConversionFactor.Text);
                cmd.Parameters.AddWithValue("@WbScreen", cmbWbSceen.Text);
              //  cmd.Parameters.AddWithValue("@Emtyweighbridgevalue", txtemtywb.Text); // ✅ Ensure this is not commented
                cmd.Parameters.AddWithValue("@SkipVms", cmbSkipVms.Text);
                cmd.Parameters.AddWithValue("@LastEditedUser", LoginInfo.UserID); // your current user logic
                cmd.Parameters.AddWithValue("@LastEditedTime", DateTime.Now);

                int rowsAffected = cmd.ExecuteNonQuery();
                MessageBox.Show($"{rowsAffected} settings updated successfully.");

                Functions.con.Close();
            }
        }
        private void editTbpSetting()
        {
            txtFilePath.Enabled = true;
            txtFilePath2.Enabled = true;
            cmbDfltWb.Enabled = true;
            cmbdfltcom.Enabled = true;
            cmbdfltprod.Enabled = true;
            txtTolerance.Enabled = true;
            txtConversionFactor.Enabled = true;
            cmbProcess.Enabled = true;
            cmbDfltProdtyp.Enabled = true;
            cmbDflttrans.Enabled = true;
           // txtemtywb.Enabled = true;

            btnPath.Enabled = true;
            btnPath2.Enabled = true;
            cmbPathCom.Enabled = true;
            cmbPathTrn.Enabled = true;
            txtOutFile1.Enabled = true;
            txtprefix.Enabled = true;
            chkbencrypt.Enabled = true;
            cmbSkipVms.Enabled = true;

            cmbWbSceen.Enabled = true;
            cmbPathPrTyp.Enabled = true;
            cmbPathWb1.Enabled = true;
            cmbPathWb2.Enabled = true;
            txtTicketNo.Enabled = true;
        }
        private void viewTbpSetting()
        {
            txtFilePath.Enabled = false;
            txtFilePath2.Enabled = false;
            cmbDfltWb.Enabled = false;
            cmbdfltcom.Enabled = false;
            cmbdfltprod.Enabled = false;
            txtTolerance.Enabled = false;
            txtConversionFactor.Enabled = false;
            cmbProcess.Enabled = false;
            cmbDfltProdtyp.Enabled = false;
            cmbDflttrans.Enabled = false;
           // txtemtywb.Enabled = false;

            btnPath.Enabled = false;
            btnPath2.Enabled = false;
            cmbPathCom.Enabled = false;
            cmbPathTrn.Enabled = false;
            txtOutFile1.Enabled = false;
            txtprefix.Enabled = false;
            chkbencrypt.Enabled = false;
            cmbSkipVms.Enabled = false;
            cmbWbSceen.Enabled = false;
            cmbPathPrTyp.Enabled = false;
            cmbPathWb1.Enabled = false;
            cmbPathWb2.Enabled = false;
            txtTicketNo.Enabled = false;

            txtPass1.Enabled = false;
            txtPass2.Enabled = false;
            datePassExp.Enabled = false;

        }

        private void loadDefaults()
        {
            txtEntrycard.Enabled=false;
             txtLorryNo.Enabled=false;

            cmbDfltWb.Text = Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='DefaulttWb'");
            cmbdfltcom.Text = Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='DefaultCompany'");
            cmbdfltprod.Text = Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='DefaultProduct'");
            txtTolerance.Text = Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='Tolarence'");
            txtConversionFactor.Text = Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='ConversionFactor'");
            cmbProcess.Text = Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='process'");
            cmbDfltProdtyp.Text = Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='prodtype'");
            cmbDflttrans.Text = Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='trans'");
            cmbWbSceen.Text = Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='WbScreen'");
            cmbSkipVms.Text = Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='SkipVMS'");
            // txtemtywb.Text= Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='Emtyweighbridgevalue'");

            refreshWB();

            cmbCompany.Text = Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='DefaultCompany'");
            cmbWb.Text = cmbDfltWb.Text;
           // cmbProduct.Text = cmbdfltprod.Text;
            txtLorryNo.Text = null;
            txtEntrycard.Text = null;
            txtSecondWeight.Text = "0.00";
            txtNetWeight.Text = "0.00";
            cmbProductType.Text= Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='prodtype'");
            cmbTrans.Text = Functions.getData("SELECT SettingValue FROM tblSettings WHERE SettingName='trans'");
            cmbToCompany.Visible = false;

            getWB();
            setProcessScreen("");
        }

        public void getWB()
        {

            /*String wbFwb = Functions.getData(@"select wb1 from tblfilepath where company='" + cmbCompany.Text +
                     "' and process='" + cmbTrans.Text + "' and producttype='" + cmbProductType.Text + "'");

            String wbSwb = Functions.getData(@"select wb2 from tblfilepath where company='" + cmbCompany.Text +
                    "' and process='" + cmbTrans.Text + "' and producttype='" + cmbProductType.Text + "'");

            if (firstWeight && !String.IsNullOrEmpty(wbFwb))
            { cmbWb.Text = wbFwb; }
            else if (!firstWeight && !String.IsNullOrEmpty(wbSwb))
            { cmbWb.Text = wbSwb; }
            else
            { cmbWb.Text = cmbDfltWb.Text; }*/
        }

        private void updateDefaults()
        {
            
                if (Functions.con.State == ConnectionState.Closed)
                    Functions.con.Open();

                string user = LoginInfo.UserID;
                DateTime time = DateTime.Now;

                void UpdateSetting(string name, string value)
                {
                    string sql = @"
            UPDATE tblSettings
            SET SettingValue = @value,
                LastEditedUser = @user,
                LastEditedTime = @time
            WHERE SettingName = @name AND (SettingValue IS NULL OR SettingValue <> @value);";

                    using (MySqlCommand cmd = new MySqlCommand(sql, Functions.con))
                    {
                        cmd.Parameters.AddWithValue("@value", value);
                        cmd.Parameters.AddWithValue("@user", user);
                        cmd.Parameters.AddWithValue("@time", time);
                        cmd.Parameters.AddWithValue("@name", name);
                        cmd.ExecuteNonQuery();
                    }
                }

                // Call for each setting you want to update
                UpdateSetting("DefaulttWb", cmbDfltWb.Text);
                UpdateSetting("DefaultCompany", cmbdfltcom.Text);
                UpdateSetting("DefaultProduct", cmbdfltprod.Text);
                UpdateSetting("Tolarence", txtTolerance.Text);
                UpdateSetting("ConversionFactor", txtConversionFactor.Text);
                UpdateSetting("process", cmbProcess.Text);
                UpdateSetting("prodtype", cmbDfltProdtyp.Text);
                UpdateSetting("trans", cmbDflttrans.Text);
                UpdateSetting("WbScreen", cmbWbSceen.Text);
                UpdateSetting("SkipVms", cmbSkipVms.Text);

                // If you want to update Emtyweighbridgevalue, uncomment below:
                // UpdateSetting("Emtyweighbridgevalue", txtemtywb.Text);

                Functions.con.Close();

            }
        private void refreshWB()
        {

            if (cmbWbSceen.Text == "Multiple Tables")
            {
               // htmlPanel1.Visible = true;
                fillGrid(metroGrid4, dataSet5, @"select VehicleNo as 'Vehicle No' from tblfirstweight
                                                 WHERE transaction='Purchasing'   ;");
                
                fillGrid(metroGrid5, dataSet6, @"select VehicleNo as 'Vehicle No' from tblfirstweight
                                                 WHERE transaction='Despatch'   ;");

                fillGrid(metroGrid6, dataSet7, @"select VehicleNo as 'Vehicle No' from tblfirstweight
                                                 WHERE transaction='Internal Handling'   ;");
                
                fillGrid(metroGrid7, dataSet8, @"select VehicleNo as 'Vehicle No' from tblfirstweight
                                                 WHERE transaction='Transfers'   ;");
            }
            else
            {
               // htmlPanel1.Visible = false;
            }

            fillGrid(dataGridView1, dataSet1, @"select f.wb as 'WB' , f.process as Process, f.transaction as Transaction,f.VehicleNo as 'Vehicle No',
            f.FirstWeight as Weight,f.ProductType, f.Product as 'Product',f.Company, f.Supplier as 'Customer/Supplier',
            f.location as location, f.tocompany as 'To Comp.',
            f.ERPRef as 'ERP Ref.', f.docno as 'Doc No', f.remark as Remark, f.remarks2 as Remark2, 
            if(f.process='Bio-Mass', f.density,null) as Contractor,
            if(f.process='RMC', f.density,null) as Density,
            if(f.process='Bio-Mass', f.volume,null) as Transpoter,
            if(f.process='RMC', f.volume,null) as Volume,
            f.Date, u.tblUserName  as 'Created By'
            from tblfirstweight f left join tbluser u on f.user=u.idtbluser ;");


            /*      fillGrid(metroGrid1, dataSet2, @"select t.idtblTicket  as 'Ticket No',
                  concat(P.fileprefix,t.TicketNumber) as 'Transaction No' ,t.transaction as Transaction,
                  t.LorryNo as 'Vehicle No',
                  t.ERPRef as 'ERP Ref.',t.docno as 'Doc No',t.Product,t.Company,
                  t.FirstWeight as 'First Weight', u.tblUserName as '1st wt By', t.FirstWeightCreatedDateTime as '1st wt at' ,
                  t.SecondWeight as 'Second Weight', u2.tblUserName as '2nd wt By', t.SecondWeightCreatedDateTime  as '2nd wt at' ,
                  t.NoOfBags as 'No of Bags', t.avgweight as Average,
                  t.location as Location, t.supplier, t.remark as '1st Remarks', t.remarks2 as '2nd Remarks',
                  t.tocompany as 'To Comp.', t.transporter,t.contractor,
                  if(t.active=1,'Completed','Cancel') as Status
                  from tblTicket t 
                  left join tbluser u on t.SecondWeightCreatedBy =u.idtbluser
                  left join tbluser u2 on t.FirstWeightCreatedBy =u2.idtbluser
                  left join tblfilepath p on t.transaction=p.process and t.Company=p.company
                  order by t.idtblTicket desc;");
             */

            fillGrid(metroGrid1, dataSet2, @"select t.idtblTicket  as 'Ticket No',
				t.LorryNo as 'Vehicle No',t.Product,/*t.Company,*/
				t.FirstWeight as 'First Weight', 
				t.SecondWeight as 'Second Weight',
if (t.FirstWeight > t.SecondWeight , 
             round(t.FirstWeight - t.SecondWeight,2) , 
             round(t.SecondWeight - t.FirstWeight,2))  
             as 'Net Weight', 
                /*t.location as Location,*/ t.supplier,
                /*t.tocompany as 'To Comp.',*/ t.transporter,t.contractor
/*if(t.active=1,'Completed','Cancel') as Status*/
				from tblTicket t order by t.idtblTicket desc;");
        }


        private void btnPath_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDlg = new FolderBrowserDialog();
            folderDlg.ShowNewFolderButton = true;
            DialogResult result = folderDlg.ShowDialog();
            if (result == DialogResult.OK)
            {
                txtFilePath.Text = folderDlg.SelectedPath;
                Environment.SpecialFolder root = folderDlg.RootFolder;
            }
        }
        private void btnPath2_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderDlg = new FolderBrowserDialog();
            folderDlg.ShowNewFolderButton = true;
            DialogResult result = folderDlg.ShowDialog();
            if (result == DialogResult.OK)
            {
                txtFilePath2.Text = folderDlg.SelectedPath;
                Environment.SpecialFolder root = folderDlg.RootFolder;
            }
        }
        private void cmbDfltWb_DropDown(object sender, EventArgs e)
        {
            Functions.FillComboBox("SELECT tblWbName FROM tblwb", cmbDfltWb);
        }
        private void cmbdfltcom_DropDown(object sender, EventArgs e)
        {
            Functions.FillComboBox("SELECT companyName  FROM tblcompany", cmbdfltcom);
        }
        private void cmbdfltprod_DropDown(object sender, EventArgs e)
        {
            Functions.FillComboBox("SELECT tblProductName FROM tblproduct", cmbdfltprod);
        }
        private void cmbProdtyp_DropDown(object sender, EventArgs e)
        {
            Functions.FillComboBox("SELECT value1 FROM tblAdditional WHERE type='producttype'", cmbDfltProdtyp);
        }
        private void cmbProductType_SelectedIndexChanged(object sender, EventArgs e)
        {
            getWB();
        }
        private void tbcSettings_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tbcSettings.SelectedTab == tbpDefault)
            {
                loadDefaults();
                viewTbpSetting();
            }
            if (tbcSettings.SelectedTab == tbpSupply)
            {
                Functions.FillComboBox("select tblsuppliername FROM tblsupplier", cmbSupplyS);
                Functions.FillComboBox("select tblproductname FROM tblproduct", cmbSupplyP);
                fillGrid(metroGrid2, dataSet3, @"select t.idtblsupply as ID, s.tblSupplierName as Supplier, 
                    p.tblProductName as Product from tblsupply t 
                    join tblsupplier s on t.supplier=s.idtblsupplier 
                    join tblproduct p on t.product =p.idtblproduct; ");
            }
            if (tbcSettings.SelectedTab == tbpFie)
            {
                //fillGrid(metroGrid3, dataSet4, @"select *  from tblfilepath ;");
                fillGrid(metroGrid3, dataSet4, @"select idtblfilepath as ID, Company,Process,producttype as 'Product Type', wb1 as 'First WB', wb2 as 'Second WB',  Path1,Path2,
                        fileencrypt as 'File Encrypt',fileprefix as 'File Prefix', 
                        ticketno as 'Transaction No' from tblfilepath;");
            }
        }

        private void saveSupply()
        {
           
                String prod = Functions.getData(@"select idtblproduct from tblproduct where tblproductname = '" + cmbSupplyP.Text + "'");
                String sup = Functions.getData(@"select idtblsupplier from tblsupplier where tblsuppliername = '" + cmbSupplyS.Text + "'");
                String s = "INSERT INTO tblsupply(supplier,product) VALUES ( '" + prod + "', '" + sup + "')";
                try
                {

                    MySqlCommand cmd = new MySqlCommand(s, Functions.con);
                    if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
                    cmd.ExecuteNonQuery();
                    Functions.con.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
          

        }

        private void savePath(String mode)
        {
            String sql=null;
            if (mode == "View") { }
            else
            {
                if (mode == "New")
                {
                    sql = @"INSERT INTO tblfilepath (company,process,path1,path2,fileformat,fileencrypt,fileprefix,producttype,wb1,wb2,ticketno)
                            VALUES(@val2,@val3,@val4,@val5,@val6,@val7,@val8,@val9,,@val10,@val11,@val12)";
                }
                else if (mode == "Edit")
                {
                    sql = @"UPDATE tblfilepath SET 
                                company=@val2,
                                process=@val3,
                                path1=@val4,
                                path2=@val5,
                                fileencrypt=@val7,
                                fileprefix=@val8,
                                producttype=@val9,
                                wb1=@val10,
                                wb2=@val11,
                                ticketno=@val12
                            WHERE idtblfilepath=" + cmbId.Text;
                }

                try
                {
                    MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
                    if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
                    cmd.Parameters.AddWithValue("@val2", cmbPathCom.Text);
                    cmd.Parameters.AddWithValue("@val3", cmbPathTrn.Text);
                    cmd.Parameters.AddWithValue("@val4", txtFilePath.Text);
                    cmd.Parameters.AddWithValue("@val5", txtFilePath2.Text);
                    cmd.Parameters.AddWithValue("@val6", txtOutFile1.Text);
                    cmd.Parameters.AddWithValue("@val7", chkbencrypt.Checked.ToString() == "True" ? 1 : 0);
                    cmd.Parameters.AddWithValue("@val8", txtprefix.Text);
                    cmd.Parameters.AddWithValue("@val9", cmbPathPrTyp.Text);
                    cmd.Parameters.AddWithValue("@val10", cmbPathWb1.Text);
                    cmd.Parameters.AddWithValue("@val11", cmbPathWb2.Text);
                    cmd.Parameters.AddWithValue("@val12", txtTicketNo.Text);
                    cmd.ExecuteNonQuery();
                    Functions.con.Close();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }

            viewTbpSetting();
        }
        private void clearSettings()
        {
            txtFilePath.Text = "";
            txtFilePath2.Text = "";
            cmbDfltWb.Text = "";
            cmbdfltcom.Text = "";
            cmbdfltprod.Text = "";
            txtTolerance.Text = "";
            txtConversionFactor.Text = "";
            cmbProcess.Text = "";
            cmbDfltProdtyp.Text = "";
            cmbDflttrans.Text = "";
           // txtemtywb.Text = "";

            btnPath.Text = "";
            btnPath2.Text = "";
            cmbPathCom.Text = "";
            cmbPathTrn.Text = "";
            txtOutFile1.Text = "";
            txtprefix.Text = "";
            chkbencrypt.Text = "";

            cmbWbSceen.Text = "";
            cmbPathPrTyp.Text = "";
            cmbPathWb1.Text = "";
            cmbPathWb2.Text = "";
            txtTicketNo.Text = "";

            txtOldPass.Text = "";
            txtPass1.Text = "";
            txtPass2.Text = "";
            datePassExp.Value = DateTime.Today;
        }

        private void cmbPathCom_DropDown(object sender, EventArgs e)
        {
            //Functions.FillComboBox("SELECT companyName FROM tblcompany", cmbPathCom);
        }

        private void cmbDfltWb_KeyDown(object sender, KeyEventArgs e)
        {
            cmbDfltWb.Text = null;
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            

            String ticket = metroGrid1.SelectedRows[0].Cells["Ticket No"].Value.ToString();

            int printcount = int.Parse(Functions.getData("select noofcopies from tblticket where idtblTicket = " + ticket + "; "));
          //  MessageBox.Show(Functions.chkPermission(LoginInfo.UserID, "reprint", "tblUserTableView").ToString()+"#"+printcount.ToString());

            if (printcount == 0 || Functions.chkPermission(LoginInfo.UserID, "reprint", "tblUserTableView"))
            {
                DataSet1 ds = new DataSet1();
                DataTable t = ds.Tables.Add("Ticket");
                //  t.Columns.Add("ID", Type.GetType("System.Int32"));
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
                t.Columns.Add("tocompany", Type.GetType("System.String"));
                t.Columns.Add("FirstWeightCreatedBy", Type.GetType("System.String"));
                t.Columns.Add("location", Type.GetType("System.String"));
                t.Columns.Add("supplier", Type.GetType("System.String"));
                t.Columns.Add("remark2", Type.GetType("System.String"));
                t.Columns.Add("transporter", Type.GetType("System.String"));
                t.Columns.Add("contractor", Type.GetType("System.String"));
                

                /* 'Ticket No',t.transaction as Transaction,
      t.LorryNo as 'Vehicle No',      t.ERPRef as 'ERP Ref.',t.Product,t.Company,
      t.FirstWeight as 'First Weight', u.tblUserName as 'Created By',
      t.SecondWeight as 'Second Weight', u2.tblUserName as 'Created By',
      t.NoOfBags as 'No of Bags', t.avgweight as Average*/

                DataRow r;
                r = t.NewRow();
                r["ID"] = Functions.tickteInfo("idtblticket", ticket);
                r["LorryNo"] = Functions.tickteInfo("LorryNo", ticket);
                r["Company"] = Functions.tickteInfo("Company", ticket);
                r["ERPRef"] = Functions.tickteInfo("ERPRef", ticket);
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
                r["tocompany"] = Functions.tickteInfo("tocompany", ticket);
                r["FirstWeightCreatedBy"] = Functions.getData(@"select tblUserName  
                            from tbluser where idtblUser=" + Functions.tickteInfo("FirstWeightCreatedBy", ticket));

                r["supplier"] = Functions.tickteInfo("supplier", ticket);
                r["location"] = Functions.tickteInfo("location", ticket);
                r["remark2"] = Functions.tickteInfo("remark2", ticket);
                r["transporter"] = Functions.tickteInfo("transporter", ticket);
                r["contractor"] = Functions.tickteInfo("contractor", ticket);

                t.Rows.Add(r);

                ReportDocument cryRpt = new ReportDocument();
                //cryRpt.Load(System.Windows.Forms.Application.StartupPath + "\\ticket2.rpt");

                String layout = //Functions.getData("select companyShortCode from tblcompany where companyName ='" + Functions.tickteInfo("Company", ticket)+"'")+
                                //Functions.getData("select process from tblticket where idtblTicket  ='" + ticket + "'") +
                                Functions.tickteInfo("process ", ticket)+
                                Functions.tickteInfo("Transaction ", ticket);

                //MessageBox.Show(layout);
                try
                {
                    cryRpt.Load(System.Windows.Forms.Application.StartupPath + "\\Layouts\\" + layout + ".rpt");
                    cryRpt.SetDataSource(ds.Tables[1]);
                    cryRpt.PrintToPrinter(1, false, 0, 0);

                   /*   ReportViewer rpt = new ReportViewer();
                      rpt.crystalReportViewer1.ReportSource = cryRpt;
                      rpt.crystalReportViewer1.Refresh();
                      rpt.Visible = true;
                   */

                    reprint(ticket);
                }
                catch (CrystalDecisions.Shared.CrystalReportsException ex)
                {
                    MessageBox.Show("Please check print layout(" + layout + ").");
                }
            }

        }

        public void reprint(string ticketno)
        {
            int printcount= int.Parse(Functions.getData("select noofcopies from tblticket  where idtblTicket='" + ticketno + "'; "));
            //int.Parse(Functions.tickteInfo("noofcopies", ticketno));
            printcount++;
            try
            {
                string s = @"UPDATE tblticket SET noofcopies="+ printcount + " WHERE idtblTicket=" + ticketno;
                MySqlCommand cmd = new MySqlCommand(s, Functions.con);
                if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
                cmd.ExecuteNonQuery();
                Functions.con.Close();

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        private void txtConNo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar) & (Keys)e.KeyChar != Keys.Back & (Keys)e.KeyChar != Keys.Enter)
            {
                e.Handled = true;
            }
            base.OnKeyPress(e);
        }

        private void txtAdd1_Leave(object sender, EventArgs e)
        {
            try
            {
                if (!string.IsNullOrEmpty(txtAdd1.Text) & trvMasterData.SelectedNode.Name == "trvNodeWb")

                {
                    IPAddress ip;
                    bool ValidateIP = IPAddress.TryParse(txtAdd1.Text, out ip);
                    if (!ValidateIP)
                    {
                        MessageBox.Show("This is not a valide ip address");
                        txtAdd1.Select();
                    }
                }
            }
            catch (NullReferenceException nex)
            {

            }
        }
        private void txtConNo_Leave(object sender, EventArgs e)
        {

        }

        private void txtConNo_TextChanged(object sender, EventArgs e)
        {
            if (txtConNo.Text.Length > 10)
            {
                MessageBox.Show("Invalid Phone Number !!");
                txtConNo.Text = txtConNo.Text.Substring(0, 10);
                txtConNo.Focus();
            }
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (txtName.Text.Length > 45)
            {
                // MessageBox.Show("Invalid Phone Number !!");
                txtName.Text = txtName.Text.Substring(0, 45);
                txtName.Focus();                
            }
        }

        private void txtAdd1_TextChanged(object sender, EventArgs e)
        {
            if (txtAdd1.Text.Length > 45)
            {
                // MessageBox.Show("Invalid Phone Number !!");
                txtAdd1.Text = txtAdd1.Text.Substring(0, 45);
                txtAdd1.Focus();
            }
        }

        private void txtAdd2_TextChanged(object sender, EventArgs e)
        {
            if (trvMasterData.SelectedNode.Name == "trvNodeWb")

            {
                if (txtAdd2.Text.Length > 4)
                {
                    txtAdd2.Text = txtAdd2.Text.Substring(0, 4);
                    txtAdd2.Focus();
                }                
            }
            else
            {
                if (txtAdd2.Text.Length > 45)
                {
                    txtAdd2.Text = txtAdd2.Text.Substring(0, 45);
                    txtAdd2.Focus();
                }
            }
        }

        private void txtAdd2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (trvMasterData.SelectedNode.Name == "trvNodeWb")

            {
                if (!char.IsNumber(e.KeyChar) & (Keys)e.KeyChar != Keys.Back & (Keys)e.KeyChar != Keys.Enter)
                {
                    e.Handled = true;
                }
                base.OnKeyPress(e);
            }

        }

        private void txtConPer_TextChanged(object sender, EventArgs e)
        {
            if (txtConPer.Text.Length > 45)
            {
                txtConPer.Text = txtConPer.Text.Substring(0, 45);
                txtConPer.Focus();
            }
        }

        private void txtLorryNo_TextChanged(object sender, EventArgs e)
        {
            /*
            string[] vhno = txtLorryNo.Text.Split('-');
            if (txtLorryNo.Text.Contains("-"))
            {
                if (vhno[1].Length > 4)
                {
                    txtLorryNo.Text = txtLorryNo.Text.Substring(0, vhno[0].Length+5);
                    txtLorryNo.Focus();
                }
            }

            else
            {
                if (txtLorryNo.Text.Length > 3)
                {
                    txtLorryNo.Text = txtLorryNo.Text.Substring(0, 3);
                    txtLorryNo.Focus();
                }
            }*/


        }
        private void txtLorryNo_KeyPress(object sender, KeyPressEventArgs e)
        {

            if (e.KeyChar == '-' & txtLorryNo.Text.Length == 0)
            {
                e.Handled = true;
            }
            else if (txtLorryNo.Text.Contains("-") & !char.IsNumber(e.KeyChar) & (Keys)e.KeyChar != Keys.Back & (Keys)e.KeyChar != Keys.Enter)
            {
                e.Handled = true;
            }
            else if (!char.IsLetterOrDigit(e.KeyChar) & e.KeyChar != '-' & (Keys)e.KeyChar != Keys.Back & (Keys)e.KeyChar != Keys.Enter)
            {
                e.Handled = true;
            }
            base.OnKeyPress(e);
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrEmpty(ticket))
            {
                try
                {
                    string sql = @"INSERT INTO tblticket( 
                                Transaction,
                                Product,Company,LorryNo, 
                                ERPRef,
                                FirstWeight,FirstWeightCreatedBy,FirstWeightCreatedDateTime,
                                active,canceledby,CanceledDateTime) 
                                VALUES (
                                @Transaction,
                                @Product,@Company,@LorryNo, 
                                @ERPRef,
                                @FirstWeight,@FirstWeightCreatedBy,@FirstWeightCreatedDateTime,
                                1,@canceledby,@CanceledDateTime)";
                    MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
                    if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }

                    cmd.Parameters.AddWithValue("@Transaction", cmbTrans.Text);
                    cmd.Parameters.AddWithValue("@Product", cmbProduct.Text);
                    cmd.Parameters.AddWithValue("@Company", cmbCompany.Text);
                    cmd.Parameters.AddWithValue("@LorryNo", lorry);
                    cmd.Parameters.AddWithValue("@ERPRef", txtErpRef.Text);
                    cmd.Parameters.AddWithValue("@FirstWeight", txtFirstWeight.Text);
                    cmd.Parameters.AddWithValue("@FirstWeightCreatedBy", new MySqlCommand(
                            @"select user from tblfirstweight where VehicleNo='" + lorry + "'; "
                            , Functions.con).ExecuteScalar().ToString());
                    cmd.Parameters.AddWithValue("@FirstWeightCreatedDateTime", DateTime.Parse(new MySqlCommand(
                            @"select Date from tblfirstweight where VehicleNo='" + lorry + "'; "
                            , Functions.con).ExecuteScalar().ToString()));


                    cmd.Parameters.AddWithValue("@canceledby", LoginInfo.UserID);
                    cmd.Parameters.AddWithValue("@CanceledDateTime", DateTime.Now);
                    cmd.ExecuteNonQuery();

                    //MessageBox.Show(lorry);
                    deleteFirstWeightData(lorry);

                    initilizeWeighbridgeTab();
                    loadDefaults();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
                Functions.con.Close();
            }
            else 
            {
                //MessageBox.Show(metroGrid1.SelectedCells.ToString());
                deleteSecondWeightData(ticket);
                refreshWB();
            }

        }
        
        private void readonlyCombo(object sender, KeyPressEventArgs e)
        { 
            if ((Keys) e.KeyChar != Keys.Back & (Keys) e.KeyChar != Keys.Enter)
            {
                e.Handled = true;
            }
                base.OnKeyPress(e);

        }

 

        private void cmbTrans_SelectedIndexChanged(object sender, EventArgs e)
        {
            getWB();

            if (cmbTrans.Text == "Sales" || cmbTrans.Text == "Despatch")
            {
                Functions.FillComboBox("select tblcustomername FROM tblcustomer", cmbSupplier);
                metroLabel17.Text = "Customer";
            }
            else
            {
                Functions.FillComboBox("select tblsuppliername FROM tblsupplier", cmbSupplier);
                metroLabel17.Text = "Supplier";
            }

            setProcessScreen("");

            /*if (cmbProcess.Text == "RMC")
            {
                if (cmbTrans.Text == "Purchasing")
                {
                    metroLabel35.Text = "Moisture";
                    metroLabel36.Text = "Adjusted Wt.";
                }
                else
                {
                    metroLabel35.Text = "Density";
                    metroLabel36.Text = "Volume";
                }
            }
            else
            {
                if (cmbTrans.Text == "Transfers")
                {
                    cmbToCompany.Visible = true;
                    metroLabel35.Text = "To Company";
                    metroLabel35.Visible = true;
                }
                else
                {
                    cmbToCompany.Visible = false;
                    metroLabel35.Visible = false;
                }
            }*/


        }

        private void validateNum(object sender, KeyPressEventArgs e)
        {
            if (!char.IsNumber(e.KeyChar) & (Keys)e.KeyChar != Keys.Back & (Keys)e.KeyChar != Keys.Enter)
            {
                e.Handled = true;
            }
            base.OnKeyPress(e);
        }

        private void txtNoOfBags_KeyPress(object sender, KeyPressEventArgs e)
        {
            validateNum(sender,e);
        }

        private void cmbPathTrn_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private Boolean isconfigprocess()
        {
            Boolean config=false;            
            if (String.IsNullOrEmpty(Functions.getData(@"select ticketno from tblfilepath 
                                                where company='" + cmbCompany.Text + "' and " +
                                                "process='" + cmbTrans.Text + "';")))
            {
                MessageBox.Show("Please check configurations of " + cmbCompany.Text + "," + cmbTrans.Text + " process.");
            }
            else
            {
                config = true;
            }

            return config;
        }

        private void tbpreports_Click(object sender, EventArgs e)
        {

        }

        private void trvReports_AfterSelect(object sender, TreeViewEventArgs e)
        {

            switch (trvReports.SelectedNode.Name)
            {
                case "rptVNR" :
                    Reports.frmRptVNR frmRptVNR = new Reports.frmRptVNR();
                    frmRptVNR.Visible = true;
                    frmRptVNR.TopMost = true;
                    break;
                case "rptMWT":
                    Reports.frmRptMWT frmRptMWT = new Reports.frmRptMWT();
                    frmRptMWT.Visible = true;
                    frmRptMWT.TopMost = true;
                    break;

            }    
            
           
        }

        private void cmbTrans_DropDown(object sender, EventArgs e)
        {
            Functions.FillComboBox("SELECT distinct process FROM tblfilepath WHERE company ='" + cmbCompany.Text + "'", cmbTrans);
        }

        private void cmbCompany_SelectedIndexChanged(object sender, EventArgs e)
        {
            cmbTrans.Text = null;
        }

        private void cmbPathCom_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void metroPanel3_Paint(object sender, PaintEventArgs e)
        {

        }   

        private void txtName_Leave(object sender, EventArgs e)
        {
            if (trvMasterData.SelectedNode.Name == "trvNodeSuppliers")
            {
                Functions.chkDuplicate("tblSupplier", "tblSupplierName", txtName.Text, "Supplier Already Exist");
               // txtName.Text = "";
            }
        }

     
        private void metroGrid3_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow row = this.metroGrid3.Rows[e.RowIndex];

            //MessageBox.Show(row.Cells["Product Type"].Value.ToString());
            
            cmbId.Text= row.Cells["ID"].Value.ToString();
            cmbPathCom.Text = row.Cells["Company"].Value.ToString();
            cmbPathTrn.Text = row.Cells["Process"].Value.ToString();
            cmbPathPrTyp.Text = row.Cells["Product Type"].Value.ToString();
            txtFilePath.Text = row.Cells["Path1"].Value.ToString();
            txtFilePath2.Text = row.Cells["Path2"].Value.ToString();
            txtprefix.Text = row.Cells["File Prefix"].Value.ToString();
            txtTicketNo.Text = row.Cells["Transaction No"].Value.ToString();
            cmbPathWb1.Text = row.Cells["First WB"].Value.ToString();
            cmbPathWb2.Text = row.Cells["Second WB"].Value.ToString();

            chkbencrypt.Checked = (bool)row.Cells["File Encrypt"].Value;



        }

        private void cmbCompany_SelectedIndexChanged_1(object sender, EventArgs e)
        {
            getWB();
        }

        private void txtOldPass_Enter(object sender, EventArgs e)
        {
            label21.Visible = false;
            txtPass1.Enabled = false;
            txtPass2.Enabled = false;
            datePassExp.Enabled = false;
            datePassExp.Value = DateTime.Today.AddDays(90);
        }

        private void txtPass2_Leave(object sender, EventArgs e)
        {
            label23.Visible = txtPass1.Text != txtPass2.Text;
        }
        private void txtOldPass_Leave(object sender, EventArgs e)
        {
            txtPass1.Enabled = txtPass2.Enabled = LoginInfo.Password == txtOldPass.Text;
            label21.Visible = (LoginInfo.Password != txtOldPass.Text);
            // (LoginInfo.Password != txtOldPass.Text);

        }

        public String getVehicleNo()
        {


            try
            {
                //MessageBox.Show(Functions.vmsfileName);
                //String vmsfileLine = File.ReadLines(@"\\\192.168.11.11\\VMS\\V" + txtEntrycard.Text + ".csv").ElementAtOrDefault(1);
                String fileNm = Functions.vmsfileName.Replace("\r\n", "") + txtEntrycard.Text + ".csv";
                // MessageBox.Show(fileNm);
                if (File.Exists(fileNm))
                {
                    String vmsfileLine = File.ReadLines(fileNm).ElementAtOrDefault(1);
                    //File.ReadLines(file).ElementAtOrDefault(1);
                    //MessageBox.Show(vmsfileLine);
                    //
                    string[] vmsData = vmsfileLine.Split(',');
                    vehicleNo = vmsData[0].Insert(vmsData[0].Length - 4, "-");
                   
                }
                else
                { 
                 MessageBox.Show("Invalid Vehicle Entry Card Number.","Error",MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtEntrycard.Text = "";
                }
            }
            catch (Exception ex)
            { }
            return vehicleNo;
        }

        private void txtEntrycard_Leave(object sender, EventArgs e)
        {
            cardNo = txtEntrycard.Text;

            
            txtLorryNo.Text = String.IsNullOrEmpty(txtEntrycard.Text) ? null : getVehicleNo();

            // txtLorryNo.Enabled = false;
            txtLorryNo_Leave(sender, e);
            this.txtEntrycard.Enabled = false;


        }

        private void setVms(string loca)
        {
            String ar;
            ar = loca.Replace("\r\n", "") + " "+ cardNo;
            //System.Diagnostics.Process.Start(@"\\172.16.11.9\TCGVMSERP\TCGVMS\VMSERP.exe", ar);
           // MessageBox.Show(ar);
            System.Diagnostics.Process.Start(System.Windows.Forms.Application.StartupPath+"\\VMS.BAT" , ar);
        }


        private void setProcessScreen(String pro)
        {
            metroLabel35.Visible = false;
            metroLabel36.Visible = false;
            label16.Visible = false;
            cmbToCompany.Visible = false;
            comboBox1.Visible = false;
            comboBox2.Visible = false;


            if (cmbProcess.Text == "RMC")
            {
                if (cmbTrans.Text == "Purchasing")
                {
                    metroLabel35.Text = "Moisture";
                    metroLabel36.Text = "Adjusted Wt.";
                }
                else
                {
                    metroLabel35.Text = "Density";
                    metroLabel36.Text = "Volume";
                }
                metroLabel35.Visible = true;
                metroLabel36.Visible = true;
                label16.Visible = true;
            }
            else if (cmbProcess.Text == "Bio-Mass")
            {
                if (cmbTrans.Text == "Internal Handling")
                {
                    metroLabel35.Text = "Contractor";
                    metroLabel36.Text = "Transpoter";
                    comboBox1.Visible = true;
                    comboBox2.Visible = true;

                    metroLabel35.Visible = true;
                    metroLabel36.Visible = true;


                }
            }
            
        if (cmbTrans.Text == "Transfers")
                {
                    cmbToCompany.Visible = true;
                    metroLabel35.Text = "To Company";
                    metroLabel35.Visible = true;
                }
          

        }

        private void cmbWb_Leave(object sender, EventArgs e)
        {
      
        }


        private void btnWbNew_Click(object sender, EventArgs e)

        {
            
            txtEntrycard.Enabled = true;
            
           

             {
                    int text = int.Parse(ipGetWt());
                    if (int.Parse(ipGetWt()) >0)
                    {
                        MessageBox.Show("Selected WeighBridge is not set to zero. Cannot Proceed.");
                        // cmbWb.Focus();
                       // txtEntrycard.Focus();
                        txtEntrycard.Enabled = false;
                        txtLorryNo.Enabled = false;
                    }
                    else
                    {

                        string skipVMSValue = "";

                        // Step 1: Get the value from database
                        using (MySqlCommand cmd = new MySqlCommand("SELECT SettingValue FROM tblsettings WHERE SettingName = 'SkipVms'", Functions.con))
                        {
                            if (Functions.con.State == ConnectionState.Closed)
                                Functions.con.Open();

                            using (MySqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    skipVMSValue = reader["SettingValue"].ToString();
                                }
                            }

                            Functions.con.Close(); // ✅ Close after reader is done
                        }

                        // Step 2: Apply logic based on value
                        if (skipVMSValue == "Active")
                        {
                            txtLorryNo.Enabled = true;
                            txtLorryNo.ReadOnly = false;
                            txtLorryNo.Focus();
                            //txtEntrycard.Enabled = true;
                           // txtEntrycard.ReadOnly = false;
                            txtLorryNo.UseCustomBackColor = true;
                            txtLorryNo.ForeColor = Color.Black;
                            txtLorryNo.BackColor = Color.White;
                        }
                        else
                        {
                            txtEntrycard.Enabled = true;
                            txtEntrycard.Focus();
                            txtLorryNo.Enabled = false;
                        }
                    }
                }
           
        }

        private void metroLabel40_Click(object sender, EventArgs e)
        {

        }

        private void cmbTrans_Leave(object sender, EventArgs e)
        {
            switch (cmbTrans.Text)
            {
                case "Despatch":
                    cmbProduct.Text = "";
                    cmbCompany.Text = "";
                    cmbProduct.Enabled = false;
                    cmbCompany.Enabled = false;
                    break;
                
                default:
                    cmbProduct.Enabled = true;
                    break;


            }

        }

        private void metroPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void metroLabel41_Click(object sender, EventArgs e)
        {

        }

        private void comboBox3_Enter(object sender, EventArgs e)
        {
            Functions.FillComboBox("SELECT idtblticket FROM tblticket order by idtblticket desc", comboBox3);
        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)

        {
            


            fillGrid(metroGrid1, dataSet2, @"select t.idtblTicket  as 'Ticket No',
				t.LorryNo as 'Vehicle No',t.Product,/*t.Company,*/
				t.FirstWeight as 'First Weight', 
				t.SecondWeight as 'Second Weight', if (t.FirstWeight > t.SecondWeight , 
             round(t.FirstWeight - t.SecondWeight,2) , 
             round(t.SecondWeight - t.FirstWeight,2))  
             as 'Net Weight', 
               /* t.location as Location,*/ t.supplier,
    //            /*t.tocompany as 'To Comp.',*/ t.transporter,t.contractor,
				//if(t.active=1,'Completed','Cancel') as Status
				from tblTicket t 
				where t.idtblticket=" + comboBox3.Text+" order by t.idtblTicket desc;");
        }

        private void metroGrid1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void metroLabel49_Click(object sender, EventArgs e)
        {

        }

        private void txtConversionFactor_TextChanged(object sender, EventArgs e)
        {

        }

        private void metroGrid4_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void metroGrid7_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void txtEntrycard_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void txtFirstWeight_Click(object sender, EventArgs e)
        {

        }

        private void comboBox3_TextChanged(object sender, EventArgs e)
        {

            fillGrid(metroGrid1, dataSet2, @"select t.idtblTicket  as 'Ticket No',
				t.LorryNo as 'Vehicle No',t.Product,/*t.Company,*/
				t.FirstWeight as 'First Weight', 
				t.SecondWeight as 'Second Weight', if (t.FirstWeight > t.SecondWeight , 
             round(t.FirstWeight - t.SecondWeight,2) , 
             round(t.SecondWeight - t.FirstWeight,2))  
             as 'Net Weight', t.supplier
				from tblTicket t 
				where t.idtblticket LIKE '" + comboBox3.Text + "%' order by t.idtblTicket desc;");
        }
        public static string TapLocation(string cardNumber)
        {
            if (string.IsNullOrEmpty(cardNumber)) return null;

            string connStr = "server=172.16.11.9;port=3306;user=tcgvms;password=invicta@7237;database=tcgvms_db_report_07_09_2022;charset=utf8;";

            // Validate connection string keys early to surface parsing errors from the provider
            // Use the MySql.Data provider (installed) to build and open connections
            MySql.Data.MySqlClient.MySqlConnectionStringBuilder builder;
            try
            {
                builder = new MySql.Data.MySqlClient.MySqlConnectionStringBuilder(connStr);
            }
            catch (Exception ex)
            {
                // Show full exception so the real parsing/key issue can be diagnosed
                System.Windows.Forms.MessageBox.Show("Connection string is invalid:\n" + ex.ToString());
                return null;
            }

            // Avoid setting SslMode to prevent enum parsing problems on different connector versions.
            // Set only a short connection timeout via the indexer to avoid compile-time dependency.
            try
            {
                builder["ConnectionTimeout"] = 15;
            }
            catch
            {
                // ignore if indexer not supported
            }
            var finalConn = builder.ConnectionString;
            using (var con = new MySql.Data.MySqlClient.MySqlConnection(finalConn))
            {
                try
                {
                    con.Open();

                    using (var cmd = con.CreateCommand())
                    {
                        cmd.CommandType = System.Data.CommandType.StoredProcedure;
                        cmd.CommandText = "GetVehicleEntryId";

                        // pass the card number as the stored-procedure parameter (database expects parameter name 'p_unique_number')
                        // use the exact DB parameter name so MySqlConnector can align parameters
                        cmd.Parameters.AddWithValue("p_unique_number", cardNumber);
                        var result = cmd.ExecuteScalar();
                        if (result == null || result == DBNull.Value) return null;
                        var vehicleId = result.ToString();

                        // Call next stored procedure using CALL syntax and pass the vehicle id as a parameter.
                        // Using a separate command with CommandType.Text and CALL avoids strict parameter-name alignment issues.
                        using (var cmd2 = con.CreateCommand())
                        {
                            cmd2.CommandType = System.Data.CommandType.Text;
                            cmd2.CommandText = "CALL GetNextTapLocationId(@vehicle_entry_id);";
                            cmd2.Parameters.AddWithValue("@vehicle_entry_id", vehicleId);

                            var nextResult = cmd2.ExecuteScalar();
                            if (nextResult == null || nextResult == DBNull.Value)
                            {
                                //    System.Windows.Forms.MessageBox.Show("vehicle_entry_id: " + vehicleId);
                                return vehicleId;
                            }
                            var nextId = nextResult.ToString();
                            // System.Windows.Forms.MessageBox.Show("tap Location Id: " + nextId);
                            return nextId;
                        }

                    }
                    //MessageBox.Show(result.ToString());
                }
                catch (Exception ex)
                {
                    // Capture and show the full exception (includes inner exceptions and stack)
                    System.Windows.Forms.MessageBox.Show(ex.ToString());
                    return null;
                }
            }
        }
    }
}
