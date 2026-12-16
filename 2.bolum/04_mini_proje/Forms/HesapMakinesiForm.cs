using System;
using System.Windows.Forms;

namespace HesapMakinesi
{
    public partial class HesapMakinesiForm : Form
    {
        public HesapMakinesiForm()
        {
            InitializeComponent();
        }

        private void btnHesapla_Click(object sender, EventArgs e)
        {
            // TryParse: "abc" yazılırsa false döner, program çökmez.
            if (!double.TryParse(txtSayi1.Text, out double a) ||
                !double.TryParse(txtSayi2.Text, out double b))
            {
                MessageBox.Show("Lütfen iki kutuya da sayı girin.", "Hatalı giriş",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;   // metottan çık: işlem yapma
            }

            string islem = cmbIslem.Text;
            double sonuc;

            switch (islem)
            {
                case "+": sonuc = a + b; break;
                case "-": sonuc = a - b; break;
                case "*": sonuc = a * b; break;
                case "/":
                    if (b == 0)
                    {
                        MessageBox.Show("Sıfıra bölme yapılamaz.", "Uyarı",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                    sonuc = a / b;
                    break;
                default:
                    MessageBox.Show("Bir işlem seçin.");
                    return;
            }

            lblSonuc.Text = "Sonuç: " + sonuc.ToString("0.##");
        }

        private void btnTemizle_Click(object sender, EventArgs e)
        {
            txtSayi1.Clear();
            txtSayi2.Clear();
            lblSonuc.Text = "Sonuç:";
            txtSayi1.Focus();
        }
    }
}
