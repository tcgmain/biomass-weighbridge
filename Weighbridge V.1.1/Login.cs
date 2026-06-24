using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using MySql.Data;
using MySql.Data.MySqlClient;
using System.Data.SqlClient;
using MetroFramework.Components;


namespace Weighbridge_V._1._0
{
    public partial class Login : MetroFramework.Forms.MetroForm
    {
        frmUser frmuser;
        

        public Login()
        {
            InitializeComponent();
        }

        private void Login_Load(object sender, EventArgs e)
        {
            
            this.StyleManager = metroStyleManager1;
            //  MessageBox.Show(Functions.dbip);
            // MessageBox.Show(Functions.con.ToString());

           // MessageBox.Show(Functions.readXML(System.Windows.Forms.Application.StartupPath + "\\wbconfig.xml", "Connection", "DB"));

            /*     String x = "xxx";
                 String y = "yyy";
                 var outputFields = new List<string>();
                 outputFields.Add(x);
                 outputFields.Insert(5,y);
                 MessageBox.Show(string.Join(",", outputFields.ToArray()));*/

        }

       /* private void btnLogin_Click(object sender, EventArgs e)
        {
            MySqlConnection con = new MySqlConnection("host=localhost;user=root;password=root;database=wb;");
            if (con.State==ConnectionState.Closed) { con.Open(); }
            String query = @"SELECT * FROM tbluser WHERE tblUserName =   @username and tblUserPassword =  @password";
            MySqlCommand cmd = new MySqlCommand(query, con);
            cmd.Parameters.AddWithValue("@username", txtUsername.Text);
            cmd.Parameters.AddWithValue("@password", txtPassword.Text);
            MySqlDataReader reader = cmd.ExecuteReader();
            LoginInfo.UserID = null;
            label3.Text = "";

            while (reader.Read())
            {
                LoginInfo.UserID = (reader[0].ToString());
            }
            con.Close();
            if (string.IsNullOrEmpty(LoginInfo.UserID))
            {
                label3.ForeColor = Color.Red;
                label3.Text = "Username Or Password Are Invalid";
                label3.Visible = true;
            }
            else 
            {
                label3.ForeColor =Color.Green;
                label3.Text = "Login Successfully";
                label3.Visible = true;
                this.Hide();

                frmHome frmhome = new frmHome();
                frmhome.Show();
            }
        }
       */
        private void linkUser_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (frmuser == null)
            {
                frmuser = new frmUser();
                frmuser.Visible = true;
                frmuser.TopMost = true;
            }
            else
            {
                frmuser.Close();
                frmuser = null;
            }

        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            metroStyleManager1.Theme = MetroFramework.MetroThemeStyle.Dark;
        }

        private void mbtnLogin_Click(object sender, EventArgs e)
        {
            //MessageBox.Show(Functions.password);
            try
            {
                if (Functions.con.State == ConnectionState.Closed)
                {
                    Functions.con.Open();
                }

                String query = @"SELECT * FROM tbluser WHERE tblUserName =   @username and tblUserPassword =  @password and tblUserStatus = 'Active'";
                MySqlCommand cmd = new MySqlCommand(query, Functions.con);
                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);
                MySqlDataReader reader = cmd.ExecuteReader();
                LoginInfo.UserID = null;
                label3.Text = "";

                while (reader.Read())
                {
                    LoginInfo.UserID = (reader[0].ToString());
                    LoginInfo.UserName = (reader[1].ToString());
                    LoginInfo.UserLevel = (reader[11].ToString());
                    LoginInfo.Password = (reader["tblUserPassword"].ToString());
                }
                Functions.con.Close();
                if (string.IsNullOrEmpty(LoginInfo.UserID))
                {
                    label3.ForeColor = Color.Red;
                    label3.Text = "User Name and/or Password Invalid.";
                    label3.Visible = true;
                }
                else
                {
                    label3.ForeColor = Color.Green;
                    label3.Text = "Login Successfully";
                    label3.Visible = true;

                    this.Hide();

                    frmHome frmhome = new frmHome();
                    frmhome.Show();
                }

            }
            catch (MySql.Data.MySqlClient.MySqlException ex)
            {
                MessageBox.Show(ex.ToString());
                MessageBox.Show("Database connection fail!!");
            }

        }

        private void darkThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            metroStyleManager1.Theme = MetroFramework.MetroThemeStyle.Dark;
        }

        private void lightThemeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            metroStyleManager1.Theme = MetroFramework.MetroThemeStyle.Dark;
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            metroStyleManager1.Theme = MetroFramework.MetroThemeStyle.Dark;
        }

        private void mbtnFile_Click(object sender, EventArgs e)
        {
            metroContextMenu1.Show(btnFile, 0, btnFile.Height);
        }

        private void darkThemeToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            metroStyleManager1.Theme = MetroFramework.MetroThemeStyle.Dark;
            string sql = "UPDATE tblSettings SET SettingValue = 'Dark' where SettingName='Theame';";
            MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
            if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
            cmd.ExecuteNonQuery();
            Functions.con.Close();
        }

        private void lightThemeToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            metroStyleManager1.Theme = MetroFramework.MetroThemeStyle.Light;
            string sql = "UPDATE tblSettings SET SettingValue = 'Light' where SettingName='Theame';";
            MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
            if (Functions.con.State == ConnectionState.Closed) { Functions.con.Open(); }
            cmd.ExecuteNonQuery();
            Functions.con.Close();
        }

        

        //metroStyleManager1.Theme = MetroFramework.MetroThemeStyle.Dark;


    }

}