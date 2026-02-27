using System;
using System.Collections.Generic;
using System.Text;
using static food_service.musteri;

namespace food_service
{
    public class Siparis
    {
        public int id {  get; set; }
        public int musteriId { get; set; }

        public List<SepetIcerik> urunler { get; set; } = new List<SepetIcerik>();

        public decimal toplamTutar { get; set; }

        public DateTime tarih {  get; set; }

        public musteri.Adres adres { get; set; }

        public musteri.KrediKart kart { get; set; }
    }

   
}
