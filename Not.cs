using System;

namespace YMH219_NotepadApp
{
    public class Not
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Baslik { get; set; }
        public string Icerik { get; set; }
        public DateTime OlusturmaTarihi { get; set; }
        public DateTime DuzenlemeTarihi { get; set; }

        // ListBox içerisinde notun başlığını ve son düzenleme tarihini düzgün göstermek için
        public override string ToString()
        {
            return $"{Baslik} ({DuzenlemeTarihi:dd.MM.yyyy HH:mm})";
        }
    }
}
