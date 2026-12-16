using System;
using System.Windows.Forms;

namespace PersonelFormu
{
    public partial class PersonelForm : Form
    {
        private Personel _personel;   // form, bir NESNE tutuyor

        public PersonelForm()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            try
            {
                // Sınıfın kuralları burada devreye girer.
                _personel = new Personel(txtAd.Text, (int)nudYas.Value);

                lblSonuc.Text = $"Kaydedildi: {_personel.Ad} ({_personel.Yas})";
                lblSonuc.ForeColor = System.Drawing.Color.Green;
            }
            catch (ArgumentException ex)
            {
                // Sınıfın fırlattığı anlamlı mesajı kullanıcıya göster.
                MessageBox.Show(ex.Message, "Hatalı giriş",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }

    // Form içinde kullanılan basit sınıf.
    public class Personel
    {
        private string _ad;
        private int _yas;

        public Personel(string ad, int yas)
        {
            Ad = ad;
            Yas = yas;
        }

        public string Ad
        {
            get => _ad;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Ad boş olamaz.");
                _ad = value.Trim();
            }
        }

        public int Yas
        {
            get => _yas;
            set
            {
                if (value < 0 || value > 120)
                    throw new ArgumentException("Yaş 0-120 arasında olmalı.");
                _yas = value;
            }
        }
    }
}
