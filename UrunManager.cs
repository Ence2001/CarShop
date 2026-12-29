using System;
using System.Collections.Generic;
using System.Text;

namespace konsoloyun
{
    class UrunManager
    {

        public void Add(Urun urun)
        {
            Console.WriteLine("Sepete eklendi: " + urun.UrunAd);
        }

        public int Toplama(int sayi1,int sayi2)
        {
            return sayi1 + sayi2;
        }
        public int Toplama2(int sayi1,int sayi2)
        {
            Console.WriteLine(sayi1 + sayi2);
            return sayi1 + sayi2;
        }
    }
}
