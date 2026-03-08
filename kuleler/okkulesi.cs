using System;
using System.Collections.Generic;
using System.Linq;
using System.Drawing;
using ndp_proje.dusmanlar;

namespace ndp_proje.Kuleler
{
    // Standart Ok Kulesi.
    public class OkKulesi : Kule
    {
        // Varsayılan değerler: Hasar:15, Menzil:150.
        public OkKulesi() : base(15, 150, 100, 1000)
        {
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
                vurusEfektleri.Add(new AktifVurusEfekti
                {
                    BaslangicNoktasi = this.Konum,
                    BitisNoktasi = hedef.Konum,
                    VurusZamani = DateTime.Now,
                    KuleTuru = "Ok"
                });
                this.SonAtisZamani = DateTime.Now;
                Console.WriteLine("Ok kulesi ateş etti!");
            }
        }
    }
}