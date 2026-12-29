using System;
using System.Collections.Generic;
using System.Text;

namespace konsoloyun
{
    class TuzelMusteri:Musteri
    {
        public int Id { get; set; }
        public string CustomerNo { get; set; }
        public string Company { get; set; }
        public int TaxNumber { get; set; }
    }
}
