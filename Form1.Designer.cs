namespace Soru1_TopluTasima
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbArac = new System.Windows.Forms.ComboBox();
            this.lblBilgi = new System.Windows.Forms.Label();
            this.btnYolcu = new System.Windows.Forms.Button();
            this.lstIslem = new System.Windows.Forms.ListBox();
            this.lblBaslik = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // cmbArac
            this.cmbArac.Name = "cmbArac";
            this.cmbArac.Location = new System.Drawing.Point(20, 90);
            this.cmbArac.Size = new System.Drawing.Size(360, 23);
            this.cmbArac.TabIndex = 0;
            this.cmbArac.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbArac.SelectedIndexChanged += new System.EventHandler(this.cmbArac_SelectedIndexChanged);
            // lblBilgi
            this.lblBilgi.Name = "lblBilgi";
            this.lblBilgi.Location = new System.Drawing.Point(20, 130);
            this.lblBilgi.Size = new System.Drawing.Size(360, 80);
            this.lblBilgi.TabIndex = 1;
            this.lblBilgi.Text = "Araç bilgisi";
            // btnYolcu
            this.btnYolcu.Name = "btnYolcu";
            this.btnYolcu.Location = new System.Drawing.Point(20, 215);
            this.btnYolcu.Size = new System.Drawing.Size(360, 40);
            this.btnYolcu.TabIndex = 2;
            this.btnYolcu.Text = "Yolcu Al";
            this.btnYolcu.Click += new System.EventHandler(this.YolcuTikla);
            // lstIslem
            this.lstIslem.Name = "lstIslem";
            this.lstIslem.Location = new System.Drawing.Point(20, 270);
            this.lstIslem.Size = new System.Drawing.Size(360, 160);
            this.lstIslem.TabIndex = 3;
            this.lstIslem.HorizontalScrollbar = true;
            this.cmbArac.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBilgi.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBilgi.BackColor = System.Drawing.Color.White;
            this.lblBilgi.Padding = new System.Windows.Forms.Padding(10, 4, 0, 0);
            this.btnYolcu.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.btnYolcu.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnYolcu.FlatAppearance.BorderSize = 0;
            this.btnYolcu.BackColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.btnYolcu.ForeColor = System.Drawing.Color.White;
            this.btnYolcu.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnYolcu.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lstIslem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lstIslem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            // lblBaslik
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Location = new System.Drawing.Point(0, 0);
            this.lblBaslik.Size = new System.Drawing.Size(400, 70);
            this.lblBaslik.Text = "🚌 Toplu Taşıma Sistemi 🚇";
            this.lblBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.BackColor = System.Drawing.Color.FromArgb(31, 78, 121);
            this.lblBaslik.ForeColor = System.Drawing.Color.White;
            // Form1
            this.BackColor = System.Drawing.Color.FromArgb(241, 244, 249);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 450);
            this.Controls.Add(this.cmbArac);
            this.Controls.Add(this.lblBilgi);
            this.Controls.Add(this.btnYolcu);
            this.Controls.Add(this.lstIslem);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Belediye Toplu Taşıma Sistemi";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.ComboBox cmbArac;
        private System.Windows.Forms.Label lblBilgi;
        private System.Windows.Forms.Button btnYolcu;
        private System.Windows.Forms.ListBox lstIslem;
    }
}
