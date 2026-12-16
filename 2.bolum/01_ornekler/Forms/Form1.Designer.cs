namespace Kontroller
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblSayi1;
        private System.Windows.Forms.Label lblSayi2;
        private System.Windows.Forms.Label lblSonuc;
        private System.Windows.Forms.TextBox txtSayi1;
        private System.Windows.Forms.TextBox txtSayi2;
        private System.Windows.Forms.Button btnTopla;
        private System.Windows.Forms.Button btnTemizle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblSayi1 = new System.Windows.Forms.Label();
            this.lblSayi2 = new System.Windows.Forms.Label();
            this.lblSonuc = new System.Windows.Forms.Label();
            this.txtSayi1 = new System.Windows.Forms.TextBox();
            this.txtSayi2 = new System.Windows.Forms.TextBox();
            this.btnTopla = new System.Windows.Forms.Button();
            this.btnTemizle = new System.Windows.Forms.Button();
            this.SuspendLayout();

            this.lblSayi1.AutoSize = true;
            this.lblSayi1.Location = new System.Drawing.Point(20, 20);
            this.lblSayi1.Text = "1. sayı:";

            this.txtSayi1.Location = new System.Drawing.Point(100, 17);
            this.txtSayi1.Name = "txtSayi1";
            this.txtSayi1.Size = new System.Drawing.Size(150, 23);

            this.lblSayi2.AutoSize = true;
            this.lblSayi2.Location = new System.Drawing.Point(20, 55);
            this.lblSayi2.Text = "2. sayı:";

            this.txtSayi2.Location = new System.Drawing.Point(100, 52);
            this.txtSayi2.Name = "txtSayi2";
            this.txtSayi2.Size = new System.Drawing.Size(150, 23);

            this.btnTopla.Location = new System.Drawing.Point(20, 95);
            this.btnTopla.Name = "btnTopla";
            this.btnTopla.Size = new System.Drawing.Size(110, 32);
            this.btnTopla.Text = "Topla";
            this.btnTopla.Click += new System.EventHandler(this.btnTopla_Click);

            this.btnTemizle.Location = new System.Drawing.Point(140, 95);
            this.btnTemizle.Name = "btnTemizle";
            this.btnTemizle.Size = new System.Drawing.Size(110, 32);
            this.btnTemizle.Text = "Temizle";
            this.btnTemizle.Click += new System.EventHandler(this.btnTemizle_Click);

            this.lblSonuc.AutoSize = true;
            this.lblSonuc.Location = new System.Drawing.Point(20, 145);
            this.lblSonuc.Name = "lblSonuc";
            this.lblSonuc.Text = "Sonuç:";

            this.ClientSize = new System.Drawing.Size(300, 190);
            this.Controls.Add(this.lblSayi1);
            this.Controls.Add(this.txtSayi1);
            this.Controls.Add(this.lblSayi2);
            this.Controls.Add(this.txtSayi2);
            this.Controls.Add(this.btnTopla);
            this.Controls.Add(this.btnTemizle);
            this.Controls.Add(this.lblSonuc);
            this.Name = "Form1";
            this.Text = "İki Sayıyı Topla";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
