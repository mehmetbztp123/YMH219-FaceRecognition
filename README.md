# YMH219 - OpenCV ile Yüz Algılama ve Tanıma

OpenCvSharp kullanılarak kameradan veya resim dosyasından yüz algılayan ve yerel örneklerle basit yüz tanıma yapan Windows Forms uygulamasıdır. Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevidir.

> **Not:** Uygulama yalnızca ders kapsamında, yerel ve gönüllü örneklerle kullanılmak üzere hazırlanmıştır. Kaydedilen yüz fotoğrafları yalnızca bilgisayarda saklanır, depoya yüklenmez.

## Kullanılan Teknolojiler / NuGet Paketleri
- C# / .NET 10, Windows Forms
- **OpenCvSharp4.Windows**: OpenCV kütüphanesi
- **OpenCvSharp4.Extensions**: OpenCV görüntüsünü Bitmap'e çevirme
- **Haar Cascade** (`haarcascade_frontalface_default.xml`): Yüz algılama
- **LBPH Face Recognizer**: Yüz tanıma

## Kurulum ve Çalıştırma
1. Depoyu klonlayın:
   `git clone https://github.com/KULLANICI_ADIN/YMH219-FaceRecognition.git`
2. `FaceRecognition.slnx` dosyasını Visual Studio ile açın. NuGet paketleri otomatik yüklenir.
3. **F5** ile çalıştırın.

## Kullanım
1. **Kamerayı Başlat** ile kamerayı açın veya **Görüntü Seç** ile bir resim açın.
2. Kişi adını yazıp **Yüzü Kaydet** butonuna 10-15 kez basın.
3. En az iki farklı kişi/etiket için örnek kaydedin.
4. **Modeli Eğit** butonuna basın.
5. Algılanan yüzün üzerinde tahmin edilen isim ve güven skoru gösterilir.

## Özellikler
- Kamera Başlat / Durdur ve Görüntü Seç işlevleri
- Yüzlerin yeşil dikdörtgen ile işaretlenmesi (aynı karede birden fazla yüz)
- Basit veri ekleme: kişi adıyla yüz örneği kaydetme
- LBPH ile model eğitimi ve tahmin
- Tahmin edilen etiket ve güven skorunun gösterilmesi
- Kamera veya model dosyası bulunamadığında hata mesajı

## Sınıf Yapısı
| Sınıf | Görevi |
|-------|--------|
| `FaceDetector` | Haar Cascade ile görüntüdeki yüzleri bulur |
| `FaceRecognizerService` | Yüz örneklerini kaydeder, LBPH modelini eğitir ve tahmin yapar |
| `Form1` | Arayüz, kamera, görüntü seçme ve sonuçların gösterimi |

## Ekran Görüntüleri
![Kamera ve Tanıma](screenshots/kamera.png)
![Kayıt ve Eğitim](screenshots/egitim.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Güven skoru LBPH mesafesidir; değer düştükçe tahmin daha güvenilirdir. 80'in üzeri "Bilinmiyor" kabul edilir.
- Işık ve açı değişimleri tanıma başarısını etkileyebilir.
- Görüntü üzerine yazılan isimlerde Türkçe karakter desteklenmez.
- Eğitilen model kaydedilmez; uygulama her açıldığında yeniden eğitilmelidir.

## Öğrenci
- **Ad Soyad:** Mehmet Boztepe
- **Öğrenci No:** 240541084