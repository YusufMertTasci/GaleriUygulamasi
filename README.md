# Oto Galeri Otomasyon Projesi

Bu proje, oto galeri yönetim uygulamasıdır. Uygulama, galeri içerisindeki araç stokunu, müşteri kayıtlarını ve satış işlemlerini takip etmek için yapılmıştır. İlişkili veritabanı yapısı kullanılarak verilerin birbirine bağlı çalışması sağlanmıştır.

Veritabanı işlemleri için C# tarafında **Entity Framework (Code-First)** teknolojisini kullandım.

---

## Projenin Özellikleri ve Kullanımı

Uygulama içerisinde 3 tane ana form (ekran) bulunmaktadır. Bu ekranların özellikleri şöyledir:

### 1. Araç Ekranı (Stok Takibi)
Bu ekranda araçların marka, model, yıl, plaka, fiyat ve durum (satılık/satıldı) bilgilerini tutuyoruz.
* **Listeleme:** Veritabanındaki araçlar anlık olarak tabloya (DataGridView) yansıyor.
* **Ekleme:** Yeni bir araç geldiğinde bilgilerini girip kaydedebiliyoruz.
* **Güncelleme:** Tablodan bir araca çift tıkladığımızda bilgileri kutulara doluyor, değişiklik yapıp güncelleyebiliyoruz.
* **Silme:** Yine tablodan seçtiğimiz aracı sistemden silebiliyoruz.
* **Arama (Filtreleme):** Marka adına göre arama yapma özelliği ekledim. LINQ sorgusundaki `StartsWith` metodunu kullanarak, yazdığımız harfle başlayan markaları filtreleyebiliyoruz.

### 2. Müşteri Ekranı
Galeriye gelen müşterilerin ad-soyad ve telefon bilgilerini kaydettiğimiz yerdir. Buradan yeni müşteri ekleyip listeyi görebiliyoruz.

### 3. Satış Ekranı
Projenin ilişkili tabloları kullandığı asıl kısımdır. Burada şu işlemler yapılıyor:
* **Araç ve Müşteri Seçimi:** Satış yaparken araçları ve müşterileri listeden (ComboBox) seçiyoruz. Bu listelere veritabanındaki bilgiler geliyor.
* **Arka Plan Mantığı:** Ekranda plaka veya isim görünse de, arka planda o kaydın ID'sini tutuyoruz (ComboBox'ın `ValueMember` ve `DisplayMember` özelliklerini kullandım). Böylece satış tablosuna doğru ID'leri kaydediyoruz.
* **Satış İşlemi:** Satış fiyatını girip işlemi onaylıyoruz. Satış tarihi olarak o anın saatini (`DateTime.Now`) otomatik olarak kaydediyor.

---

## Kullanılan Teknolojiler

* **Dil:** C#
* **Arayüz:** Windows Forms
* **Veritabanı Erişimi:** Entity Framework (LINQ sorguları ile)

---

## Uygulamadan Ekran Görüntüleri


### Ana Ekran - Araç Listeleme ve Arama
(<img width="1136" height="532" alt="kayıt png" src="https://github.com/user-attachments/assets/b7c7b593-7ae6-4f3d-9695-d263382f6ff9" />
)
(<img width="1135" height="531" alt="kayıt1 png" src="https://github.com/user-attachments/assets/ea2f436b-706b-42e4-a747-32167812ca47" />
)
()<img width="1135" height="532" alt="kayıt3 png" src="https://github.com/user-attachments/assets/081a74ce-63c0-47b9-9c1a-b32ba26b95a5" />

### Müşteri Kayıt Ekranı
(<img width="1283" height="540" alt="müsteri png" src="https://github.com/user-attachments/assets/392de4e0-c875-4351-b9d5-e14de41af363" />
)

### Satış Yapma Ekranı
(<img width="1276" height="563" alt="satis png" src="https://github.com/user-attachments/assets/60473a2b-64f5-4fcb-bcb3-997b3ef8daca" />
)
()<img width="1276" height="568" alt="satis1 png" src="https://github.com/user-attachments/assets/708dc061-31ea-4fca-a968-0983ecd878f2" />
