using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumKaosYoneticisi
{
    
    // Hem KuantumNesnesi'nden kalıtım alıyor hem de IKritik arayüzünü uyguluyor.
    public class KaranlikMadde : KuantumNesnesi, IKritik
    {
        // Constructor
        public KaranlikMadde()
        {
            this.ID = RastgeleIDOlustur();
            this.Stabilite = 60 + new Random().NextDouble() * 10;
            this.TehlikeSeviyesi = 7;
        }

        // Polimorfizm: AnalizEt() uygulaması
        public override void AnalizEt()
        {
            // Ödev gereksinimi: Stabilite 15 birim düşer.
            this.Stabilite -= 15;
            Console.WriteLine($"[ANALİZ] {this.ID} Karanlık Madde enerji kaybetti. Stabilite -15. Yeni Stabilite: {this.Stabilite:F2}%");
        }

        // Arayüz Uygulaması: AcilDurumSogutmasi()
        public void AcilDurumSogutmasi()
        {
            // Stabiliteyi +50 artır (Kapsülleme sayesinde otomatik Max 100 olur)
            this.Stabilite += 50;
            Console.WriteLine($"[KRİTİK BAŞARILI] {this.ID} Karanlık Madde Stabilize Edildi. Stabilite +50. Yeni Stabilite: {this.Stabilite:F2}%");
        }
    }
}
