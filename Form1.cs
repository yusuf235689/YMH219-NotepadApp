using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace YMH219_NotepadApp
{
    public partial class Form1 : Form
    {
        private List<Not> _tumNotlar = new List<Not>();
        private Not _seciliNot = null;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                _tumNotlar = DosyaYoneticisi.NotlariYukle();
                ListeyiGuncelle();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Yükleme Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                _tumNotlar = new List<Not>();
            }
        }

        private void ListeyiGuncelle(string filtre = "")
        {
            lstNotlar.Items.Clear();

            var gosterilecekNotlar = string.IsNullOrWhiteSpace(filtre)
                ? _tumNotlar
                : _tumNotlar.Where(n =>
                    (n.Baslik != null && n.Baslik.IndexOf(filtre, StringComparison.OrdinalIgnoreCase) >= 0) ||
                    (n.Icerik != null && n.Icerik.IndexOf(filtre, StringComparison.OrdinalIgnoreCase) >= 0)
                  ).ToList();

            foreach (var not in gosterilecekNotlar.OrderByDescending(n => n.DuzenlemeTarihi))
            {
                lstNotlar.Items.Add(not);
            }
        }

        private void AlanlariTemizle()
        {
            _seciliNot = null;
            txtBaslik.Clear();
            rtbIcerik.Clear();
            lblTarihBilgi.Text = "Oluşturma / Düzenleme: Yeni Not";
            lstNotlar.ClearSelected();
            txtBaslik.Focus();
        }

        private void btnYeni_Click(object sender, EventArgs e)
        {
            AlanlariTemizle();
        }

        private void btnKaydet_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBaslik.Text))
            {
                MessageBox.Show("Lütfen not için bir başlık girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBaslik.Focus();
                return;
            }

            try
            {
                if (_seciliNot == null)
                {
                    Not yeniNot = new Not
                    {
                        Baslik = txtBaslik.Text.Trim(),
                        Icerik = rtbIcerik.Text,
                        OlusturmaTarihi = DateTime.Now,
                        DuzenlemeTarihi = DateTime.Now
                    };
                    _tumNotlar.Add(yeniNot);
                    _seciliNot = yeniNot;
                }
                else
                {
                    _seciliNot.Baslik = txtBaslik.Text.Trim();
                    _seciliNot.Icerik = rtbIcerik.Text;
                    _seciliNot.DuzenlemeTarihi = DateTime.Now;
                }

                DosyaYoneticisi.NotlariKaydet(_tumNotlar);
                ListeyiGuncelle(txtArama.Text);
                lblTarihBilgi.Text = $"Oluşturma: {_seciliNot.OlusturmaTarihi:dd.MM.yyyy HH:mm} | Düzenleme: {_seciliNot.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";

                MessageBox.Show("Not başarıyla kaydedildi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lstNotlar_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstNotlar.SelectedItem is Not secilen)
            {
                _seciliNot = secilen;
                txtBaslik.Text = secilen.Baslik;
                rtbIcerik.Text = secilen.Icerik;
                lblTarihBilgi.Text = $"Oluşturma: {secilen.OlusturmaTarihi:dd.MM.yyyy HH:mm} | Düzenleme: {secilen.DuzenlemeTarihi:dd.MM.yyyy HH:mm}";
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (_seciliNot == null)
            {
                MessageBox.Show("Lütfen silmek için listeden bir not seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var onay = MessageBox.Show($"'{_seciliNot.Baslik}' başlıklı notu silmek istediğinize emin misiniz?",
                "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (onay == DialogResult.Yes)
            {
                try
                {
                    _tumNotlar.Remove(_seciliNot);
                    DosyaYoneticisi.NotlariKaydet(_tumNotlar);
                    ListeyiGuncelle(txtArama.Text);
                    AlanlariTemizle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnDisaAktar_Click(object sender, EventArgs e)
        {
            if (_seciliNot == null)
            {
                MessageBox.Show("Lütfen dışa aktarmak için kayıtlı bir not seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Metin Dosyası (*.txt)|*.txt";
                sfd.FileName = $"{_seciliNot.Baslik}.txt";
                sfd.Title = "Notu TXT Olarak Dışa Aktar";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DosyaYoneticisi.TxtOlarakDisaAktar(_seciliNot, sfd.FileName);
                        MessageBox.Show("Not başarıyla .txt olarak dışa aktarıldı.", "Başarılı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show(ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            ListeyiGuncelle(txtArama.Text);
        }
    }
}