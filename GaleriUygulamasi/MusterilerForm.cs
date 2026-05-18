using System;
using System.Linq;
using System.Windows.Forms;

namespace GaleriUygulamasi
{
    public partial class MusterilerForm : Form
    {
        
        GaleriContext db = new GaleriContext();

        public MusterilerForm()
        {
            InitializeComponent();
        }

        private void Listele()
        {
            dgvMusteriler.DataSource = db.Musteriler.ToList();
        }

        private void MusterilerForm_Load(object sender, EventArgs e)
        {
            Listele();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (txtAdSoyad.Text == "" || txtTelefon.Text == "")
            {
                MessageBox.Show("Lütfen Ad Soyad ve Telefon kısımlarını doldurun!");
                return;
            }

            
            Musteri m = new Musteri();
            m.AdSoyad = txtAdSoyad.Text;
            m.Telefon = txtTelefon.Text;

            db.Musteriler.Add(m);
            db.SaveChanges();

            MessageBox.Show("Müşteri sisteme başarıyla eklendi!");

            txtAdSoyad.Clear();
            txtTelefon.Clear();
            Listele();
        }
    }
}