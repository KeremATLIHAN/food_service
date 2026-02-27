using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using food_service.Helpers;

namespace food_service
{
    public class yemek
    {
        public int kategoriId {  get; set; }
        public int id { get; set; }
        public string adi {  get; set; }
        public double fiyat { get; set; }

        public static void YemekEkle()
        {
            var yemekler = jsonHelper.YemekleriGetir();
            var kategoriler = jsonHelper.KategorileriGetir();

            Console.WriteLine("___Yemek Kategorilerimiz___");
            foreach(var item in kategoriler)
            {
                Console.WriteLine($"{item.id} - {item.ad}");
            }

            Console.Write("Kategori Id bilgisini giriniz:");
            int kategori_id = int.Parse(Console.ReadLine());
            Console.Write("Eklemek istediginiz yemek adini giriniz:");
            string yemekAd = Console.ReadLine();
            Console.Write("Eklemek istediginiz yemegin fiyatini giriniz:");
            double yemekFiyat = double.Parse(Console.ReadLine());

            int id = yemekler.Count + 1;

            yemekler.Add(new yemek { kategoriId = kategori_id, id = id, adi = yemekAd, fiyat = yemekFiyat });

            jsonHelper.YemekleriKaydet(yemekler);
            Console.WriteLine("Yeni yemegimiz listeye eklendi.");
        }

        public void YemekGuncelle(int id)
        {
            var yemekler = jsonHelper.YemekleriGetir();

            var mevcut = yemekler.FirstOrDefault(x => x.id == id);

            if (mevcut == null)
            {
                Console.WriteLine("Yemek bulunamadi !!!");
            }

            Console.WriteLine($"Guncelleniyor: {mevcut.adi}");

            Console.Write($"Yeni ad ({mevcut.adi})");
            string yeniAd = Console.ReadLine();

            if (!string.IsNullOrEmpty(yeniAd))
                mevcut.adi = yeniAd;

            Console.Write($"Yeni fiyat ({mevcut.fiyat})");
            string yeniFiyat = Console.ReadLine();

            if(!string.IsNullOrEmpty(yeniFiyat))
                mevcut.fiyat=double.Parse(yeniFiyat);

            jsonHelper.YemekleriKaydet(yemekler);
            Console.WriteLine("Yemek guncellendi.");
        }
    }
}
