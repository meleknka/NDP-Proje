using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using ndp_proje.dusmanlar;

namespace ndp_proje.Kuleler
{
    public class BuyuKulesi : Kule
    {
        // Çoklu hedefe saldırır (Maks 5).
        public BuyuKulesi() : base(25, 130, 200, 1500)
        {
        }

        public override void Saldir(List<Dusman> dusmanlar, List<AktifVurusEfekti> vurusEfektleri)
        {
            var hedefler = dusmanlar
                .Where(d => Math.Sqrt(Math.Pow(this.Konum.X - d.Konum.X, 2) + Math.Pow(this.Konum.Y - d.Konum.Y, 2)) <= this.Menzil)
                .OrderBy(d => Math.Sqrt(Math.Pow(this.Konum.X - d.Konum.X, 2) + Math.Pow(this.Konum.Y - d.Konum.Y, 2)))
                .Take(5)
                .ToList();

            if (hedefler.Count > 0)
            {
                foreach (var h in hedefler)
                {
                    h.Can -= this.Hasar;
                    vurusEfektleri.Add(new AktifVurusEfekti { BaslangicNoktasi = this.Konum, BitisNoktasi = h.Konum, VurusZamani = DateTime.Now, KuleTuru = "Buyu" });
                }
                this.SonAtisZamani = DateTime.Now;
                Console.WriteLine("Büyü kulesi büyü yaptı (Çoklu Hedef)!");
            }
        }
    }
}