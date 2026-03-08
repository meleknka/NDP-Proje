using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using ndp_proje.Kuleler;
using ndp_proje.dusmanlar;

namespace ndp_proje
{
    public partial class Form1 : Form
    {
        // ==========================================
        // 1. OYUN AYARLARI VE DEĞİŞKENLER
        // ==========================================

        private readonly Size orijinalOyunBoyutu = new Size(1000, 750);

        private Dictionary<Control, Rectangle> orjinalKontrolYerleri = new Dictionary<Control, Rectangle>();
        private Dictionary<Control, float> orjinalFontBoyutlari = new Dictionary<Control, float>();

        // Oyunun anlık durumu.
        bool oyunBasladi = false;
        bool oyunBitti = false;
        Button btnBaslat;

        // Uyarı mesajı sistemi.
        bool uyariGoster = false;
        string uyariMetni = "";
        Color uyariRengi = Color.White;
        DateTime uyariZamani;

        // Oyuncu istatistikleri.
        int oyuncuPara = 370;
        int oyuncuCan = 5;
        int dalgaSayisi = 1;
        int skor = 0;

        // Düşman dalga yönetimi.
        int dalgaDusenDüsmanSayisi = 0;
        int dalgaHedefDüsmanSayisi = 3;

        int spawnSayaci = 0;
        bool dalgaDevamEdiyor = true;

        string secilenKuleTuru = "";

        List<Dusman> dusmanlarListesi = new List<Dusman>();
        List<Kule> kulelerListesi = new List<Kule>();
        List<Point> yolNoktalari = new List<Point>();

        List<AktifVurusEfekti> vurusEfektleriListesi = new List<AktifVurusEfekti>();
        List<Point> yildizlar = new List<Point>();
        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();
            this.DoubleBuffered = true;
            this.BackColor = Color.Black;

            if (oyunTimer != null) oyunTimer.Stop();

            this.Resize += Form1_Resize;

            // Arka plan yıldızlarını yarat. 
            for (int i = 0; i < 150; i++)
            {
                yildizlar.Add(new Point(rnd.Next(0, 1000), rnd.Next(0, 750)));
            }

            OyunAyarlariniYap();
            BaslatButonunuOlustur();
        }

        private void BaslatButonunuOlustur()
        {
            btnBaslat = new Button();
            btnBaslat.Text = "OYUNU BAŞLAT";
            btnBaslat.Font = new Font("Arial", 20, FontStyle.Bold);
            btnBaslat.ForeColor = Color.White;
            btnBaslat.BackColor = Color.DarkSlateBlue;
            btnBaslat.FlatStyle = FlatStyle.Flat;
            btnBaslat.FlatAppearance.BorderSize = 2;
            btnBaslat.FlatAppearance.BorderColor = Color.LightSkyBlue;
            btnBaslat.Size = new Size(300, 80);
            btnBaslat.Cursor = Cursors.Hand;

            btnBaslat.Location = new Point(
                (this.ClientSize.Width - btnBaslat.Width) / 2,
                (this.ClientSize.Height - btnBaslat.Height) / 2
            );

            btnBaslat.Click += (sender, e) => { OyunuSifirlaVeBaslat(); };
            this.Controls.Add(btnBaslat);
            btnBaslat.BringToFront();
        }

        private void OyunuSifirlaVeBaslat()
        {
            oyuncuPara = 370;
            oyuncuCan = 5;
            dalgaSayisi = 1;
            skor = 0;
            dalgaDusenDüsmanSayisi = 0;
            dalgaHedefDüsmanSayisi = 3;
            spawnSayaci = 0;

            dusmanlarListesi.Clear();
            kulelerListesi.Clear();
            vurusEfektleriListesi.Clear();

            oyunBasladi = true;
            oyunBitti = false;
            btnBaslat.Visible = false;

            btnBaslat.Location = new Point(
                (this.ClientSize.Width - btnBaslat.Width) / 2,
                (this.ClientSize.Height - btnBaslat.Height) / 2
            );

            GuncelleUI();
            oyunTimer.Start();
            Invalidate();
        }

