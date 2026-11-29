using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace YMH219_NotepadApp
{
    public static class DosyaYoneticisi
    {
        // Programın çalıştığı klasöre doğrudan "notlar.json" adıyla kaydeder.
        private static string DosyaAdi = "notlar.json";

        // 1. KAYDETME: Listeyi JSON metnine çevirir ve dosyaya yazar.
        public static void NotlariKaydet(List<Not> notlar)
        {
            // try -catch bloğu ile dosya yazma hatalarını yakalar ve kullanıcıya mesaj verir.
            try
            {
                string json = JsonSerializer.Serialize(notlar);
                File.WriteAllText(DosyaAdi, json);
            }
            catch (Exception ex)
            {
                throw new Exception("Kaydetme hatası: " + ex.Message);
            }
        }

        // 2. YÜKLEME: Dosyadaki JSON metnini okur ve tekrar List<Not> haline getirir.
        public static List<Not> NotlariYukle()
        {
            try
            {
                if (!File.Exists(DosyaAdi))
                {
                    return new List<Not>(); // Dosya henüz yoksa boş liste döndür.
                }

                string json = File.ReadAllText(DosyaAdi);
                return JsonSerializer.Deserialize<List<Not>>(json);
            }
            catch (Exception)
            {
                // Dosya bozulmuşsa program çökmesin, boş liste ile devam etsin.
                throw new Exception("Not dosyası okunamadı veya bozuk. Yeni liste başlatılıyor.");
            }
        }

        // 3. DIŞA AKTARMA: Tek bir notu düz metin (.txt) dosyası yapar
        public static void TxtOlarakDisaAktar(Not seciliNot, string kayitYolu)
        {
            try
            {
                using (StreamWriter yazici = new StreamWriter(kayitYolu))
                {
                    yazici.WriteLine("Başlık: " + seciliNot.Baslik);
                    yazici.WriteLine("Tarih: " + seciliNot.DuzenlemeTarihi);
                    yazici.WriteLine("-------------------------");
                    yazici.WriteLine(seciliNot.Icerik);
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Dışa aktarma hatası: " + ex.Message);
            }
        }
    }
}