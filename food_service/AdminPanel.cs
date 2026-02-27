using System;
using System.Collections.Generic;
using System.Text;
using food_service.Helpers;

namespace food_service
{
    public class AdminPanel
    {
        public static void AdminPanelGoruntule()
        {
            while (true)
            {
                Console.WriteLine("___ ADMIN PANEL ___");
                Console.WriteLine("1. Yeni Kategori Ekle");
                Console.WriteLine("2. Yeni Yemek Ekle");
                Console.WriteLine("3. Mevcut Yemekte Guncelleme");
                Console.WriteLine("4. Siparisleri Goruntule");
                Console.WriteLine("5. Cikis");

                Console.Write("Lutfen yapmak istediginiz islemin id bilgisini giriniz:");
                int secim = int.Parse(Console.ReadLine());

                switch(secim)
                {
                    case 1:
                   
                        while (true)
                        {
                            kategori.KategoriEkle();

                            Console.Write("Kategori ekleme islemine devam etmek istiyor musunuz? (E/H)");
                            string devam = Console.ReadLine();

                            if(devam.ToUpper() != "E")
                            {
                                break;
                            }

                        }
                        break;
                    case 2:
                        
                        while (true)
                        {
                            yemek.YemekEkle();

                            Console.Write("Yemek ekleme islemine devam etmek istiyor musunuz? (E/H)");
                            string devam = Console.ReadLine();

                            if(devam.ToUpper() != "E")
                            {
                                break ;
                            }
                        }
                        break;
                    case 3:
                        var yemekler = jsonHelper.YemekleriGetir();
                        foreach (var item in yemekler)
                        {
                            Console.WriteLine($"{item.id} - {item.adi} --> {item.fiyat} TL");
                        }

                        Console.Write("Guncellemek istediginiz yemege ait id bilgisini giriniz:");
                        int id = int.Parse(Console.ReadLine()); 
                        var secilen = yemekler.FirstOrDefault(x => x.id == id);
                        if (secilen != null)
                        {
                            secilen.YemekGuncelle(id);
                        }
                        else
                        {
                            Console.WriteLine("Girilen id bilgisine yemek listesinde ulasilamadi !!!");
                        }
                        break;
                    case 4:
                        TumSiparisleriGoruntule();
                        break;
                    case 5:
                        return;
                    default:
                        Console.WriteLine("Hatali bir id bilgisi girdiniz !!!");
                        break;

                }
            }
        }

        public static void TumSiparisleriGoruntule()
        {
            var siparisler = jsonHelper.SiparisleriGetir() ;
            var musteriler = jsonHelper.MusterileriGetir();

            if (siparisler.Count == 0)
            {
                Console.WriteLine("Henuz hic siparis yok !!!");
                return;
            }

            Console.WriteLine("______ TUM SIPARISLER ______");
            foreach(var siparis in siparisler)
            {
                var musteri =musteriler.FirstOrDefault(x =>x.id == siparis.musteriId);

                Console.WriteLine($"\nSiparis ID: {siparis.id}");
                Console.WriteLine($"Musteri: {musteri.adi} {musteri.soyadi}");
                Console.WriteLine($"Telefon: {musteri.telefon}");
                Console.WriteLine($"Tarih: {siparis.tarih}");
                Console.WriteLine($"Toplam: {siparis.toplamTutar} TL");

                Console.WriteLine("Urunler;");
                foreach(var urun in siparis.urunler)
                {
                    Console.WriteLine($"{urun.yemek.adi} x {urun.adet}");
                }

                Console.WriteLine($"Adres: {siparis.adres.il}/{siparis.adres.ilce}");
                Console.WriteLine("-----------------------------------");
            }
        }
    }
}
