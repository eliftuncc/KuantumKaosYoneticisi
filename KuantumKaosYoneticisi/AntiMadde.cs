using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumKaosYoneticisi
{
    
    public class AntiMadde : KuantumNesnesi, IKritik
    {
        // Constructor
        public AntiMadde()
        {
            this.ID = RastgeleIDOlustur();
            this.Stabilite = 40 + new Random().NextDouble() * 10; // En düşük başlangıç stabilitesi
            this.TehlikeSeviyesi = 10;
        }

        // Polimorfizm: AnalizEt() uygulaması
        public override void AnalizEt()
        {
            // Ödev gereksinimi: Stabilite 25 birim düşer.
            this.Stabilite -= 25;

            // Ödev gereksinimi: Özel uyarı
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"[!!! UYARI !!!] Evrenin dokusu titriyor... {this.ID} Anti Madde analiz edildi.");
            Console.ResetColor();
            Console.WriteLine($"[ANALİZ] Stabilite -25. Yeni Stabilite: {this.Stabilite:F2}%");
        }

        // Arayüz Uygulaması: AcilDurumSogutmasi()
        public void AcilDurumSogutmasi()
        {
            // Stabiliteyi +50 artır (Kapsülleme sayesinde otomatik Max 100 olur)
            this.Stabilite += 50;
            Console.WriteLine($"[KRİTİK BAŞARILI] {this.ID} Anti Madde Soğutuldu. Stabilite +50. Yeni Stabilite: {this.Stabilite:F2}%");
        }
    }
}
