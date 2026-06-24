using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using MySql.Data;
using MySql.Data.MySqlClient;
using System.Data.SqlClient;
using System.IO.Ports;
using System.Windows.Forms;
using System.Data;
using System.Xml.Linq;
using System.Security.Cryptography;


namespace Weighbridge_V._1._0
{
    public static class Functions
    {
        private static readonly string secretKey = "Tokyo Cement Company (Lanka) PLC"; 

        public static string vmsfileName = Functions.readXML(System.Windows.Forms.Application.StartupPath + "\\wbconfig.xml", "Vms", "filename");
        public static string vmsIP = Functions.readXML(System.Windows.Forms.Application.StartupPath + "\\wbconfig.xml", "Vms", "vmsIP");
        public static string vmsIPFW = Functions.readXML(System.Windows.Forms.Application.StartupPath + "\\wbconfig.xml", "Vms", "vmsIPFW");
        public static string vmsIPSW = Functions.readXML(System.Windows.Forms.Application.StartupPath + "\\wbconfig.xml", "Vms", "vmsIPSW");
        public static string vmsLIDFW = Functions.readXML(System.Windows.Forms.Application.StartupPath + "\\wbconfig.xml", "Vms", "vmsLIDFW");
        public static string vmsLIDSW = Functions.readXML(System.Windows.Forms.Application.StartupPath + "\\wbconfig.xml", "Vms", "vmsLIDSW");

        public static string WBsurfix = Functions.readXML(System.Windows.Forms.Application.StartupPath + "\\wbconfig.xml", "WB", "WBsurfix");
        public static string host = Functions.readXML(System.Windows.Forms.Application.StartupPath + "\\wbconfig.xml", "Connection", "host");
        public static string database = Functions.readXML(System.Windows.Forms.Application.StartupPath + "\\wbconfig.xml", "Connection", "database");
        public static string user = Functions.readXML(System.Windows.Forms.Application.StartupPath + "\\wbconfig.xml", "Connection", "user");
        //public static string password = Functions.readXML(System.Windows.Forms.Application.StartupPath + "\\wbconfig.xml", "Connection", "password");
        public static string password = Functions.Decrypt(Functions.readXML(System.Windows.Forms.Application.StartupPath + "\\wbconfig.xml", "Connection", "password"));
        

        public static MySqlConnection con = new MySqlConnection("host="+ host+ ";user="+user+";password="+ password + ";database="+ database + ";");
       // public static MySqlConnection con = new MySqlConnection("host=172.53.0.10;port=3305;user=tokyoroot;password=tokyoroot;database=wb;");

        public static MySqlDataReader reader;
        public static Boolean duplicaterecord;
        
        
        public static void FillComboBox(string query, System.Windows.Forms.ComboBox combobox)
        {
        combobox.Items.Clear();
            if (con.State==ConnectionState.Closed) { con.Open(); }
            MySqlCommand cmd = new MySqlCommand(query, con);
            MySqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                combobox.Items.Add(reader[0]);
            }
            con.Close();
        }

