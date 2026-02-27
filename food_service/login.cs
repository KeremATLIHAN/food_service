using System;
using System.Collections.Generic;
using System.Text;
using food_service.Helpers;

namespace food_service
{
    public static class Login
    {
        public static musteri login()
        {
            Console.Write("Lutfen cep telefonu numaranizi giriniz:");
            string tel = Console.ReadLine();
            Console.Write("Lutfen kullanici sifrenizi giriniz:");
            string sifre = Console.ReadLine();

            if (tel.ToLower() == "admin" && sifre.ToLower() == "admin")
            {
                Console.WriteLine("Admin girisi basarili...");
                AdminPanel.AdminPanelGoruntule();

                return null;
            }

            var musteriler = jsonHelper.MusterileriGetir();
            var musteri = musteriler.FirstOrDefault(x => x.telefon == tel && x.sifre == sifre);
            if (musteri != null)
            {
                Console.WriteLine($"Merhaba {musteri.adi}, restorantimiza hosgeldin...");
                return musteri;
            }
            else
            {
                Console.Write("Kullanici kaydi bulunamadi, kayit olmak ister misin? (E/H)");
                string secim = Console.ReadLine();

                if (secim.ToUpper() == "E")
                {
                    Console.WriteLine("Musteri kayit ekranimiza yonlendiriliyorsunuz...");
                    return musteri.MusteriEkle();
                }
                else
                {
                    Console.WriteLine("Giris iptal edildi !!!");
                    return null;
                }
            }

        }

    }
}
