using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace GaleriUygulamasi
{
    
    [Table("Araclar")]
    public class Arac
    {
        [Key]
        public int AracID { get; set; }
        public string Marka { get; set; }
        public string Model { get; set; }
        public int ModelYili { get; set; }
        public string Plaka { get; set; }
        public int AlisFiyati { get; set; }
        public string Durum { get; set; }
    }

    [Table("Musteriler")]
    public class Musteri
    {
        [Key]
        public int MusteriID { get; set; }
        public string AdSoyad { get; set; }
        public string Telefon { get; set; }
    }

    [Table("Satislar")]
    public class Satis
    {
        [Key]
        public int SatisID { get; set; }
        public int AracID { get; set; }
        public int MusteriID { get; set; }
        public int SatisFiyati { get; set; }
        public DateTime SatisTarihi { get; set; }
    }
    
    public class GaleriContext : DbContext
    {
        public GaleriContext() : base("name=OtoGaleriEntities") { }

        public DbSet<Arac> Araclar { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Satis> Satislar { get; set; }
    }

}