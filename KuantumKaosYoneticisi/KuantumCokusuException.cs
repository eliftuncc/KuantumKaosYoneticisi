using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumKaosYoneticisi
{
  
    // Standart Exception sınıfından türeterek özel bir hata sınıfı oluşturuyoruz.
    public class KuantumCokusuException : Exception
    {
        // Constructor, patlayan nesnenin ID'sini hata mesajına ekler.
        public KuantumCokusuException(string nesneId)
            : base($"Kuantum Çöküşü Gerçekleşti! Patlayan Nesne ID: {nesneId}")
        {
        }
    }
}
