using System;

namespace YMH219_NotepadApp
{
    public class Not
    {
        // Guid her not için benzersiz bir kimlik oluşturmak için kullanılır
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime DuzenlemeTarihi { get; set; }

        // ListBox içerisinde notun başlığını ve son düzenleme tarihini düzgün göstermek için
        public override string ToString()
        {
            // Not başlığı ve son düzenleme tarihini ÖRNEĞİN "Alışveriş Listesi (12.03.2024 14:30)" formatında döndürür.
            return $"{Baslik} ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";
        }
    }
}
