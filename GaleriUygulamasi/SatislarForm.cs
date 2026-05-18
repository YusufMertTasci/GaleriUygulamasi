using System;
using System.Linq;
using System.Windows.Forms;

namespace GaleriUygulamasi
{
    public partial class SatislarForm : Form
    {
        
        GaleriContext db = new GaleriContext();

        public SatislarForm()
        {
            InitializeComponent();
        }

        private void Listele()
        {
            dgvSatislar.DataSource = db.Satislar.ToList();
        }

        private void SatislarForm_Load(object sender, EventArgs e)
        {
            
            cmbAraclar.DataSource = db.Araclar.ToList();
            cmbAraclar.DisplayMember = "Plaka";
            cmbAraclar.ValueMember = "AracID";

            
            cmbMusteriler.DataSource = db.Musteriler.ToList();
            cmbMusteriler.DisplayMember = "AdSoyad";
            cmbMusteriler.ValueMember = "MusteriID";

            Listele();
        }

        private void btnSatisYap_Click(object sender, EventArgs e)
        {
            if (txtFiyat.Text == "")
            {
                MessageBox.Show("Lütfen satış fiyatını girin!");
                return;
            }

            try
            {
                Satis s = new Satis();

                s.AracID = (int)cmbAraclar.SelectedValue;
                s.MusteriID = (int)cmbMusteriler.SelectedValue;
                s.SatisFiyati = Convert.ToInt32(txtFiyat.Text.Trim());
                s.SatisTarihi = DateTime.Now;

                db.Satislar.Add(s);
                db.SaveChanges();

                MessageBox.Show("Satış işlemi başarıyla tamamlandı!");

                txtFiyat.Clear();
                Listele();
            }
            catch (Exception hata)
            {
                MessageBox.Show("Hata oluştu: " + hata.Message);
            }
        }
    }
}
