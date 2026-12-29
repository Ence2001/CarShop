using System;
using System.Collections.Generic;

namespace konsoloyun
{
    class Program
    {
        static void Main(string[] args)
        {
            Araba araba1 = new Araba();
            araba1.MarkaAdi = "Peugeot";
            araba1.Fiyat = 155.00;
            araba1.Aciklama = "Otoban Faresi";

            Araba araba2 = new Araba();
            araba2.MarkaAdi = "Citroen";
            araba2.Fiyat = 185.56;
            araba2.Aciklama = "Fransız";

            Araba araba3 = new Araba();
            araba3.MarkaAdi = "Bugatti";
            araba3.Fiyat = 1550;
            araba3.Aciklama = "Lüks";

            string[] arabalar = new string[] {"Peugeot","Citroen","Bugatti"};

            Araba [] arabas = new Araba[] {araba1,araba2,araba3};

            foreach(var araba in arabas)
            {
                Console.WriteLine(araba.MarkaAdi);
                Console.WriteLine(araba.Fiyat);
                Console.WriteLine(araba.Aciklama);
                Console.WriteLine("------------------------");
            }
            Console.WriteLine("---------------------------");

            AlısverisManager alısverisManager = new AlısverisManager();
            alısverisManager.Ekle(araba1);
            alısverisManager.Ekle(araba2);

            alısverisManager.Ekle2("Peugeot", "Otoban Faresi", 155);
            alısverisManager.Ekle2("Citroen", "Fransız", 185.56);
            alısverisManager.Ekle2("Bugatti", "Lüks", 2122);

            //-----------------------------------------------------------------------------------------//

            Matematik matematik = new Matematik();
            matematik.Topla(5, 3);
            matematik.Topla(5, 3);

            //-----------------------------------------------------------------------------------------//

            Urun urun1 = new Urun();
            urun1.Id = 1;
            urun1.CategoryId = 2;
            urun1.UrunAd = "Laptop";
            urun1.TaneFiyat = 4000;
            urun1.Stok = 2;

            Urun urun2 = new Urun {Id=2, CategoryId=5,Stok=4,TaneFiyat=3400,UrunAd="Cep Telefonu" };
            UrunManager urunManager = new UrunManager();
            urunManager.Add(urun2);

            urunManager.Toplama2(3, 2);
            int top = urunManager.Toplama(2, 6);
            Console.WriteLine(top * 2);

            //-----------------------------------------------------------------------------------------//

           /* string[] isimler = new string[] { "Engin", "İsmet", "Sibel", "Selin" };
            Console.WriteLine(isimler[0]);
            Console.WriteLine(isimler[1]);
            Console.WriteLine(isimler[2]);
            Console.WriteLine(isimler[3]);

            isimler = new string[5];
            isimler[4] = "Emre";
            Console.WriteLine(isimler[4]);
            Console.WriteLine(isimler[0]);*/

            List<string> isimler2 = new List<string> { "Engin", "İsmet", "Sibel", "Selin" };
            Console.WriteLine(isimler2[0]);
            Console.WriteLine(isimler2[1]);
            Console.WriteLine(isimler2[2]);
            Console.WriteLine(isimler2[3]);

            //-----------------------------------------------------------------------------------------//

            Listem<string> isimler = new Listem<string>();
            isimler2.Add("İsmet");

            List<string> list = new List<string>();
            Console.WriteLine(list.Count);

            GercekMusteri musteri1 = new GercekMusteri();
            musteri1.CustomerNo = "123";
            musteri1.Name = "123";
            musteri1.Surname = "123";
            musteri1.IdNo = 1123;

            TuzelMusteri musteri2 = new TuzelMusteri();
            musteri2.Id = 2;
            musteri2.CustomerNo = "323";
            musteri2.Company = "Coskun Yapi";
            musteri2.TaxNumber = 2234;

        }
    }
}
