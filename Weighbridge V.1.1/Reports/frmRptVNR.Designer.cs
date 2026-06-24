namespace Weighbridge_V._1._0.Reports
{
    partial class frmRptVNR
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmRptVNR));
            this.metroLabel1 = new MetroFramework.Controls.MetroLabel();
            this.metroComboBox1 = new MetroFramework.Controls.MetroComboBox();
            this.metroPanel1 = new MetroFramework.Controls.MetroPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblClk8 = new System.Windows.Forms.Label();
            this.lblClk7 = new System.Windows.Forms.Label();
            this.lblClk6 = new System.Windows.Forms.Label();
            this.lblClk2 = new System.Windows.Forms.Label();
            this.lblClk4 = new System.Windows.Forms.Label();
            this.lblClk5 = new System.Windows.Forms.Label();
            this.lblClk3 = new System.Windows.Forms.Label();
            this.lblClk1 = new System.Windows.Forms.Label();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.btnPrint = new MetroFramework.Controls.MetroButton();
            this.btnCancel = new MetroFramework.Controls.MetroButton();
            this.crystalReportViewer1 = new CrystalDecisions.Windows.Forms.CrystalReportViewer();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.dataSet11 = new Weighbridge_V._1._0.DataSet1();
            this.metroPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataSet11)).BeginInit();
            this.SuspendLayout();
            // 
            // metroLabel1
            // 
            this.metroLabel1.AutoSize = true;
            this.metroLabel1.Location = new System.Drawing.Point(21, 14);
            this.metroLabel1.Name = "metroLabel1";
            this.metroLabel1.Size = new System.Drawing.Size(64, 19);
            this.metroLabel1.TabIndex = 1;
            this.metroLabel1.Text = "Ticket No";
            // 
            // metroComboBox1
            // 
            this.metroComboBox1.FormattingEnabled = true;
            this.metroComboBox1.ItemHeight = 23;
            this.metroComboBox1.Location = new System.Drawing.Point(134, 14);
            this.metroComboBox1.Name = "metroComboBox1";
            this.metroComboBox1.Size = new System.Drawing.Size(198, 29);
            this.metroComboBox1.TabIndex = 2;
            this.metroComboBox1.UseSelectable = true;
            this.metroComboBox1.SelectedIndexChanged += new System.EventHandler(this.metroComboBox1_SelectedIndexChanged);
            // 
            // metroPanel1
            // 
            this.metroPanel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.metroPanel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("metroPanel1.BackgroundImage")));
            this.metroPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.metroPanel1.Controls.Add(this.panel1);
            this.metroPanel1.Controls.Add(this.pictureBox3);
            this.metroPanel1.Controls.Add(this.btnPrint);
            this.metroPanel1.Controls.Add(this.btnCancel);
            this.metroPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.metroPanel1.HorizontalScrollbarBarColor = true;
            this.metroPanel1.HorizontalScrollbarHighlightOnWheel = false;
            this.metroPanel1.HorizontalScrollbarSize = 10;
            this.metroPanel1.Location = new System.Drawing.Point(20, 60);
            this.metroPanel1.Name = "metroPanel1";
            this.metroPanel1.Size = new System.Drawing.Size(760, 46);
            this.metroPanel1.TabIndex = 27;
            this.metroPanel1.VerticalScrollbarBarColor = true;
            this.metroPanel1.VerticalScrollbarHighlightOnWheel = false;
            this.metroPanel1.VerticalScrollbarSize = 10;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Black;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.panel1.Controls.Add(this.lblClk8);
            this.panel1.Controls.Add(this.lblClk7);
            this.panel1.Controls.Add(this.lblClk6);
            this.panel1.Controls.Add(this.lblClk2);
            this.panel1.Controls.Add(this.lblClk4);
            this.panel1.Controls.Add(this.lblClk5);
            this.panel1.Controls.Add(this.lblClk3);
            this.panel1.Controls.Add(this.lblClk1);
            this.panel1.Location = new System.Drawing.Point(923, 1);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(160, 34);
            this.panel1.TabIndex = 32;
            this.panel1.Visible = false;
            // 
            // lblClk8
            // 
            this.lblClk8.AutoSize = true;
            this.lblClk8.Font = new System.Drawing.Font("Microsoft Sans Serif", 5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClk8.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblClk8.Location = new System.Drawing.Point(32, 21);
            this.lblClk8.Name = "lblClk8";
            this.lblClk8.Size = new System.Drawing.Size(6, 7);
            this.lblClk8.TabIndex = 7;
            this.lblClk8.Text = ":";
            // 
            // lblClk7
            // 
            this.lblClk7.AutoSize = true;
            this.lblClk7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClk7.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblClk7.Location = new System.Drawing.Point(130, 10);
            this.lblClk7.Name = "lblClk7";
            this.lblClk7.Size = new System.Drawing.Size(11, 13);
            this.lblClk7.TabIndex = 6;
            this.lblClk7.Text = ":";
            // 
            // lblClk6
            // 
            this.lblClk6.AutoSize = true;
            this.lblClk6.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClk6.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblClk6.Location = new System.Drawing.Point(5, 5);
            this.lblClk6.Name = "lblClk6";
            this.lblClk6.Size = new System.Drawing.Size(11, 13);
            this.lblClk6.TabIndex = 5;
            this.lblClk6.Text = ":";
            // 
            // lblClk2
            // 
            this.lblClk2.AutoSize = true;
            this.lblClk2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClk2.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblClk2.Location = new System.Drawing.Point(62, 3);
            this.lblClk2.Name = "lblClk2";
            this.lblClk2.Size = new System.Drawing.Size(13, 17);
            this.lblClk2.TabIndex = 4;
            this.lblClk2.Text = ":";
            // 
            // lblClk4
            // 
            this.lblClk4.AutoSize = true;
            this.lblClk4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClk4.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblClk4.Location = new System.Drawing.Point(94, 3);
            this.lblClk4.Name = "lblClk4";
            this.lblClk4.Size = new System.Drawing.Size(13, 17);
            this.lblClk4.TabIndex = 3;
            this.lblClk4.Text = ":";
            // 
            // lblClk5
            // 
            this.lblClk5.AutoSize = true;
            this.lblClk5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClk5.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblClk5.Location = new System.Drawing.Point(102, 4);
            this.lblClk5.Name = "lblClk5";
            this.lblClk5.Size = new System.Drawing.Size(13, 17);
            this.lblClk5.TabIndex = 2;
            this.lblClk5.Text = ":";
            // 
            // lblClk3
            // 
            this.lblClk3.AutoSize = true;
            this.lblClk3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClk3.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblClk3.Location = new System.Drawing.Point(71, 4);
            this.lblClk3.Name = "lblClk3";
            this.lblClk3.Size = new System.Drawing.Size(13, 17);
            this.lblClk3.TabIndex = 1;
            this.lblClk3.Text = ":";
            // 
            // lblClk1
            // 
            this.lblClk1.AutoSize = true;
            this.lblClk1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblClk1.ForeColor = System.Drawing.Color.DeepSkyBlue;
            this.lblClk1.Location = new System.Drawing.Point(38, 4);
            this.lblClk1.Name = "lblClk1";
            this.lblClk1.Size = new System.Drawing.Size(13, 17);
            this.lblClk1.TabIndex = 0;
            this.lblClk1.Text = ":";
            // 
            // pictureBox3
            // 
            this.pictureBox3.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pictureBox3.BackgroundImage")));
            this.pictureBox3.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pictureBox3.Location = new System.Drawing.Point(1125, 2);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(113, 31);
            this.pictureBox3.TabIndex = 30;
            this.pictureBox3.TabStop = false;
            // 
            // btnPrint
            // 
            this.btnPrint.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnPrint.BackgroundImage")));
            this.btnPrint.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPrint.Location = new System.Drawing.Point(30, 2);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(30, 30);
            this.btnPrint.TabIndex = 17;
            this.btnPrint.UseSelectable = true;
            this.btnPrint.Click += new System.EventHandler(this.btnPrint_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("btnCancel.BackgroundImage")));
            this.btnCancel.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnCancel.Location = new System.Drawing.Point(1, 2);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(30, 30);
            this.btnCancel.TabIndex = 12;
            this.btnCancel.UseSelectable = true;
            // 
            // crystalReportViewer1
            // 
            this.crystalReportViewer1.ActiveViewIndex = -1;
            this.crystalReportViewer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.crystalReportViewer1.Cursor = System.Windows.Forms.Cursors.Default;
            this.crystalReportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.crystalReportViewer1.Location = new System.Drawing.Point(0, 0);
            this.crystalReportViewer1.Name = "crystalReportViewer1";
            this.crystalReportViewer1.Size = new System.Drawing.Size(760, 255);
            this.crystalReportViewer1.TabIndex = 28;
            this.crystalReportViewer1.ToolPanelView = CrystalDecisions.Windows.Forms.ToolPanelViewType.None;
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(20, 106);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.metroComboBox1);
            this.splitContainer1.Panel1.Controls.Add(this.metroLabel1);
            // 
            // splitContainer1.Panel2
            // 
           // this.splitContainer1.Panel2.Controls.Add(this.crystalReportViewer1);
            this.splitContainer1.Size = new System.Drawing.Size(760, 324);
            this.splitContainer1.SplitterDistance = 65;
            this.splitContainer1.TabIndex = 29;
            // 
            // dataSet11
            // 
            this.dataSet11.DataSetName = "DataSet1";
            this.dataSet11.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // frmRptVNR
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.metroPanel1);
            this.Name = "frmRptVNR";
            this.Text = "Vehicle No Reports.";
            this.Load += new System.EventHandler(this.frmRptVNR_Load);
            this.metroPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataSet11)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroLabel metroLabel1;
        private MetroFramework.Controls.MetroComboBox metroComboBox1;
        private MetroFramework.Controls.MetroPanel metroPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblClk8;
        private System.Windows.Forms.Label lblClk7;
        private System.Windows.Forms.Label lblClk6;
        private System.Windows.Forms.Label lblClk2;
        private System.Windows.Forms.Label lblClk4;
        private System.Windows.Forms.Label lblClk5;
        private System.Windows.Forms.Label lblClk3;
        private System.Windows.Forms.Label lblClk1;
        private System.Windows.Forms.PictureBox pictureBox3;
        private MetroFramework.Controls.MetroButton btnPrint;
        private MetroFramework.Controls.MetroButton btnCancel;
        private CrystalDecisions.Windows.Forms.CrystalReportViewer crystalReportViewer1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private DataSet1 dataSet11;
    }
}