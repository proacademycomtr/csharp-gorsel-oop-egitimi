namespace IlkForm
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.Label lblMesaj;
        private System.Windows.Forms.TextBox txtAd;
        private System.Windows.Forms.Button btnSelam;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.lblMesaj = new System.Windows.Forms.Label();
            this.txtAd = new System.Windows.Forms.TextBox();
            this.btnSelam = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Location = new System.Drawing.Point(20, 20);
            this.lblBaslik.Text = "Adınızı yazın:";

            this.txtAd.Location = new System.Drawing.Point(20, 50);
            this.txtAd.Name = "txtAd";
            this.txtAd.Size = new System.Drawing.Size(200, 23);

            this.btnSelam.Location = new System.Drawing.Point(20, 85);
            this.btnSelam.Name = "btnSelam";
            this.btnSelam.Size = new System.Drawing.Size(200, 30);
            this.btnSelam.Text = "Selamla";
            this.btnSelam.UseVisualStyleBackColor = true;
            // OLAY BAĞLAMA: düğmenin Click olayına metodumuzu ekliyoruz.
            this.btnSelam.Click += new System.EventHandler(this.btnSelam_Click);

            this.lblMesaj.AutoSize = true;
            this.lblMesaj.Location = new System.Drawing.Point(20, 130);
            this.lblMesaj.Name = "lblMesaj";
            this.lblMesaj.Text = "(mesaj burada görünecek)";

            this.ClientSize = new System.Drawing.Size(320, 180);
            this.Controls.Add(this.lblBaslik);
            this.Controls.Add(this.txtAd);
            this.Controls.Add(this.btnSelam);
            this.Controls.Add(this.lblMesaj);
            this.Name = "Form1";
            this.Text = "İlk Formum";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