        private void UyariVer(string mesaj, Color renk)
        {
            uyariMetni = mesaj;
            uyariRengi = renk;
            uyariGoster = true;
            uyariZamani = DateTime.Now;
            Invalidate();
        }

        private void OyunAyarlariniYap()
        {
            yolNoktalari.Add(new Point(0, 200));
            yolNoktalari.Add(new Point(200, 200));
            yolNoktalari.Add(new Point(200, 400));
            yolNoktalari.Add(new Point(500, 400));
            yolNoktalari.Add(new Point(500, 150));
            yolNoktalari.Add(new Point(800, 150));
            yolNoktalari.Add(new Point(800, 500));

            // Form kontrollerini kaydet (Responsive tasarım için).
            if (panel1 != null) { KaydetKontrol(panel1); TumCocuklariKaydet(panel1); }
            if (panel2 != null) { KaydetKontrol(panel2); TumCocuklariKaydet(panel2); }
            KaydetKontrol(IBLpara); KaydetKontrol(IBLcan); KaydetKontrol(IBLdalga); KaydetKontrol(IBLskor);
            KaydetKontrol(btnOkKulesi); KaydetKontrol(btnTopKulesi); KaydetKontrol(btnBuyuKulesi);

            // Lazer kulesi butonunu sisteme dahil et.
            if (btnLazerKulesi != null) KaydetKontrol(btnLazerKulesi);

            GuncelleUI();
            HizalaVeOlcekle();
        }

        private void TumCocuklariKaydet(Control parent)
        {
            foreach (Control c in parent.Controls) KaydetKontrol(c);
        }

        private void KaydetKontrol(Control c)
        {
            if (c == null) return;
            if (!orjinalKontrolYerleri.ContainsKey(c))
            {
                orjinalKontrolYerleri.Add(c, new Rectangle(c.Location, c.Size));
                orjinalFontBoyutlari.Add(c, c.Font.Size);
            }
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            HizalaVeOlcekle();

            if (btnBaslat != null)
            {
                if (oyunBitti)
                {
                    btnBaslat.Location = new Point((this.ClientSize.Width - btnBaslat.Width) / 2, (this.ClientSize.Height / 2) + 100);
                }
                else
                {
                    btnBaslat.Location = new Point((this.ClientSize.Width - btnBaslat.Width) / 2, (this.ClientSize.Height - btnBaslat.Height) / 2);
                }
            }
            Invalidate();
        }

