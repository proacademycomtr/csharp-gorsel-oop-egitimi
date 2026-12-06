using System;
using System.Windows.Forms;

namespace IlkForm
{
    // partial: Formun görsel kısmı (Designer.cs) ile kod kısmı (bu dosya) ayrı tutulur.
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();   // Designer.cs içindeki kontrolleri oluşturur.
        }

        // OLAY METODU: düğmeye tıklandığında çalışır.
        // İsmi serbesttir; önemli olan Designer.cs içinde Click olayına bağlanmış olmasıdır.
        private void btnSelam_Click(object sender, EventArgs e)
        {
            // sender: olayı tetikleyen kontrol (burada btnSelam)
            // e     : olayla ilgili ek bilgi (tıklamada genellikle boştur)
            lblMesaj.Text = "Merhaba " + txtAd.Text + "!";
        }
    }
}
