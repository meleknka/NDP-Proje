using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using ndp_proje.dusmanlar;

namespace ndp_proje.Kuleler
{
    public class TopKulesi : Kule
    {
        // Yüksek hasar, alan etkili atış.
        public TopKulesi() : base(50, 120, 250, 3000)
        {
        }

        public override void Saldir(List<Dusman> dusmanlar, List<AktifVurusEfekti> vurusEfektleri)
        {
             var hedefler = dusmanlar
                .Where(d => Math.Sqrt(Math.Pow(this.Konum.X - d.Konum.X, 2) + Math.Pow(this.Konum.Y - d.Konum.Y, 2)) <= this.Menzil)
                .ToList();

            if (hedefler.Count > 0)
            {
                foreach (var h in hedefler)
                {
                    h.Can -= this.Hasar;
                    vurusEfektleri.Add(new AktifVurusEfekti { BaslangicNoktasi = this.Konum, BitisNoktasi = h.Konum, VurusZamani = DateTime.Now, KuleTuru = "Top" });
                }
                this.SonAtisZamani = DateTime.Now;
                Console.WriteLine("Top kulesi gülle attı (Alan Hasarı)!");
            }
        }
    }
}