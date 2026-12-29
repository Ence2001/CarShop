using System;
using System.Collections.Generic;
using System.Text;

namespace konsoloyun
{
    class AlısverisManager
    {
        public void Ekle(Araba araba)
        {
            Console.WriteLine("Sepete eklendi: "+ araba.MarkaAdi);
        }
        public void Ekle2(string MarkaAdi,string Aciklama,double Fiyat)
        {
            Console.WriteLine("Sepete eklendi: " + MarkaAdi+" "+Aciklama);
        }

    }
}
