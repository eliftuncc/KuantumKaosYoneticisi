using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KuantumKaosYoneticisi
{
    // IKritik.cs

    public interface IKritik
    {
        // Tanım: Bu metot çağrıldığında nesnenin stabilitesi +50 artar (Max 100 olacak şekilde).
        void AcilDurumSogutmasi();
    }
}
