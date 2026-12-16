using System;
using System.Windows.Forms;

namespace SekilStudyoFormu
{
    public partial class SekilFormu : Form
    {
        private readonly SekilStudyo _studyo = new SekilStudyo();

        public SekilFormu()
        {
            InitializeComponent();
            cmbTur.SelectedIndex = 0;
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                Sekil yeni = cmbTur.SelectedIndex switch
                {
                    0 => new Daire((double)nud1.Value),
                    1 => new Dikdortgen((double)nud1.Value, (double)nud2.Value),
                    _ => new Ucgen((double)nud1.Value, (double)nud2.Value, (double)nud3.Value)
                };

                _studyo.Ekle(yeni);
                lblMesaj.ForeColor = System.Drawing.Color.Green;
                lblMesaj.Text = $"{yeni.Ad} eklendi.";
                Yenile();
            }
            catch (ArgumentException ex)
            {
                lblMesaj.ForeColor = System.Drawing.Color.Firebrick;
                lblMesaj.Text = ex.Message;
            }
        }

        private void Yenile()
        {
            lstSekiller.Items.Clear();
            foreach (Sekil s in _studyo.Sekiller)
                lstSekiller.Items.Add(s.Tanit());

            lblToplam.Text = $"Toplam alan: {_studyo.ToplamAlan():N2}";
            lblEnBuyuk.Text = _studyo.EnBuyuk() is Sekil en
                ? $"En büyük: {en.Ad} ({en.Alan():N2})"
                : "En büyük: -";
        }
    }
}
