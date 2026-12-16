namespace HesapMakinesi
{
    partial class HesapMakinesiForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtSayi1;
        private System.Windows.Forms.TextBox txtSayi2;
        private System.Windows.Forms.ComboBox cmbIslem;
        private System.Windows.Forms.Button btnHesapla;
        private System.Windows.Forms.Button btnTemizle;
        private System.Windows.Forms.Label lblSonuc;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtSayi1 = new System.Windows.Forms.TextBox();
            this.txtSayi2 = new System.Windows.Forms.TextBox();
            this.cmbIslem = new System.Windows.Forms.ComboBox();
            this.btnHesapla = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.lblSonuc = new System.Windows.Forms.Label();
            this.SuspendLayout();

            this.txtSayi1.Location = new System.Drawing.Point(20, 20);
            this.txtSayi1.Size = new System.Drawing.Size(110, 23);

            this.cmbIslem.Location = new System.Drawing.Point(140, 20);
            this.cmbIslem.Size = new System.Drawing.Size(60, 23);
            this.cmbIslem.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIslem.Items.AddRange(new object[] { "+", "-", "*", "/" });
            this.cmbIslem.SelectedIndex = 0;   // varsayılan: toplama

            this.txtSayi2.Location = new System.Drawing.Point(210, 20);
            this.txtSayi2.Size = new System.Drawing.Size(110, 23);

            this.btnHesapla.Location = new System.Drawing.Point(20, 60);
            this.btnHesapla.Size = new System.Drawing.Size(150, 32);
            this.btnHesapla.Text = "Hesapla";
            this.btnHesapla.Click += new System.EventHandler(this.btnHesapla_Click);

            this.btnTemizle.Location = new System.Drawing.Point(180, 60);
            this.btnTemizle.Size = new System.Drawing.Size(140, 32);
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.lblSonuc.AutoSize = true;
            this.lblSonuc.Location = new System.Drawing.Point(20, 110);
            this.lblSonuc.Text = "Sonuç:";

            this.ClientSize = new System.Drawing.Size(360, 160);
            this.Controls.Add(this.txtSayi1);
            this.Controls.Add(this.cmbIslem);
            this.Controls.Add(this.txtSayi2);
            this.Controls.Add(this.btnHesapla);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.lblSonuc);
            this.Name = "HesapMakinesiForm";
            this.Text = "Hesap Makinesi";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
