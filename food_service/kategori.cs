using System;
using System.Collections.Generic;
using System.Text;
using food_service.Helpers;

namespace food_service
{
    internal class kategori
    {
        public int id {  get; set; }
        public string ad {  get; set; }

        public static void KategoriEkle()
        {
            var kategoriler = jsonHelper.KategorileriGetir();
            Console.Write("Kategori Adini giriniz:");
            string Ad = Console.ReadLine();

            int Id = kategoriler.Count + 1;

            kategoriler.Add(new kategori { id = Id, ad = Ad });
            jsonHelper.KategorileriKaydet(kategoriler);
            Console.WriteLine("Yeni kategori eklendi.");

        }
    }
}
