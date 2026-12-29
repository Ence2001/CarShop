using System;
using System.Collections.Generic;
using System.Text;

namespace konsoloyun
{
    class Urun
    {
        public int Id { get; set; }
        public string UrunAd { get; set; }
        public int TaneFiyat { get; set; }
        public int CategoryId { get; set; }
        public int Stok { get; set; }
    }
}
