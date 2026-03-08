using System.Drawing; // Point kullanımı için gerekli

namespace ndp_proje.dusmanlar
{
    public class Dusman
    {
        public int Can { get; set; }

        // YENİ: Can barı hesaplarken başlangıç canını bilmemiz lazım
        public int MaxCan { get; set; }

        public int Hiz { get; set; }
        public int Odul { get; set; }

        public Point Konum { get; set; }
        public int YolIndeksi { get; set; } // Yolun kaçıncı noktasında?

        // Kurucu Metot (Constructor)
        public Dusman(int can, int hiz, int odul)
        {
            this.Can = can;
            this.MaxCan = can; // Düşman doğduğunda max canı şimdiki canıdır
            this.Hiz = hiz;
            this.Odul = odul;
            this.YolIndeksi = 0; // Yola 0. noktadan başlar
        }
    }
}