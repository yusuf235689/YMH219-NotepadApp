namespace YMH219_NotepadApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lstNotlar = new ListBox();
            txtArama = new TextBox();
            lblArama = new Label();
            lblBaslik = new Label();
            txtBaslik = new TextBox();
            lblIcerik = new Label();
            rtbIcerik = new RichTextBox();
            btnYeni = new Button();
            btnKaydet = new Button();
            btnSil = new Button();
            btnDisaAktar = new Button();
            lblTarihBilgi = new Label();
            SuspendLayout();
            // 
            // lstNotlar
            // 
            lstNotlar.BackColor = SystemColors.Info;
            lstNotlar.FormattingEnabled = true;
            lstNotlar.Location = new Point(15, 68);
            lstNotlar.Name = "lstNotlar";
            lstNotlar.Size = new Size(260, 349);
            lstNotlar.TabIndex = 9;
            lstNotlar.SelectedIndexChanged += lstNotlar_SelectedIndexChanged;
            // 
            // txtArama
            // 
            txtArama.Location = new Point(15, 35);
            txtArama.Name = "txtArama";
            txtArama.Size = new Size(260, 23);
            txtArama.TabIndex = 10;
            txtArama.TextChanged += txtArama_TextChanged;
            // 
            // lblArama
            // 
            lblArama.AutoSize = true;
            lblArama.Location = new Point(15, 15);
            lblArama.Name = "lblArama";
            lblArama.Size = new Size(77, 15);
            lblArama.TabIndex = 11;
            lblArama.Text = "Notlarda Ara:";
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Location = new Point(295, 15);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(67, 15);
            lblBaslik.TabIndex = 8;
            lblBaslik.Text = "Not Başlığı:";
            // 
            // txtBaslik
            // 
            txtBaslik.BackColor = Color.WhiteSmoke;
            txtBaslik.Location = new Point(295, 35);
            txtBaslik.Name = "txtBaslik";
            txtBaslik.Size = new Size(470, 23);
            txtBaslik.TabIndex = 7;
            // 
            // lblIcerik
            // 
            lblIcerik.AutoSize = true;
            lblIcerik.Location = new Point(295, 68);
            lblIcerik.Name = "lblIcerik";
            lblIcerik.Size = new Size(65, 15);
            lblIcerik.TabIndex = 6;
            lblIcerik.Text = "Not İçeriği:";
            // 
            // rtbIcerik
            // 
            rtbIcerik.BackColor = SystemColors.Menu;
            rtbIcerik.Location = new Point(295, 88);
            rtbIcerik.Name = "rtbIcerik";
            rtbIcerik.Size = new Size(470, 265);
            rtbIcerik.TabIndex = 5;
            rtbIcerik.Text = "";
            // 
            // btnYeni
            // 
            btnYeni.BackColor = Color.FromArgb(192, 255, 192);
            btnYeni.Location = new Point(295, 385);
            btnYeni.Name = "btnYeni";
            btnYeni.Size = new Size(105, 32);
            btnYeni.TabIndex = 4;
            btnYeni.Text = "Yeni Not";
            btnYeni.UseVisualStyleBackColor = false;
            btnYeni.Click += btnYeni_Click;
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = SystemColors.AppWorkspace;
            btnKaydet.Location = new Point(410, 385);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(115, 32);
            btnKaydet.TabIndex = 3;
            btnKaydet.Text = "Kaydet / Güncelle";
            btnKaydet.UseVisualStyleBackColor = false;
            btnKaydet.Click += btnKaydet_Click;
            // 
            // btnSil
            // 
            btnSil.BackColor = Color.Brown;
            btnSil.Location = new Point(535, 385);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(105, 32);
            btnSil.TabIndex = 2;
            btnSil.Text = "Notu Sil";
            btnSil.UseVisualStyleBackColor = false;
            btnSil.Click += btnSil_Click;
            // 
            // btnDisaAktar
            // 
            btnDisaAktar.Location = new Point(650, 385);
            btnDisaAktar.Name = "btnDisaAktar";
            btnDisaAktar.Size = new Size(115, 32);
            btnDisaAktar.TabIndex = 1;
            btnDisaAktar.Text = ".TXT Dışa Aktar";
            btnDisaAktar.UseVisualStyleBackColor = true;
            btnDisaAktar.Click += btnDisaAktar_Click;
            // 
            // lblTarihBilgi
            // 
            lblTarihBilgi.AutoSize = true;
            lblTarihBilgi.ForeColor = SystemColors.GrayText;
            lblTarihBilgi.Location = new Point(295, 360);
            lblTarihBilgi.Name = "lblTarihBilgi";
            lblTarihBilgi.Size = new Size(144, 15);
            lblTarihBilgi.TabIndex = 0;
            lblTarihBilgi.Text = "Oluşturma / Düzenleme: -";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(784, 436);
            Controls.Add(lblTarihBilgi);
            Controls.Add(btnDisaAktar);
            Controls.Add(btnSil);
            Controls.Add(btnKaydet);
            Controls.Add(btnYeni);
            Controls.Add(rtbIcerik);
            Controls.Add(lblIcerik);
            Controls.Add(txtBaslik);
            Controls.Add(lblBaslik);
            Controls.Add(lstNotlar);
            Controls.Add(txtArama);
            Controls.Add(lblArama);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Not Defteri Uygulaması - YMH 219";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.ListBox lstNotlar;
        private System.Windows.Forms.TextBox txtArama;
        private System.Windows.Forms.Label lblArama;
        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.TextBox txtBaslik;
        private System.Windows.Forms.Label lblIcerik;
        private System.Windows.Forms.RichTextBox rtbIcerik;
        private System.Windows.Forms.Button btnYeni;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.Button btnSil;
        private System.Windows.Forms.Button btnDisaAktar;
        private System.Windows.Forms.Label lblTarihBilgi;
    }
}

