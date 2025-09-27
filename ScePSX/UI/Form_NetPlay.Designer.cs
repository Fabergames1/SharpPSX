namespace ScePSX.UI
{
    partial class FrmNetPlay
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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmNetPlay));
            btncli = new System.Windows.Forms.Button();
            tblocalip = new System.Windows.Forms.TextBox();
            label1 = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            tbsrvip = new System.Windows.Forms.TextBox();
            btnsrv = new System.Windows.Forms.Button();
            labhint = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // btncli
            // 
            btncli.Location = new System.Drawing.Point(157, 144);
            btncli.Name = "btncli";
            btncli.Size = new System.Drawing.Size(101, 26);
            btncli.TabIndex = 0;
            btncli.Text = Properties.Resources.FrmNetPlay_InitializeComponent_作为客户机启动;
            btncli.UseVisualStyleBackColor = true;
            btncli.Click += btncli_Click;
            // 
            // tblocalip
            // 
            tblocalip.Location = new System.Drawing.Point(25, 43);
            tblocalip.Name = "tblocalip";
            tblocalip.Size = new System.Drawing.Size(233, 23);
            tblocalip.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new System.Drawing.Point(25, 19);
            label1.Name = "label1";
            label1.Size = new System.Drawing.Size(68, 15);
            label1.TabIndex = 2;
            label1.Text = "As Server IP";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(25, 84);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(65, 15);
            label2.TabIndex = 3;
            label2.Text = "Connect IP";
            // 
            // tbsrvip
            // 
            tbsrvip.Location = new System.Drawing.Point(25, 107);
            tbsrvip.Name = "tbsrvip";
            tbsrvip.Size = new System.Drawing.Size(233, 23);
            tbsrvip.TabIndex = 4;
            // 
            // btnsrv
            // 
            btnsrv.Location = new System.Drawing.Point(25, 144);
            btnsrv.Name = "btnsrv";
            btnsrv.Size = new System.Drawing.Size(104, 26);
            btnsrv.TabIndex = 5;
            btnsrv.Text = Properties.Resources.FrmNetPlay_InitializeComponent_作为主机启动;
            btnsrv.UseVisualStyleBackColor = true;
            btnsrv.Click += btnsrv_Click;
            // 
            // labhint
            // 
            labhint.AutoSize = true;
            labhint.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
            labhint.Location = new System.Drawing.Point(25, 176);
            labhint.Name = "labhint";
            labhint.Size = new System.Drawing.Size(109, 19);
            labhint.TabIndex = 6;
            labhint.Text = "netplay closed";
            // 
            // FrmNetPlay
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(280, 199);
            Controls.Add(labhint);
            Controls.Add(btnsrv);
            Controls.Add(tbsrvip);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(tblocalip);
            Controls.Add(btncli);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FrmNetPlay";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "NetPlay";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btncli;
        private System.Windows.Forms.TextBox tblocalip;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox tbsrvip;
        private System.Windows.Forms.Button btnsrv;
        private System.Windows.Forms.Label labhint;
    }
}
