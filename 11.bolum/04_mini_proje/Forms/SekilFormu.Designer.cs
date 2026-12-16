namespace SekilStudyoFormu
{
    partial class SekilFormu
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.ComboBox cmbTur;
        private System.Windows.Forms.NumericUpDown nud1, nud2, nud3;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.ListBox lstSekiller;
        private System.Windows.Forms.Label lblMesaj, lblToplam, lblEnBuyuk;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cmbTur = new System.Windows.Forms.ComboBox();
            this.nud1 = new System.Windows.Forms.NumericUpDown();
            this.nud2 = new System.Windows.Forms.NumericUpDown();
            this.nud3 = new System.Windows.Forms.NumericUpDown();
            this.btnEkle = new System.Windows.Forms.Button();
            this.lstSekiller = new System.Windows.Forms.ListBox();
            this.lblMesaj = new System.Windows.Forms.Label();
            this.lblToplam = new System.Windows.Forms.Label();
            this.lblEnBuyuk = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nud1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud3)).BeginInit();
            this.SuspendLayout();

            this.cmbTur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTur.Items.AddRange(new object[] { "Daire", "Dikdörtgen", "Üçgen" });
            this.cmbTur.Location = new System.Drawing.Point(20, 20);
            this.cmbTur.Size = new System.Drawing.Size(120, 23);

            this.nud1.Location = new System.Drawing.Point(150, 20);
            this.nud1.Maximum = 1000;
            this.nud1.Value = 3;
            this.nud1.Size = new System.Drawing.Size(70, 23);
            this.nud2.Location = new System.Drawing.Point(230, 20);
            this.nud2.Maximum = 1000;
            this.nud2.Value = 4;
            this.nud2.Size = new System.Drawing.Size(70, 23);
            this.nud3.Location = new System.Drawing.Point(310, 20);
            this.nud3.Maximum = 1000;
            this.nud3.Value = 5;
            this.nud3.Size = new System.Drawing.Size(70, 23);

            this.btnEkle.Location = new System.Drawing.Point(390, 18);
            this.btnEkle.Size = new System.Drawing.Size(80, 28);
            this.btnEkle.Text = "Ekle";
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);

            this.lblMesaj.AutoSize = true;
            this.lblMesaj.Location = new System.Drawing.Point(20, 55);
            this.lblMesaj.Text = "";

            this.lstSekiller.Location = new System.Drawing.Point(20, 85);
            this.lstSekiller.Size = new System.Drawing.Size(450, 180);

            this.lblToplam.AutoSize = true;
            this.lblToplam.Location = new System.Drawing.Point(20, 280);
            this.lblToplam.Text = "Toplam alan: 0";

            this.lblEnBuyuk.AutoSize = true;
            this.lblEnBuyuk.Location = new System.Drawing.Point(20, 305);
            this.lblEnBuyuk.Text = "En büyük: -";

            this.ClientSize = new System.Drawing.Size(500, 345);
            this.Controls.Add(this.cmbTur);
            this.Controls.Add(this.nud1);
            this.Controls.Add(this.nud2);
            this.Controls.Add(this.nud3);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.lblMesaj);
            this.Controls.Add(this.lstSekiller);
            this.Controls.Add(this.lblToplam);
            this.Controls.Add(this.lblEnBuyuk);
            this.Text = "Şekil Stüdyosu";
            this.ResumeLayout(false);
            this.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud3)).EndInit();
        }
    }
}
