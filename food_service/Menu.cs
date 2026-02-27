using System;
using System.Collections.Generic;
using System.Text;
using food_service.Helpers;

namespace food_service
{
    public class Menu
    {
        public void MenuGoruntule()
        {
            var kategoriler = jsonHelper.KategorileriGetir();
            var yemekler = jsonHelper.YemekleriGetir();

            Console.WriteLine("______MENU______");
            foreach (var kategori in kategoriler)
            {
                Console.WriteLine($"\n {kategori.id} - {kategori.ad}");

                var kategoridekiYemekler = yemekler.Where(x => x.kategoriId == kategori.id).ToList();
                if (kategoridekiYemekler.Count == 0)
                {
                    Console.WriteLine("Bu kategoride yemek veya iceccegimiz bulunmamaktadir !!!");
                }
                else
                {
                    foreach(var item in kategoridekiYemekler)
                    {
                        Console.WriteLine($"{item.id} - {item.adi} --> {item.fiyat} TL");
                    }
                }
            }
        }

        public static void MenuCalistir(Sepet sepet)
        {
            Menu menu = new Menu();

            while (true)
            {
                menu.MenuGoruntule();

                Console.WriteLine("\nUrun secmek icin ID giriniz (0 = cikis)");
                if(!int.TryParse(Console.ReadLine(), out int secim) || secim < 0)
                {
                    Console.WriteLine("Gecersiz secim yaptiniz !!!");
                    continue;
                }

                if(secim == 0)
                {
                    break;
                }

                var yemekler = jsonHelper.YemekleriGetir();
                var secilenYemek = yemekler.FirstOrDefault(x => x.id == secim);

                if(secilenYemek == null)
                {
                    Console.WriteLine("Urun bulunamadi !!!");
                    continue;
                }

                Console.Write("Adet Giriniz:");
                if (!int .TryParse(Console.ReadLine(),out int adet) || adet <= 0)
                {
                    Console.WriteLine("Gecersiz bir adet girisi yaptiniz !!!");
                    continue;
                }

                sepet.UrunEkle(secilenYemek, adet);

                Console.WriteLine("Devam etmek istiyor musunuz? (E/H)");
                string devam = Console.ReadLine();

                if(devam.ToUpper() != "E")
                {
                    break;
                }
            }
        }
    }
}
