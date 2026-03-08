using System.Collections.Generic;
using ndp_proje.dusmanlar;

namespace ndp_proje.Interfaces
{
    // Saldırı yeteneği kazandırır.
    public interface ISaldirabilir
    {
        void Saldir(List<Dusman> dusmanlar, List<AktifVurusEfekti> vurusEfektleri);
    }
}