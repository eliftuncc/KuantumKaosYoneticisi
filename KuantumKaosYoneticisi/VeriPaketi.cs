using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumKaosYoneticisi
{
    // VeriPaketi.cs

    public class VeriPaketi : KuantumNesnesi
    {
        // Constructor
        public VeriPaketi()
        {
            // Temel sınıfın (KuantumNesnesi) protected metotlarını kullanıyoruz.
            this.ID = RastgeleIDOlustur();
            // Başlangıç stabiliyesi yüksek ayarlanabilir
            this.Stabilite = 85 + new Random().NextDouble() * 10;
            this.TehlikeSeviyesi = 1;
        }

        // Polimorfizm: AnalizEt() soyut metodunun uygulaması
        public override void AnalizEt()
        {
            // Ödev gereksinimi: Stabilite sadece 5 birim düşer.
            this.Stabilite -= 5;
            Console.WriteLine($"[ANALİZ] {this.ID} Veri içeriği okundu. Stabilite -5. Yeni Stabilite: {this.Stabilite:F2}%");
        }
    }
}
