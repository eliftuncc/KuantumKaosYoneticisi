using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumKaosYoneticisi
{
    // KuantumNesnesi.cs

    public abstract class KuantumNesnesi
    {
        // Kapsüllenmiş özel alan (0-100 kontrolü için)
        private double _stabilite;

        // Properties
        public string ID { get; protected set; }
        public int TehlikeSeviyesi { get; protected set; }

        // Kapsülleme (Encapsulation) Uygulaması
        public double Stabilite
        {
            get => _stabilite;
            protected set
            {
                if (value > 100)
                {
                    _stabilite = 100;
                }
                else if (value < 0)
                {
                    // Değeri 0'a sabitliyoruz. Main döngüsünde bu durumu kontrol edip hata fırlatacağız.
                    _stabilite = 0;
                }
                else
                {
                    _stabilite = value;
                }
            }
        }

        // Soyut (Abstract) Metot
        public abstract void AnalizEt();

        // Somut Metot
        public string DurumBilgisi()
        {
            return $"[{ID}] - Stabilite: {Stabilite:F2}% (Tehlike: {TehlikeSeviyesi})";
        }

        // Rastgele ID oluşturmak için yardımcı metot
        protected static string RastgeleIDOlustur()
        {
            // Guid.NewGuid() kullanarak benzersiz bir kimlik oluşturuyoruz.
            return Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
        }
    }
}
