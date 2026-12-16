namespace PersonelFormu
{
    partial class PersonelForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblAd;
        private System.Windows.Forms.Label lblYas;
        private System.Windows.Forms.Label lblSonuc;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.NumericUpDown nudYas;
        private System.Windows.Forms.Button btnKaydet;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblAd = new System.Windows.Forms.Label();
            this.lblYas = new System.Windows.Forms.Label();
            this.lblSonuc = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.nudYas = new System.Windows.Forms.NumericUpDown();
            this.btnKaydet = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.nudYas)).BeginInit();
            this.SuspendLayout();

            this.lblAd.AutoSize = true;
            this.lblAd.Location = new System.Drawing.Point(20, 25);
            this.lblAd.Text = "Ad Soyad:";

            this.txtAd.Location = new System.Drawing.Point(120, 22);
            this.txtAd.Size = new System.Drawing.Size(200, 23);

            this.lblYas.AutoSize = true;
            this.lblYas.Location = new System.Drawing.Point(20, 60);
            this.lblYas.Text = "Yaş:";

            this.nudYas.Location = new System.Drawing.Point(120, 58);
            this.nudYas.Maximum = 150;
            this.nudYas.Minimum = 0;
            this.nudYas.Value = 20;
            this.nudYas.Size = new System.Drawing.Size(80, 23);

            this.btnKaydet.Location = new System.Drawing.Point(20, 95);
            this.btnKaydet.Size = new System.Drawing.Size(300, 32);
            this.btnKaydet.Text = "Kaydet";
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);

            this.lblSonuc.AutoSize = true;
            this.lblSonuc.Location = new System.Drawing.Point(20, 140);
            this.lblSonuc.Text = "(kayıt sonucu burada)";

            this.ClientSize = new System.Drawing.Size(360, 190);
            this.Controls.Add(this.lblAd);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.lblYas);
            this.Controls.Add(this.nudYas);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.lblSonuc);
            this.Text = "Personel Kayıt";
            this.ResumeLayout(false);
            this.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudYas)).EndInit();
        }
    }
}