        private void HizalaVeOlcekle()
        {
            float ekranGenislik = this.ClientSize.Width;
            float ekranYukseklik = this.ClientSize.Height;

            float oranX = ekranGenislik / orijinalOyunBoyutu.Width;
            float oranY = ekranYukseklik / orijinalOyunBoyutu.Height;
            float genelOran = Math.Min(oranX, oranY);

            float oyunYeniGenislik = orijinalOyunBoyutu.Width * genelOran;
            float oyunYeniYukseklik = orijinalOyunBoyutu.Height * genelOran;

            float boslukX = (ekranGenislik - oyunYeniGenislik) / 2;
            float boslukY = (ekranYukseklik - oyunYeniYukseklik) / 2;

            foreach (var kayit in orjinalKontrolYerleri)
            {
                Control c = kayit.Key;
                Rectangle orj = kayit.Value;
                int yeniX = (int)(orj.X * genelOran + boslukX);
                int yeniY = (int)(orj.Y * genelOran + boslukY);
                int yeniW = (int)(orj.Width * genelOran);
                int yeniH = (int)(orj.Height * genelOran);
                c.Bounds = new Rectangle(yeniX, yeniY, yeniW, yeniH);
                float orjFont = orjinalFontBoyutlari[c];
                float yeniFont = orjFont * genelOran;
                if (yeniFont > 5) c.Font = new Font(c.Font.FontFamily, yeniFont, c.Font.Style);
            }

            if (panel1 != null && IBLpara != null && IBLcan != null && IBLdalga != null && IBLskor != null)
            {
                int pGenislik = panel1.Width;
                IBLpara.Left = (int)(pGenislik * 0.05);
                IBLcan.Left = (int)(pGenislik * 0.30);
                IBLdalga.Left = (int)(pGenislik * 0.55);
                IBLskor.Left = (int)(pGenislik * 0.80);
            }
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
            e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic;

            // Arka Plan
            Rectangle tamEkran = new Rectangle(0, 0, this.ClientSize.Width, this.ClientSize.Height);
            if (tamEkran.Width <= 0 || tamEkran.Height <= 0) return;

            using (LinearGradientBrush uzayFircasi = new LinearGradientBrush(tamEkran, Color.FromArgb(15, 5, 25), Color.Black, LinearGradientMode.Vertical))
            {
                e.Graphics.FillRectangle(uzayFircasi, tamEkran);
            }

            // Çizim koordinatlarını ayarla.
            float oranX = (float)this.ClientSize.Width / orijinalOyunBoyutu.Width;
            float oranY = (float)this.ClientSize.Height / orijinalOyunBoyutu.Height;
            float genelOran = Math.Min(oranX, oranY);
            float boslukX = (this.ClientSize.Width - (orijinalOyunBoyutu.Width * genelOran)) / 2;
            float boslukY = (this.ClientSize.Height - (orijinalOyunBoyutu.Height * genelOran)) / 2;

            e.Graphics.TranslateTransform(boslukX, boslukY);
            e.Graphics.ScaleTransform(genelOran, genelOran);

            // Yıldızları çiz.
            foreach (Point p in yildizlar)
            {
                int parlaklik = rnd.Next(100, 255);
                int boyut = rnd.Next(1, 3);
                using (SolidBrush yildizFircasi = new SolidBrush(Color.FromArgb(parlaklik, 255, 255, 255)))
                {
                    e.Graphics.FillEllipse(yildizFircasi, p.X, p.Y, boyut, boyut);
                }
            }

            // --- GİRİŞ EKRANI ---
            if (!oyunBasladi && !oyunBitti)
            {
                string baslik = "UZAY SAVUNMASI";
                Font baslikFont = new Font("Impact", 60, FontStyle.Regular);
                SizeF baslikBoyut = e.Graphics.MeasureString(baslik, baslikFont);
                PointF baslikKonum = new PointF((orijinalOyunBoyutu.Width - baslikBoyut.Width) / 2, 200);
                e.Graphics.DrawString(baslik, baslikFont, Brushes.MediumSlateBlue, baslikKonum);
                return;
            }

            // --- OYUN ÇİZİMLERİ ---

            // Portal
            if (yolNoktalari.Count > 0)
            {
                Point bitis = yolNoktalari[yolNoktalari.Count - 1];
                e.Graphics.FillEllipse(new SolidBrush(Color.DarkGray), bitis.X - 35, bitis.Y - 35, 70, 70);
                e.Graphics.FillEllipse(new SolidBrush(Color.DarkGray), bitis.X - 25, bitis.Y - 25, 50, 50);
                e.Graphics.FillEllipse(Brushes.Cyan, bitis.X - 10, bitis.Y - 10, 20, 20);
            }

            // Yol
            if (yolNoktalari.Count > 1)
            {
                using (Pen yolKalemi = new Pen(Color.FromArgb(40, 40, 40), 50))
                {
                    yolKalemi.StartCap = LineCap.Round; yolKalemi.EndCap = LineCap.Round;
                    e.Graphics.DrawLines(yolKalemi, yolNoktalari.ToArray());
                }
                using (Pen seritKalemi = new Pen(Color.FromArgb(100, 255, 255, 255), 2))
                {
                    seritKalemi.DashStyle = DashStyle.Dash;
                    e.Graphics.DrawLines(seritKalemi, yolNoktalari.ToArray());
                }
            }

            // Kuleler
            foreach (Kule kule in kulelerListesi)
            {
                Color ustRenk = Color.CornflowerBlue, altRenk = Color.DarkBlue;
                if (kule is TopKulesi) { ustRenk = Color.SeaGreen; altRenk = Color.DarkSeaGreen; }
                if (kule is BuyuKulesi) { ustRenk = Color.DarkSlateBlue; altRenk = Color.DarkTurquoise; }
                if (kule is LazerKulesi) { ustRenk = Color.Magenta; altRenk = Color.Purple; }

                using (Pen menzilPen = new Pen(Color.FromArgb(50, ustRenk), 2))
                {
                    menzilPen.DashStyle = DashStyle.Dot;
                    e.Graphics.DrawEllipse(menzilPen, kule.Konum.X - kule.Menzil, kule.Konum.Y - kule.Menzil, kule.Menzil * 2, kule.Menzil * 2);
                }

                Rectangle kuleRect = new Rectangle(kule.Konum.X - 20, kule.Konum.Y - 20, 40, 40);
                using (LinearGradientBrush kuleBrush = new LinearGradientBrush(kuleRect, ustRenk, altRenk, LinearGradientMode.ForwardDiagonal))
                {
                    e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(100, 0, 0, 0)), kule.Konum.X - 15, kule.Konum.Y - 15, 40, 40);
                    e.Graphics.FillRectangle(kuleBrush, kuleRect);
                    e.Graphics.DrawRectangle(new Pen(Color.FromArgb(150, 255, 255, 255), 2), kuleRect);
                }
            }

            // Vuruşlar
            foreach (AktifVurusEfekti efekt in vurusEfektleriListesi)
            {
                Color lazerRengi = Color.SlateGray;
                if (efekt.KuleTuru == "Top") lazerRengi = Color.Thistle;
                if (efekt.KuleTuru == "Buyu") lazerRengi = Color.LightGreen;
                if (efekt.KuleTuru == "Lazer") lazerRengi = Color.Magenta;

                int kalinlik = (efekt.KuleTuru == "Lazer") ? 6 : 8;

                using (Pen glowPen = new Pen(Color.FromArgb(100, lazerRengi), kalinlik))
                {
                    glowPen.StartCap = LineCap.Round; glowPen.EndCap = LineCap.Round;
                    e.Graphics.DrawLine(glowPen, efekt.BaslangicNoktasi, efekt.BitisNoktasi);
                }
                using (Pen corePen = new Pen(Color.White, 2))
                {
                    e.Graphics.DrawLine(corePen, efekt.BaslangicNoktasi, efekt.BitisNoktasi);
                }
            }

            // Düşmanlar
            foreach (Dusman dusman in dusmanlarListesi)
            {
                Rectangle dusmanRect = new Rectangle(dusman.Konum.X - 15, dusman.Konum.Y - 15, 30, 30);
                GraphicsPath path = new GraphicsPath();
                path.AddEllipse(dusmanRect);
                using (PathGradientBrush sphereBrush = new PathGradientBrush(path))
                {
                    sphereBrush.CenterPoint = new PointF(dusman.Konum.X - 5, dusman.Konum.Y - 5);
                    sphereBrush.CenterColor = Color.White;
                    sphereBrush.SurroundColors = new Color[] { Color.Red };
                    e.Graphics.FillEllipse(sphereBrush, dusmanRect);
                }

                float canYuzdesi = (float)dusman.Can / dusman.MaxCan;
                if (canYuzdesi < 0) canYuzdesi = 0;
                e.Graphics.FillRectangle(Brushes.Black, dusman.Konum.X - 20, dusman.Konum.Y - 25, 40, 4);
                Color canRenk = canYuzdesi > 0.5 ? Color.Lime : Color.Red;
                e.Graphics.FillRectangle(new SolidBrush(canRenk), dusman.Konum.X - 20, dusman.Konum.Y - 25, 40 * canYuzdesi, 4);
            }

            // --- OYUN BİTTİ EKRANI ---
            if (oyunBitti)
            {
                using (SolidBrush karanlikFirca = new SolidBrush(Color.FromArgb(180, 0, 0, 0)))
                {
                    e.Graphics.FillRectangle(karanlikFirca, 0, 0, orijinalOyunBoyutu.Width, orijinalOyunBoyutu.Height);
                }

                string bitisMesaji = "OYUN BİTTİ";
                Font bitisFont = new Font("Impact", 70, FontStyle.Regular);
                SizeF bitisBoyut = e.Graphics.MeasureString(bitisMesaji, bitisFont);
                PointF bitisKonum = new PointF((orijinalOyunBoyutu.Width - bitisBoyut.Width) / 2, 180);

                e.Graphics.DrawString(bitisMesaji, bitisFont, Brushes.Black, bitisKonum.X + 4, bitisKonum.Y + 4);
                e.Graphics.DrawString(bitisMesaji, bitisFont, Brushes.MediumSlateBlue, bitisKonum);

                string skorMesaji = "Skorunuz: " + skor;
                Font skorFont = new Font("Arial", 30, FontStyle.Bold);
                SizeF skorBoyut = e.Graphics.MeasureString(skorMesaji, skorFont);
                PointF skorKonum = new PointF((orijinalOyunBoyutu.Width - skorBoyut.Width) / 2, 320);
                e.Graphics.DrawString(skorMesaji, skorFont, Brushes.SteelBlue, skorKonum);
            }

            // --- UYARI SİSTEMİ ---
            if (uyariGoster)
            {
                if ((DateTime.Now - uyariZamani).TotalMilliseconds > 1500)
                {
                    uyariGoster = false;
                }
                else
                {
                    Font uyariFont = new Font("Impact", 30, FontStyle.Regular);
                    SizeF uyariBoyut = e.Graphics.MeasureString(uyariMetni, uyariFont);
                    PointF uyariKonum = new PointF((orijinalOyunBoyutu.Width - uyariBoyut.Width) / 2, (orijinalOyunBoyutu.Height - uyariBoyut.Height) / 2);

                    e.Graphics.FillRectangle(new SolidBrush(Color.FromArgb(200, 0, 0, 0)), uyariKonum.X - 20, uyariKonum.Y - 10, uyariBoyut.Width + 40, uyariBoyut.Height + 20);
                    using (Pen cerceveKalemi = new Pen(uyariRengi, 2))
                    {
                        e.Graphics.DrawRectangle(cerceveKalemi, uyariKonum.X - 20, uyariKonum.Y - 10, uyariBoyut.Width + 40, uyariBoyut.Height + 20);
                    }
                    using (SolidBrush yaziFircasi = new SolidBrush(uyariRengi))
                    {
                        e.Graphics.DrawString(uyariMetni, uyariFont, yaziFircasi, uyariKonum);
                    }
                    Invalidate();
                }
            }
        }

        // ==========================================
        // 4. ETKİLEŞİM
        // ==========================================

        // Buton tıklama olayları.
        private void btnLazerKulesi_Click(object sender, EventArgs e)
        {
            secilenKuleTuru = "Lazer";
        }

        private void Form1_MouseClick(object sender, MouseEventArgs e)
        {
            if (!oyunBasladi || oyunBitti) return;

            // Koordinat hesaplamaları
            float ekranGenislik = this.ClientSize.Width;
            float ekranYukseklik = this.ClientSize.Height;
            float oranX = ekranGenislik / orijinalOyunBoyutu.Width;
            float oranY = ekranYukseklik / orijinalOyunBoyutu.Height;
            float genelOran = Math.Min(oranX, oranY);
            float boslukX = (ekranGenislik - (orijinalOyunBoyutu.Width * genelOran)) / 2;
            float boslukY = (ekranYukseklik - (orijinalOyunBoyutu.Height * genelOran)) / 2;

            int gercekX = (int)((e.X - boslukX) / genelOran);
            int gercekY = (int)((e.Y - boslukY) / genelOran);
            Point tiklananNokta = new Point(gercekX, gercekY);

            // Sağ Tık -> YÜKSELTME
            if (e.Button == MouseButtons.Right)
            {
                foreach (Kule k in kulelerListesi)
                {
                    if (Math.Sqrt(Math.Pow(k.Konum.X - tiklananNokta.X, 2) + Math.Pow(k.Konum.Y - tiklananNokta.Y, 2)) < 40)
                    {
                        int yukseltmeUcreti = 100 * k.Seviye; // Örnek maliyet
                        if (oyuncuPara >= yukseltmeUcreti)
                        {
                            oyuncuPara -= yukseltmeUcreti;
                            k.Yuksel();
                            GuncelleUI();
                            UyariVer("KULE YÜKSELTİLDİ! (Sev " + k.Seviye + ")", Color.LimeGreen);
                        }
                        else
                        {
                            UyariVer("YETERSİZ PARA! (" + yukseltmeUcreti + " gerekli)", Color.Red);
                        }
                        return; // İşlem tamam
                    }
                }
                return;
            }

            // Sol Tık -> İNŞA ETME
            if (e.Button == MouseButtons.Left)
            {
                if (secilenKuleTuru == "") return;

                if (panel2 != null && tiklananNokta.Y >= panel2.Top) return;

                foreach (Kule k in kulelerListesi)
                {
                    if (Math.Sqrt(Math.Pow(k.Konum.X - tiklananNokta.X, 2) + Math.Pow(k.Konum.Y - tiklananNokta.Y, 2)) < 40)
                    {
                        UyariVer("BURADA ZATEN KULE VAR!", Color.OrangeRed);
                        return;
                    }
                }
                if (YolunUzerindeMi(tiklananNokta))
                {
                    UyariVer("YOLUN ÜZERİNE OLMAZ!", Color.OrangeRed);
                    return;
                }

                Kule yeniKule = null;
                int gerekenPara = 0;

                if (secilenKuleTuru == "Ok") gerekenPara = 100;
                else if (secilenKuleTuru == "Top") gerekenPara = 250;
                else if (secilenKuleTuru == "Buyu") gerekenPara = 200;
                else if (secilenKuleTuru == "Lazer") gerekenPara = 300;

                if (oyuncuPara < gerekenPara)
                {
                    UyariVer("YETERSİZ ALTIN!", Color.Gold);
                    return;
                }

                if (secilenKuleTuru == "Ok") { oyuncuPara -= 100; yeniKule = new OkKulesi(); }
                else if (secilenKuleTuru == "Top") { oyuncuPara -= 250; yeniKule = new TopKulesi(); }
                else if (secilenKuleTuru == "Buyu") { oyuncuPara -= 200; yeniKule = new BuyuKulesi(); }
                else if (secilenKuleTuru == "Lazer") { oyuncuPara -= 300; yeniKule = new LazerKulesi(); }

                if (yeniKule != null)
                {
                    yeniKule.Konum = tiklananNokta;
                    yeniKule.SonAtisZamani = DateTime.Now;
                    kulelerListesi.Add(yeniKule);
                    GuncelleUI();
                    secilenKuleTuru = "";
                    Invalidate();
                }
            }
        }

        private bool YolunUzerindeMi(Point p)
        {
            int yolKalinligi = 50;
            for (int i = 0; i < yolNoktalari.Count - 1; i++)
            {
                if (NoktaCizgiUzakligi(p, yolNoktalari[i], yolNoktalari[i + 1]) < yolKalinligi / 2) return true;
            }
            return false;
        }

        private double NoktaCizgiUzakligi(Point p, Point p1, Point p2)
        {
            float dx = p2.X - p1.X; float dy = p2.Y - p1.Y;
            if (dx == 0 && dy == 0) return Math.Sqrt(Math.Pow(p.X - p1.X, 2) + Math.Pow(p.Y - p1.Y, 2));
            float t = Math.Max(0, Math.Min(1, ((p.X - p1.X) * dx + (p.Y - p1.Y) * dy) / (dx * dx + dy * dy)));
            return Math.Sqrt(Math.Pow(p.X - (p1.X + t * dx), 2) + Math.Pow(p.Y - (p1.Y + t * dy), 2));
        }

        private void GuncelleUI()
        {
            if (IBLpara != null) IBLpara.Text = "Altın: " + oyuncuPara;
            if (IBLcan != null) IBLcan.Text = "Can: " + oyuncuCan;
            if (IBLdalga != null) IBLdalga.Text = "Dalga: " + dalgaSayisi;
            if (IBLskor != null) IBLskor.Text = "Skor: " + skor;
        }

        private void btnOkKulesi_Click(object sender, EventArgs e) { secilenKuleTuru = "Ok"; }
        private void btnTopKulesi_Click(object sender, EventArgs e) { secilenKuleTuru = "Top"; }
        private void btnBuyuKulesi_Click(object sender, EventArgs e) { secilenKuleTuru = "Buyu"; }

        // ==========================================
        // OYUN DÖNGÜSÜ VE MANTIĞI
        // ==========================================
        private void oyunTimer_Tick(object sender, EventArgs e)
        {
            if (!oyunBasladi) return;

            vurusEfektleriListesi.RemoveAll(x => (DateTime.Now - x.VurusZamani).TotalMilliseconds > 150);

            if (dalgaDevamEdiyor)
            {
                spawnSayaci++;
                if (spawnSayaci >= 50)
                {
                    if (dalgaDusenDüsmanSayisi < dalgaHedefDüsmanSayisi)
                    {
                        int dusmanCan = 40 + (dalgaSayisi * 10);
                        int dusmanHiz = 3 + (dalgaSayisi - 1);

                        Dusman yeniDusman = new Dusman(dusmanCan, dusmanHiz, 10);
                        yeniDusman.Konum = yolNoktalari[0];
                        dusmanlarListesi.Add(yeniDusman);
                        dalgaDusenDüsmanSayisi++;
                        spawnSayaci = 0;
                    }
                    else if (dusmanlarListesi.Count == 0)
                    {
                        dalgaSayisi++;
                        dalgaDusenDüsmanSayisi = 0;
                        dalgaHedefDüsmanSayisi += 2;
                        spawnSayaci = -100;
                        GuncelleUI();
                    }
                }
            }

            foreach (Kule kule in kulelerListesi)
            {
                if (kule.AteseHazirMi())
                {
                    kule.Saldir(dusmanlarListesi, vurusEfektleriListesi);
                }
            }

            for (int i = dusmanlarListesi.Count - 1; i >= 0; i--)
            {
                Dusman dusman = dusmanlarListesi[i];
                if (dusman.YolIndeksi < yolNoktalari.Count - 1)
                {
                    Point hedef = yolNoktalari[dusman.YolIndeksi + 1];
                    if (dusman.Konum.X < hedef.X) dusman.Konum = new Point(Math.Min(dusman.Konum.X + dusman.Hiz, hedef.X), dusman.Konum.Y);
                    else if (dusman.Konum.X > hedef.X) dusman.Konum = new Point(Math.Max(dusman.Konum.X - dusman.Hiz, hedef.X), dusman.Konum.Y);
                    if (dusman.Konum.Y < hedef.Y) dusman.Konum = new Point(dusman.Konum.X, Math.Min(dusman.Konum.Y + dusman.Hiz, hedef.Y));
                    else if (dusman.Konum.Y > hedef.Y) dusman.Konum = new Point(dusman.Konum.X, Math.Max(dusman.Konum.Y - dusman.Hiz, hedef.Y));
                    if (dusman.Konum == hedef) dusman.YolIndeksi++;
                }
                else
                {
                    // Oyun bitti, can tükendi.
                    oyuncuCan--;
                    dusmanlarListesi.RemoveAt(i);
                    GuncelleUI();

                    if (oyuncuCan <= 0)
                    {
                        oyuncuCan = 0;
                        oyunBitti = true;
                        oyunTimer.Stop();

                        btnBaslat.Text = "TEKRAR OYNA";
                        btnBaslat.Visible = true;
                        btnBaslat.Location = new Point(
                            (this.ClientSize.Width - btnBaslat.Width) / 2,
                            (this.ClientSize.Height / 2) + 100
                        );

                        Invalidate();
                    }
                }
                if (dusman.Can <= 0) { oyuncuPara += dusman.Odul; skor += 10; dusmanlarListesi.RemoveAt(i); GuncelleUI(); }
            }
            Invalidate();
        }

        private void btnLazerKulesi_Click_1(object sender, EventArgs e)
        {
            secilenKuleTuru = "Lazer";
        }
    }




}