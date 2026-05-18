using System;
using System.Linq;
using System.Windows.Forms;

namespace GaleriUygulamasi
{
    public partial class Form1 : Form
    {
        
        GaleriContext db = new GaleriContext();

        
        int secilenId = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Listele();
        }

       
        private void Listele()
        {
            
            dgvAraclar.DataSource = db.Araclar.ToList();
        }

       
        private void btnEkle_Click(object sender, EventArgs e)
        {
            Arac p = new Arac(); 
            p.Marka = txtMarka.Text;
            p.Model = txtModel.Text;
            p.ModelYili = Convert.ToInt32(txtYil.Text);
            p.Plaka = txtPlaka.Text;
            p.AlisFiyati = Convert.ToInt32(txtFiyat.Text);
            p.Durum = txtDurum.Text;

            db.Araclar.Add(p);
            db.SaveChanges();

            MessageBox.Show("Araç eklendi!");
            Listele();
        }

        
        private void dgvAraclar_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            secilenId = Convert.ToInt32(dgvAraclar.CurrentRow.Cells[0].Value);
            txtMarka.Text = dgvAraclar.CurrentRow.Cells[1].Value.ToString();
            txtModel.Text = dgvAraclar.CurrentRow.Cells[2].Value.ToString();
            txtYil.Text = dgvAraclar.CurrentRow.Cells[3].Value.ToString();
            txtPlaka.Text = dgvAraclar.CurrentRow.Cells[4].Value.ToString();
            txtFiyat.Text = dgvAraclar.CurrentRow.Cells[5].Value.ToString();
            txtDurum.Text = dgvAraclar.CurrentRow.Cells[6].Value.ToString();
        }

        
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            
            Arac p = (from x in db.Araclar
                      where x.AracID == secilenId
                      select x).FirstOrDefault();

            if (p != null)
            {
                p.Marka = txtMarka.Text;
                p.Model = txtModel.Text;
                p.ModelYili = Convert.ToInt32(txtYil.Text);
                p.Plaka = txtPlaka.Text;
                p.AlisFiyati = Convert.ToInt32(txtFiyat.Text);
                p.Durum = txtDurum.Text;

                db.SaveChanges();
                MessageBox.Show("Araç güncellendi!");
                Listele();
            }
        }


       
        private void btnSil_Click(object sender, EventArgs e)
        {
           
            if (secilenId == 0)
            {
                MessageBox.Show("Lütfen önce tablodan silinecek araca ÇİFT TIKLAYIN!");
                return;
            }

            Arac p = (from x in db.Araclar
                      where x.AracID == secilenId
                      select x).FirstOrDefault();

           
            if (p != null)
            {
                db.Araclar.Remove(p);
                db.SaveChanges();

                MessageBox.Show("Araç başarıyla silindi!");

                txtMarka.Clear(); txtModel.Clear(); txtYil.Clear();
                txtPlaka.Clear(); txtFiyat.Clear(); txtDurum.Clear();
                secilenId = 0;

                Listele();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            SatislarForm sForm = new SatislarForm();
            sForm.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MusterilerForm mForm = new MusterilerForm();
            mForm.Show();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            if (txtArama.Text == "")
            {
                
                Listele();
            }
            else
            {
                
                var arananVeriler = (from x in db.Araclar
                                     where x.Marka.StartsWith(txtArama.Text)
                                     select x).ToList();

                dgvAraclar.DataSource = arananVeriler;
            }
        }
    }
}