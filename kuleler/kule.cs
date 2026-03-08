using System;
using System.Collections.Generic;
using System.Drawing;
using ndp_proje.dusmanlar;
using ndp_proje.Interfaces;

namespace ndp_proje.Kuleler
{
    // Kulelerin temel sınıfı (Abstract).
    // Interface'leri uygular.
    public abstract class Kule : ISaldirabilir, IYukseltilebilir
    {
        // Kapsüllenmiş değişkenler.
        private int _hasar;
        private int _menzil;
        private int _fiyat;
        private int _atisHizi;

        // Temel özellikler.
        public int Hasar { get { return _hasar; } set { _hasar = value; } }
        public int Menzil { get { return _menzil; } set { _menzil = value; } }
        public int Fiyat { get { return _fiyat; } set { _fiyat = value; } }
        public int AtisHizi { get { return _atisHizi; } set { _atisHizi = value; } }

        // Çizim ve oyun durumu için ek özellikler.
        public string Ad { get; set; }
        public Color Rengi { get; set; }
        public int Seviye { get; set; }
        public Point Konum { get; set; }
        public DateTime SonAtisZamani { get; set; }

        // Varsayılan yapıcı metot.
        public Kule()
        {
            this.SonAtisZamani = DateTime.Now;
            this.Seviye = 1;
            this.Rengi = Color.Blue; // Varsayılan
        }

        // Parametreli yapıcı metot.
        public Kule(int hasar, int menzil, int fiyat, int atisHizi)
        {
            this.Hasar = hasar;
            this.Menzil = menzil;
            this.Fiyat = fiyat;
            this.AtisHizi = atisHizi;
            this.SonAtisZamani = DateTime.Now;
            this.Seviye = 1;
        }

        // Kule seviyesini artırır.
        public void Yuksel()
        {
            this.Seviye++;
            this.Hasar += 10; // Her seviyede 10 hasar artar (Örnek)
            this.Fiyat += 50; // Değeri artar
        }

        public bool AteseHazirMi()
        {
            return (DateTime.Now - SonAtisZamani).TotalMilliseconds > AtisHizi;
        }

        // Saldırı metodu (Her kule tipinde farklı çalışır).
        public abstract void Saldir(List<Dusman> dusmanlar, List<AktifVurusEfekti> vurusEfektleri);
    }
}

