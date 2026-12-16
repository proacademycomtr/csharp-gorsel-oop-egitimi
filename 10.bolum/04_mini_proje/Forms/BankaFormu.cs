using System;
using System.Windows.Forms;

namespace BankaFormu
{
    public partial class BankaFormu : Form
    {
        private readonly BankaHesabi _hesap = new BankaHesabi("Ayşe", 1000m);

        public BankaFormu()
        {
            InitializeComponent();
            Guncelle();
        }

        private void btnYatir_Click(object sender, EventArgs e)
        {
            IslemYap(() => _hesap.ParaYatir(nudTutar.Value));
        }

        private void btnCek_Click(object sender, EventArgs e)
        {
            IslemYap(() => _hesap.ParaCek(nudTutar.Value));
        }

        private void IslemYap(Action islem)
        {
            try
            {
                islem();                       // kuralı sınıf uygular
                lblMesaj.ForeColor = System.Drawing.Color.Green;
                lblMesaj.Text = "İşlem tamam.";
            }
            catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
            {
                lblMesaj.ForeColor = System.Drawing.Color.Firebrick;
                lblMesaj.Text = ex.Message;
            }
            Guncelle();
        }

        private void Guncelle()
        {
            lblBakiye.Text = $"{_hesap.Bakiye:N2} TL";
            lstGecmis.Items.Clear();
            foreach (Islem i in _hesap.Gecmis)
                lstGecmis.Items.Add($"{i.Zaman:HH:mm:ss}  {i.Tur}  {i.Tutar:N2}  → {i.SonrakiBakiye:N2}");
        }
    }
}