        public static void selData(string query, Action setMaster)
        {
            if (con.State==ConnectionState.Closed) { con.Open(); }
            MySqlCommand cmd = new MySqlCommand(query, con);

            try
            {
                reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        setMaster();
                    }
                }
                else
                {
                //    MessageBox.Show("Canot find matching data");
                }
            }
            catch (Exception e)
            {
                MessageBox.Show("1" + e.ToString());

            }
            con.Close();


        }

        public static string getData(String query)
        {
            String rtn=null;
            
            if (con.State == ConnectionState.Closed) { con.Open(); }
            MySqlCommand cmd = new MySqlCommand(query, con);

            try
            {
                reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    while (reader.Read())
                    {
                        rtn = Functions.reader[0].ToString();
                        
                    }
                }
                
            }
            catch (Exception e)
            {
                MessageBox.Show("1" + e.ToString());

            }
            con.Close();
            return rtn;
            
        }

        public static Boolean chkPermission(String user, String db, String mode )
        {
            String permission=null;
            if (con.State==ConnectionState.Closed) { con.Open(); }
            try
            {
                permission = new MySqlCommand(
                    @"select " + mode + @" from tbluser as u join tbluserlevel as l 
                    on u.tblUserRightsLevel=l.tblUserlevelCode  where u.idtbluser='" + user + "' and l.tblUserAccessTable='" + db + "';"
                    , con).ExecuteScalar().ToString();
            }
            catch (Exception ex)
            { }
            con.Close();
            if (permission == "True")
            { return true;  }
            else
            { return false; }

        }

        public static void chkDuplicate(String tabel, String field, String input, String err)
        {
         String records = null;
         duplicaterecord = false;

            if (con.State == ConnectionState.Closed) { con.Open(); }
            try
            {
               String sql = @" SELECT EXISTS(SELECT * from " + tabel +" WHERE " + field + "= '" + input + "')";
               records = new MySqlCommand(sql, con).ExecuteScalar().ToString();
            }
            catch (Exception ex)
            { }
            con.Close();
            if (records == "1")
            {
                //MessageBox.Show("Duplicate Value. Please check.");
                //return true;
                duplicaterecord = true;
                MessageBox.Show(err);
            }
            else
            {
                //return false; 
                duplicaterecord = false;
            }
            //return err;

        }

        public static String tickteInfo(String field)
        {
            try
            {
                if (con.State == ConnectionState.Closed) { con.Open(); }
                String Value = new MySqlCommand(
                            @"select " + field + " from tblticket order by idtblticket desc limit 1;"
                            , con).ExecuteScalar().ToString();
                con.Close(); ;
                return Value;
            }
            catch (Exception ex)
            {
                return null;
            }

            
        }

        public static String tickteInfo(String field, String ticket)
        {
            try
            {
                if (con.State == ConnectionState.Closed) { con.Open(); }
                String Value = new MySqlCommand(
                            @"select " + field + " from tblticket  where idtblTicket =" + ticket+"; "
                            , con).ExecuteScalar().ToString();
                con.Close(); ;
                return Value;
            }
            catch (Exception ex)
            {
                return null;
            }


        }

        public static String getFirstwtdata(String field, String vehicle)
        {

            try
            {
                if (con.State == ConnectionState.Closed) { con.Open(); }
                String Value = new MySqlCommand(@"select " + field + " from tblfirstweight where VehicleNo = '" + vehicle +"'" , con).ExecuteScalar().ToString();
                con.Close(); ;
                return Value;
            }
            catch (Exception ex)
            {
                return null;
            }

        }

        public static void askmandatory()
        {

                MessageBox.Show("Please check mandatory fields.");

        }

        public static Boolean ismandatoryfiled(string field)
        {
            if (!string.IsNullOrEmpty(field))
            {
                return true;
            }
            else
                return false;
        }

        public static String readXML(String xml, params String[] node)
        {
            String xmlVal;
            StringBuilder result = new StringBuilder();

            foreach (XElement level1Element in XElement.Load(xml).Elements(node[0]))
            {
                //result.AppendLine(level1Element.Attribute("name").Value);
                foreach (XElement level2Element in level1Element.Elements(node[1]))
                {
                    result.AppendLine(level2Element.Attribute("value").Value);
                }
            }
            xmlVal = result.ToString();
            xmlVal = xmlVal.Replace("\r\n", "");
            return xmlVal;

        }

        public static string Decrypt(string encryptedText)        {
            byte[] fullCipher = Convert.FromBase64String(encryptedText);
            byte[] keyBytes = Encoding.UTF8.GetBytes(secretKey);

            using (Aes aes = Aes.Create())
            {
                aes.Key = keyBytes;

                byte[] iv = new byte[aes.BlockSize / 8];
                byte[] cipherText = new byte[fullCipher.Length - iv.Length];

                Array.Copy(fullCipher, iv, iv.Length);
                Array.Copy(fullCipher, iv.Length, cipherText, 0, cipherText.Length);

                aes.IV = iv;

                ICryptoTransform decryptor = aes.CreateDecryptor();
                byte[] plainBytes = decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length);

                return Encoding.UTF8.GetString(plainBytes);
            }
        }

    }
}
