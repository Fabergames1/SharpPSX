namespace ScePSX.UI
{
    partial class FrmAbout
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
            var resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmAbout));
            labver = new System.Windows.Forms.Label();
            label2 = new System.Windows.Forms.Label();
            textBox1 = new System.Windows.Forms.TextBox();
            label3 = new System.Windows.Forms.Label();
            linkLabel1 = new System.Windows.Forms.LinkLabel();
            SupportLink = new System.Windows.Forms.LinkLabel();
            labSupport = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // labver
            // 
            labver.AutoSize = true;
            labver.Font = new System.Drawing.Font("Microsoft YaHei UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 134);
            labver.Location = new System.Drawing.Point(62, 25);
            labver.Name = "labver";
            labver.Size = new System.Drawing.Size(185, 22);
            labver.TabIndex = 0;
            labver.Text = "SharpPSX Version 1.0";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new System.Drawing.Point(35, 158);
            label2.Name = "label2";
            label2.Size = new System.Drawing.Size(54, 15);
            label2.TabIndex = 1;
            label2.Text = "Creditos:";
            // 
            // textBox1
            // 
            textBox1.Font = new System.Drawing.Font("Times New Roman", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, 0);
            textBox1.Location = new System.Drawing.Point(34, 176);
            textBox1.Multiline = true;
            textBox1.Name = "textBox1";
            textBox1.ReadOnly = true;
            textBox1.Size = new System.Drawing.Size(257, 39);
            textBox1.TabIndex = 2;
            textBox1.Text = "Fabricio Perrone - 2025";
            textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label3
            // 
            label3.Location = new System.Drawing.Point(34, 47);
            label3.Name = "label3";
            label3.Size = new System.Drawing.Size(350, 49);
            label3.TabIndex = 3;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new System.Drawing.Point(35, 98);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new System.Drawing.Size(239, 15);
            linkLabel1.TabIndex = 4;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "https://github.com/Fabergames1/SharpPSX";
            linkLabel1.LinkClicked += Link_LinkClicked;
            // 
            // SupportLink
            // 
            SupportLink.AutoSize = true;
            SupportLink.Location = new System.Drawing.Point(35, 138);
            SupportLink.Name = "SupportLink";
            SupportLink.Size = new System.Drawing.Size(212, 15);
            SupportLink.TabIndex = 5;
            SupportLink.TabStop = true;
            SupportLink.Text = "fabriciodesenvolvedordeti@gmail.com";
            SupportLink.LinkClicked += SupportLink_Click;
            // 
            // labSupport
            // 
            labSupport.AutoSize = true;
            labSupport.Location = new System.Drawing.Point(35, 119);
            labSupport.Name = "labSupport";
            labSupport.Size = new System.Drawing.Size(39, 15);
            labSupport.TabIndex = 6;
            labSupport.Text = "Email:";
            // 
            // FrmAbout
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(318, 221);
            Controls.Add(labSupport);
            Controls.Add(SupportLink);
            Controls.Add(linkLabel1);
            Controls.Add(label3);
            Controls.Add(textBox1);
            Controls.Add(label2);
            Controls.Add(labver);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Icon = (System.Drawing.Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "FrmAbout";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "About";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label labver;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.LinkLabel linkLabel1;
        private System.Windows.Forms.LinkLabel SupportLink;
        private System.Windows.Forms.Label labSupport;
    }
}
