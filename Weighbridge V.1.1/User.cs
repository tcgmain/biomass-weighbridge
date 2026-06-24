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

namespace Weighbridge_V._1._0
{
    public partial class frmUser : MetroFramework.Forms.MetroForm
    {
        //MySqlConnection con = new MySqlConnection("host=localhost;user=root;password=root;database=naulawb;");
        private MySqlDataAdapter mySqlDataAdapter;
        private string mode;

        public frmUser()
        {
            InitializeComponent();
        }

        private void frmUser_Load(object sender, EventArgs e)
        {
            mode = null;
            initilizeUserTab();
            viewTbpUser();
            disableIcon();
            enableIcon("tbluser");
            cmbId.Enabled = false;
        }

        private void cmbId_SelectedIndexChanged(object sender, EventArgs e)
        {
        
                Functions.selData(@"SELECT 
                            tblUserName as 'User Name',
                            tblUserStatus as 'User Status',
                            tblUserPassword  as 'Password' ,
                            tblUserPasswordExpiryDate as 'Password Expire',
                            tblUserLocation as 'User Location',
                            tblUserRightsLevel as 'User Level',
                            tblUserEmail as 'E - Mail',
                            tblUserCreatedBy as 'Created By',
                            tblUserCreatedDateTime as 'Created Date',
                            tblUserEditedBy as 'Edited By',
                            tblUserEditedDateTime as 'Edited Date'
                            FROM tbluser WHERE idtbluser = " + cmbId.Text, setUser);
           

            if (tabControl1.SelectedTab == tabLevels)
            {
                datagridfillPermission(@"SELECT 
                            tblUserlevelCode as 'Level',
                            tblUserAccessTable as 'Table', 
                            tblUserTableView as 'View',
                            tblUserTableNew as 'New',
                            tblUserTableEdit as 'Edit'
                            FROM tbluserlevel 
                            WHERE tblUserlevelCode=
                            (SELECT tblUserRightsLevel 
                            FROM tbluser WHERE idtbluser =" + cmbId.Text+")");
            }

        }

        private void cmbId_DropDown(object sender, EventArgs e)
        {
           Functions.FillComboBox("SELECT idtbluser FROM tbluser", cmbId);
        }

        private void setUser() 
        {

            txtUserName.Text = Functions.reader["User Name"].ToString();
            cmbUserLoca.Text = Functions.reader["User Location"].ToString();
            cmbUserLvl.Text = Functions.reader["User Level"].ToString();
            txtEmail.Text = Functions.reader["E - Mail"].ToString();
            cmbUserStatus.Text = Functions.reader["User Status"].ToString();
            datePassExp.Value = Functions.reader.GetDateTime("Password Expire");
            txtPass1.Text = Functions.reader["Password"].ToString();
            txtPass2.Text = txtOldPass.Text = txtPass1.Text;

        }
        /*
        private void linkPermission_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            tabControl1.SelectedTab = tabLevels;
            datagridfillPermission(@"SELECT 
                            tblUserlevelCode as 'Level',
                            tblUserAccessTable as 'Table', 
                            tblUserTableView as 'View',
                            tblUserTableNew as 'New',
                            tblUserTableEdit as 'Edit'
                           FROM tbluserlevel");
        }
        */
        private void cmbLevel_DropDown(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabLevels)
            {
                Functions.FillComboBox("SELECT distinct tblUserlevelCode FROM tbluserlevel", cmbLevel);
                cmbLevel.Text = "";
            }
        }

        private void cmbTables_DropDown(object sender, EventArgs e)
        {
            Functions.FillComboBox("show tables from wb", cmbTables);
        }

        private void datagridfillPermission(string sql)
        {
            if (Functions.con.State==ConnectionState.Closed) { Functions.con.Open(); }
            dataSetPermission.Clear();
            mySqlDataAdapter = new MySqlDataAdapter(sql, Functions.con);
            mySqlDataAdapter.Fill(dataSetPermission);
            dataGridPermission.DataSource = dataSetPermission.Tables[0];
            dataGridPermission.Refresh();
            Functions.con.Close();

        }

        private void cmbLevel_SelectedIndexChanged(object sender, EventArgs e)
        {
            datagridfillPermission(@"SELECT 
                            tblUserlevelCode as 'Level',
                            tblUserAccessTable as 'Table', 
                            tblUserTableView as 'View',
                            tblUserTableNew as 'New',
                            tblUserTableEdit as 'Edit'
                           FROM tbluserlevel WHERE tblUserlevelCode="+cmbLevel.Text);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            mode = "new";
            initilizeUserTab();
            newTbpUser();
            cmbId.Text = null;
            cmbId.Enabled = false;
        }
        private void btnCopy_Click(object sender, EventArgs e)
        {
            mode = "copy";
        }
        private void btnView_Click(object sender, EventArgs e)
        {
            mode = "view";
            viewTbpUser();

        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            mode = "edit";
            initilizeUserTab();
            editTbpUser();
            cmbId.Text =null;
        }

        private void enableIcon(String db) 
        {
            btnNew.Enabled = Functions.chkPermission(LoginInfo.UserID, db, "tblUserTableNew");
            btnEdit.Enabled = Functions.chkPermission(LoginInfo.UserID, db, "tblUserTableEdit");
            cmbId.Enabled = Functions.chkPermission(LoginInfo.UserID, db, "tblUserTableEdit");
            btnView.Enabled = Functions.chkPermission(LoginInfo.UserID, db, "tblUserTableView");
        }
        private void disableIcon() 
        {
            btnNew.Enabled = false;
            btnCopy.Enabled = false;
            btnEdit.Enabled = false;
            btnView.Enabled = false;
            cmbId.Enabled = false;
        }

        private void initilizeUserTab()
        {
            txtUserName.Text = null;
            cmbUserLoca.Text = null;
            cmbUserLvl.Text = null;
            txtEmail.Text = null;            
            txtOldPass.Text = null;
            txtPass1.Text = null;
            txtPass2.Text = null;
            datePassExp.Text = null;
            cmbUserStatus.Text = null;
        }

        private void newTbpUser() 
        {
            txtUserName.Enabled = true;
            cmbUserLoca.Enabled = true;
            cmbUserLvl.Enabled = true;
            txtEmail.Enabled = true;
            txtOldPass.Enabled = true;
            txtPass1.Enabled = true;
            txtPass2.Enabled = true;
            datePassExp.Enabled = true;
            cmbUserStatus.Enabled = true;

            Functions.FillComboBox("select distinct tblUserlevelCode from tbluserlevel;", cmbUserLvl);
        }
        private void editTbpUser() 
        {
            cmbId.Enabled = true;

            txtUserName.Enabled = true;
            cmbUserLoca.Enabled = true;
            cmbUserLvl.Enabled = true;
            txtEmail.Enabled = true;
            txtOldPass.Enabled = true;
            txtPass1.Enabled = true;
            txtPass2.Enabled = true;
            datePassExp.Enabled = true;
            cmbUserStatus.Enabled = true;

            Functions.FillComboBox("select distinct tblUserlevelCode from tbluserlevel;", cmbUserLvl);
        }
        private void viewTbpUser() 
        {
            txtUserName.Enabled = false;
            cmbUserLoca.Enabled = false;
            cmbUserLvl.Enabled = false;
            txtEmail.Enabled = false;
            txtOldPass.Enabled = false;
            txtPass1.Enabled = false;
            txtPass2.Enabled = false;
            datePassExp.Enabled = false;
            cmbUserStatus.Enabled = false;

            string sql = @"SELECT 
                            idtblUser as 'ID', 
                            tblUserName as 'User Name',
                            tblUserStatus as 'User Status', 
                            tblUserLocation as 'User Location',
                            tblUserRightsLevel as 'User Level',
                            tblUserEmail as 'E - Mail',
                            tblUserCreatedBy as 'Created By',
                            tblUserCreatedDateTime as 'Created Date',
                            tblUserEditedBy as 'Edited By',
                            tblUserEditedDateTime as 'Edited Date'
                    FROM tbluser";
            fillGridData(sql);
        }


        private void fillGridData(String sql)
        {
  
            dataSetUser.Clear();
            mySqlDataAdapter = new MySqlDataAdapter(sql, Functions.con);
            mySqlDataAdapter.Fill(dataSetUser);
            dataGridViewUser.DataSource = dataSetUser.Tables[0];
            dataGridViewUser.Refresh();
            Functions.con.Close();

            /*
            this.dataGridViewUser.DataSource = null;
            dataSetUser.Clear();
            dataGridViewUser.AutoGenerateColumns = true;
            if (con.State==ConnectionState.Closed) { con.Open(); }
            mySqlDataAdapter = new MySqlDataAdapter("SELECT * FROMtblfirstweight", con);
            mySqlDataAdapter.Fill(dataSetUser);
            dataGridViewUser.DataSource = dataSetUser.Tables[0];
            this.dataGridViewUser.Refresh();
            dataGridViewUser.Columns[0].Visible = false;
            con.Close();
            */
        }

        private void btnSaveUser_Click(object sender, EventArgs e)
        {
            if (mode == "new")
            {
                try
                {
                    if (tabControl1.SelectedTab == tabUser)
                    {
                        string sql = @"INSERT INTO tbluser(
                            tblUserName,
                            tblUserStatus, 
                            tblUserPassword,
                            tblUserPasswordExpiryDate,
                            tblUserLocation,
                            tblUserRightsLevel,
                            tblUserEmail,
                            tblUserCreatedBy,
                            tblUserCreatedDateTime,
                            tblUserEditedBy,
                            tblUserEditedDateTime
                             ) VALUES ( @val2, @val3, @val4, @val5, @val6, @val7, @val8, "+LoginInfo.UserID+ 
                            ", now(), " + LoginInfo.UserID + ", now())";

                        MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
                        if (Functions.con.State==ConnectionState.Closed) { Functions.con.Open(); }
                        cmd.Parameters.AddWithValue("@val2", txtUserName.Text);
                        cmd.Parameters.AddWithValue("@val3", cmbUserStatus.Text);
                        cmd.Parameters.AddWithValue("@val4", txtPass1.Text);
                        cmd.Parameters.AddWithValue("@val5", datePassExp.Value);
                        cmd.Parameters.AddWithValue("@val6", cmbUserLoca.Text);
                        cmd.Parameters.AddWithValue("@val7", cmbUserLvl.Text);
                        cmd.Parameters.AddWithValue("@val8", txtEmail.Text);
                        cmd.ExecuteNonQuery();
                        dataGridViewUser.Refresh();
                        Functions.con.Close();
                        viewTbpUser();
                        initilizeUserTab();
                    }

                    if (tabControl1.SelectedTab == tabLevels)
                    {
                        string sql = @"INSERT INTO tbluserlevel(
                                    tblUserlevelCode,
                                    tblUserAccessTable,
                                    tblUserTableView,
                                    tblUserTableNew,
                                    tblUserTableEdit
                                    ) VALUES ( @val2, @val3, @val4, @val5, @val6)";

                        MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
                        if (Functions.con.State==ConnectionState.Closed) { Functions.con.Open(); }
                        cmd.Parameters.AddWithValue("@val2", cmbLevel.Text);
                        cmd.Parameters.AddWithValue("@val3", cmbTables.Text);
                        cmd.Parameters.AddWithValue("@val4", chkView.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@val5", chkNew.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@val6", chkEdit.Checked ? 1 : 0);
                        cmd.ExecuteNonQuery();
                        Functions.con.Close();

                        datagridfillPermission(@"SELECT 
                            tblUserlevelCode as 'Level',
                            tblUserAccessTable as 'Table', 
                            tblUserTableView as 'View',
                            tblUserTableNew as 'New',
                            tblUserTableEdit as 'Edit'
                           FROM tbluserlevel");
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }
            if (mode == "edit")
            {
                try
                {
                    if (tabControl1.SelectedTab == tabUser)
                    {
                        string sql = @"UPDATE tbluser SET
                            tblUserName                 = @val2,
                            tblUserStatus               = @val3, 
                            tblUserPassword             = @val4,
                            tblUserPasswordExpiryDate   = @val5,
                            tblUserLocation             = @val6,
                            tblUserRightsLevel          = @val7,
                            tblUserEmail                = @val8,
                            tblUserEditedBy             = @val9,        
                            tblUserEditedDateTime       = now()
                            WHERE idtblUser = " + cmbId.Text;

                        MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
                        if (Functions.con.State==ConnectionState.Closed) { Functions.con.Open(); }
                        cmd.Parameters.AddWithValue("@val2", txtUserName.Text);
                        cmd.Parameters.AddWithValue("@val3", cmbUserStatus.Text);
                        cmd.Parameters.AddWithValue("@val4", txtPass1.Text);
                        cmd.Parameters.AddWithValue("@val5", datePassExp.Value);
                        cmd.Parameters.AddWithValue("@val6", cmbUserLoca.Text);
                        cmd.Parameters.AddWithValue("@val7", cmbUserLvl.Text);
                        cmd.Parameters.AddWithValue("@val8", txtEmail.Text);
                        cmd.Parameters.AddWithValue("@val9", LoginInfo.UserID);
                        cmd.ExecuteNonQuery();
                        dataGridViewUser.Refresh();
                        Functions.con.Close();
                        viewTbpUser();
                        initilizeUserTab();
                    }

                    if (tabControl1.SelectedTab == tabLevels)
                    {
                        string sql = @"INSERT INTO tbluserlevel(
                                    tblUserlevelCode,
                                    tblUserAccessTable,
                                    tblUserTableView,
                                    tblUserTableNew,
                                    tblUserTableEdit
                                    ) VALUES ( @val2, @val3, @val4, @val5, @val6)";

                        MySqlCommand cmd = new MySqlCommand(sql, Functions.con);
                        if (Functions.con.State==ConnectionState.Closed) { Functions.con.Open(); }
                        cmd.Parameters.AddWithValue("@val2", cmbLevel.Text);
                        cmd.Parameters.AddWithValue("@val3", cmbTables.Text);
                        cmd.Parameters.AddWithValue("@val4", chkView.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@val5", chkNew.Checked ? 1 : 0);
                        cmd.Parameters.AddWithValue("@val6", chkEdit.Checked ? 1 : 0);
                        cmd.ExecuteNonQuery();
                        Functions.con.Close();

                        datagridfillPermission(@"SELECT 
                            tblUserlevelCode as 'Level',
                            tblUserAccessTable as 'Table', 
                            tblUserTableView as 'View',
                            tblUserTableNew as 'New',
                            tblUserTableEdit as 'Edit'
                           FROM tbluserlevel");
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.ToString());
                }
            }


        }
        private void btnCancelUser_Click(object sender, EventArgs e)
        {
            if (tabControl1.SelectedTab == tabUser)
            {
                cmbId.Text = "";
                txtUserName.Text = "";
                cmbUserLoca.Text = "";
                cmbUserLvl.Text = "";
                txtEmail.Text = "";
                txtOldPass.Text = "";
                txtPass1.Text = "";
                txtPass2.Text = "";
                cmbUserStatus.Text = "";
            }
            if (tabControl1.SelectedTab == tabLevels)
            {
                cmbLevel.Text = "";
                cmbTables.Text = "";
                chkView.Checked = false;
                chkNew.Checked = false;
                chkEdit.Checked = false;
                chkDelete.Checked = false;

            }

        }


    }
}
