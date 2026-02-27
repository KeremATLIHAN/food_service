using System;
using System.Collections.Generic;
using System.Text;
using static food_service.Menu;

namespace food_service
{
    public class MusteriPanel
    {
        public static void PaneliGoster(musteri aktifMusteri)
        {
            Sepet sepet = new Sepet();

            while (true)
            {
                Console.WriteLine("\n______ MUSTERI PANELI ______");
                Console.WriteLine("1. Menu Goruntule (Sepete Urun Ekle)");
                Console.WriteLine("2. Siparis Olustur (Sepeti Onayla)");
                Console.WriteLine("3. Siparislerim");
                Console.WriteLine("4. Profil Guncelle");
                Console.WriteLine("5. Adres Ekle");
                Console.WriteLine("6. Kart Ekle");
                Console.WriteLine("7. Cikis");

                Console.Write("Seciminizi Giriniz:");
                string secim = Console.ReadLine();

                switch(secim)
                {
                    case "1":
                        Menu.MenuCalistir(sepet);
                        break;
                    case "2":
                        if (sepet.SepetOnay())
                        {
                            sepet.SepetiOnayla(aktifMusteri);
                        }
                        break;
                    case "3":
                        aktifMusteri.SiparislerimiGoruntule();
                        break;
                    case "4":
                        aktifMusteri.MusteriGuncelle();
                        break;
                    case "5":
                        aktifMusteri.AdresEkle();
                        break;
                    case "6":
                        aktifMusteri.KrediKartEkle();
                        break ;
                    case "7":
                        Console.WriteLine("Cikis yapiliyor...");
                        return;
                    default:
                        Console.WriteLine("Gecersiz bir secim yaptiniz !!!");
                        break;

                }
            }
        }
    }
}
