using System;
using System.Windows.Forms;

namespace Kontroller
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Düğmenin Click olayına Designer.cs içinde bağlanmış metot.
        private void btnTopla_Click(object sender, EventArgs e)
        {
            // Basit sürüm: hatalı girişte program çöker.
            // Bölüm 13'te bunu int.TryParse + try/catch ile güvenli hale getireceğiz.
            int sayi1 = Convert.ToInt32(txtSayi1.Text);
            int sayi2 = Convert.ToInt32(txtSayi2.Text);

            lblSonuc.Text = "Sonuç: " + (sayi1 + sayi2);
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtSayi1.Clear();
            txtSayi2.Clear();
            lblSonuc.Text = "Sonuç:";
            txtSayi1.Focus();   // imleci ilk kutuya taşı
        }
    }
}
