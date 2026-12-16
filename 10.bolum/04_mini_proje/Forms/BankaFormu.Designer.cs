namespace BankaFormu
{
    partial class BankaFormu
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblBakiye;
        private System.Windows.Forms.NumericUpDown nudTutar;
        private System.Windows.Forms.Button btnYatir;
        private System.Windows.Forms.Button btnCek;
        private System.Windows.Forms.ListBox lstGecmis;
        private System.Windows.Forms.Label lblMesaj;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblBakiye = new System.Windows.Forms.Label();
            this.nudTutar = new System.Windows.Forms.NumericUpDown();
            this.btnYatir = new System.Windows.Forms.Button();
            this.btnCek = new System.Windows.Forms.Button();
            this.lstGecmis = new System.Windows.Forms.ListBox();
            this.lblMesaj = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudTutar)).BeginInit();
            this.SuspendLayout();

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.Location = new System.Drawing.Point(18, 15);
            this.lblBaslik.Text = "Banka Hesabı";

            this.lblBakiye.AutoSize = true;
            this.lblBakiye.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblBakiye.Location = new System.Drawing.Point(18, 45);
            this.lblBakiye.Text = "0,00 TL";

            this.nudTutar.DecimalPlaces = 2;
            this.nudTutar.Maximum = 1000000;
            this.nudTutar.Increment = 50;
            this.nudTutar.Location = new System.Drawing.Point(20, 100);
            this.nudTutar.Size = new System.Drawing.Size(150, 23);
            this.nudTutar.Value = 100;

            this.btnYatir.Location = new System.Drawing.Point(185, 98);
            this.btnYatir.Size = new System.Drawing.Size(100, 30);
            this.btnYatir.Text = "Yatır";
            this.btnYatir.Click += new System.EventHandler(this.btnYatir_Click);

            this.btnCek.Location = new System.Drawing.Point(295, 98);
            this.btnCek.Size = new System.Drawing.Size(100, 30);
            this.btnCek.Text = "Çek";
            this.btnCek.Click += new System.EventHandler(this.btnCek_Click);

            this.lblMesaj.AutoSize = true;
            this.lblMesaj.Location = new System.Drawing.Point(20, 135);
            this.lblMesaj.Text = "";

            this.lstGecmis.Location = new System.Drawing.Point(20, 165);
            this.lstGecmis.Size = new System.Drawing.Size(375, 150);

            this.ClientSize = new System.Drawing.Size(420, 340);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.lblBakiye);
            this.Controls.Add(this.nudTutar);
            this.Controls.Add(this.btnYatir);
            this.Controls.Add(this.btnCek);
            this.Controls.Add(this.lblMesaj);
            this.Controls.Add(this.lstGecmis);
            this.Text = "Banka";
            this.ResumeLayout(false);
            this.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTutar)).EndInit();
        }
    }
}
