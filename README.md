# YMH219 - Not Defteri Uygulaması

AD: Yusuf 
SOYAD: DEMİRELLİ
NO: 235542013

Bu proje, Fırat Üniversitesi Teknoloji Fakültesi Yazılım Mühendisliği* bölümü Nesne Tabanlı Programlama dersi kapsamında geliştirilmiş masaüstü not defteri uygulamasıdır.

## Projenin Amacı
Kullanıcıların notlarını oluşturabileceği, düzenleyebileceği, silebileceği ve uygulama kapatılıp açılsa dahi verilerin kaybolmadan kalıcı olarak saklanabileceği bir masaüstü uygulaması geliştirmektir.

## Kullanılan Teknolojiler ve NuGet Paketleri
* *Dil & Platform:* C# / .NET Windows Forms
* *Dosya İşlemleri (File I/O):* `System.IO` (`File`, `StreamWriter`)
* *Serileştirme:* `System.Text.Json` (`JsonSerializer`) — .NET SDK ile yerleşik gelir, harici NuGet paketi gerektirmez.
* *Nesne Tabanlı Programlama:* `Not` model sınıfı, `DosyaYoneticisi` statik servis sınıfı, `List<Not>` koleksiyonu ve LINQ filtreleme.
* *Hata Yönetimi:* Bozuk veya eksik dosya durumları için `try-catch` hata yakalama blokları.

## Kurulum ve Çalıştırma Adımları
1. Depoyu bilgisayarınıza klonlayın:
   ' git clone [https://github.com/yusuf235689/YMH219-NotepadApp.git](https://github.com/yusuf235689/YMH219-NotepadApp.git) '
   daha sonra F5 tuşuyla veya yukarıda yer alan start tuşuna basarak notlarınız oluşturabilirsiniz.

## Ekran Görüntüleri 
<img width="785" height="465" alt="Ekran görüntüsü 2026-11-29 184440" src="https://github.com/user-attachments/assets/f9bef41d-1bee-42ab-8743-b097e0cd8f74" />
<img width="945" height="532" alt="Ekran görüntüsü 2026-11-29 184514" src="https://github.com/user-attachments/assets/59274882-ea6f-4195-b4ef-4d3dbce0e32c" />

   
   
