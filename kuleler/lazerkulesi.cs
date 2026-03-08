using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using ndp_proje.dusmanlar;

namespace ndp_proje.Kuleler
{
    public class LazerKulesi : Kule
    {
        public LazerKulesi()
        {
            // Lazer kulesi ayarları.
            this.Ad = "Lazer Kulesi";
            this.Hasar = 50;        // Yüksek hasar.
            this.Menzil = 300;      // Geniş menzil.
            this.AtisHizi = 2000;   // Yavaş dolum.
            this.Fiyat = 300;
            this.Rengi = Color.Magenta;
        }

        public override void Saldir(List<Dusman> dusmanlar, List<AktifVurusEfekti> vurusEfektleri)
        {
            var hedef = dusmanlar
               .Where(d => Math.Sqrt(Math.Pow(this.Konum.X - d.Konum.X, 2) + Math.Pow(this.Konum.Y - d.Konum.Y, 2)) <= this.Menzil)
               .OrderBy(d => Math.Sqrt(Math.Pow(this.Konum.X - d.Konum.X, 2) + Math.Pow(this.Konum.Y - d.Konum.Y, 2)))
               .FirstOrDefault();

            if (hedef != null)
            {
                hedef.Can -= this.Hasar;
                vurusEfektleri.Add(new AktifVurusEfekti { BaslangicNoktasi = this.Konum, BitisNoktasi = hedef.Konum, VurusZamani = DateTime.Now, KuleTuru = "Lazer" });
                this.SonAtisZamani = DateTime.Now;
            }
        }
    }
}