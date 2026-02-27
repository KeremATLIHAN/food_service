using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using food_service.Helpers;

namespace food_service
{
    public  class musteri
    {
        public int id {  get; set; }
        public string adi {  get; set; }
        public string soyadi { get; set; }
        public string sifre { get; set; }   
        public string email { get; set; }
        public string telefon { get; set; }

        public List<Adres> adresler { get; set; } = new List<Adres>();
        public List<KrediKart> kartlar { get; set; } = new List<KrediKart>();

        public musteri (int id, string adi, string soyadi, string sifre, string email, string telefon)
        {
            this.id = id;
            this.adi = adi;
            this.soyadi = soyadi;
            this.sifre = sifre;
            this.email = email;
            this.telefon = telefon;
        }

        public  static musteri  MusteriEkle()
        {
            var musteriler = jsonHelper.MusterileriGetir();

            int id = musteriler.Count + 1;

            Console.Write("Lutfen adinizi giriniz:");
            string adi = Console.ReadLine();

            Console.Write("Lutfen soyadinizi giriniz:");
            string soyadi = Console.ReadLine();

            Console.Write("Lutfen sifrenizi giriniz:");
            string sifre = Console.ReadLine();

            Console.Write("Lutfen E-Mail adresinizi giriniz:");
            string email = Console.ReadLine();

            Console.Write("Lutfen cep telefonu numaranizi giriniz:");
            string telefon = Console.ReadLine();

            musteri yeniMusteri = new musteri(id, adi, soyadi, sifre, email, telefon);
            
            musteriler.Add(yeniMusteri);

            jsonHelper.MusterileriKaydet(musteriler);
            Console.WriteLine("Musteri kaydi yapildi.");

            return yeniMusteri;
        }

        public void MusteriGuncelle()
        {
            var musteriler = jsonHelper.MusterileriGetir();
            var mevcut = musteriler.FirstOrDefault(x => x.id == this.id);

            if (mevcut == null)
            {
                Console.WriteLine("Musteri bulunamadi !!!");
                return;
            }

            Console.WriteLine("Musteri Bilgilerinizi guncelleyin (ilgili alani bos birakirsaniz bir degisiklik yapilmayacaktir.)");

            Console.Write($"Ad ({mevcut.adi})");
            string yeniAd = Console.ReadLine();
            if (!string.IsNullOrEmpty(yeniAd)) 
                mevcut.adi = yeniAd;

            Console.Write($"Ad ({mevcut.soyadi})");
            string yeniSoyad = Console.ReadLine();
            if (!string.IsNullOrEmpty(yeniSoyad))
                mevcut.soyadi = yeniSoyad;

            Console.Write($"Email ({mevcut.email})");
            string yeniEmail = Console.ReadLine();
            if (!string.IsNullOrEmpty(yeniEmail))
                mevcut.email = yeniEmail;

            Console.Write($"Sifre ({mevcut.sifre})");
            string yeniSifre = Console.ReadLine();
            if (!string.IsNullOrEmpty(yeniSifre))
                mevcut.sifre = yeniSifre;

            Console.Write($"Telefon ({mevcut.telefon})");
            string yeniTel = Console.ReadLine();
            if (!string.IsNullOrEmpty(yeniTel))
                mevcut.telefon = yeniTel;

            jsonHelper.MusterileriKaydet(musteriler);

            this.adi = mevcut.adi;
            this.soyadi = mevcut.soyadi;
            this.email = mevcut.email; 
            this.telefon = mevcut.telefon;
            this.sifre = mevcut.sifre;

            Console.WriteLine("Musteri bilgileri basariyla guncellendi.");
        }

        public class Adres
        {
            public string baslik {  get; set; }
            public string il {  get; set; }
            public string ilce { get; set; }    
            public string acikAdres {  get; set; }
        }

        public class KrediKart
        {
            public string kartSahibi {  get; set; }
            public string kartNo {  get; set; }
            public string sonKullanmaTarihi { get; set; }
            public string cvv {  get; set; }
        }

        public void AdresEkle()
        {
            var tumMusteriler = jsonHelper.MusterileriGetir();
            var mevcutMusteri = tumMusteriler.FirstOrDefault(x => x.id == this.id);
            if (mevcutMusteri != null)
            {
                Console.Write("Lutfen adres basligi giriniz:");
                string baslik = Console.ReadLine();
                Console.Write("Lutfen il bilgisini giriniz:");
                string il = Console.ReadLine();
                Console.Write("Lutfen ilce bilgisini giriniz:");
                string ilce = Console.ReadLine();
                Console.Write("Lutfen acik adresinizi giriniz:");
                string acikAdres = Console.ReadLine();

                Adres yeniAdres = new Adres() { baslik = baslik, il = il, ilce = ilce, acikAdres = acikAdres };
                mevcutMusteri.adresler.Add(yeniAdres);

                jsonHelper.MusterileriKaydet(tumMusteriler);

                this.adresler = mevcutMusteri.adresler;

                Console.WriteLine("Yeni Adres bilgisi eklendi.");
            }
        }

        public void KrediKartEkle()
        {
            var musteriler = jsonHelper.MusterileriGetir();
            var mevcut = musteriler.FirstOrDefault(x => x.id == this.id);

            if(mevcut != null)
            {
                Console.Write("Lutfen kart sahibinin adini giriniz:");
                string kartSahibi = Console.ReadLine();
                Console.Write("Lutfen kredi kart numarasini giriniz:");
                string kartNo = Console.ReadLine();
                Console.Write("Lutfen kredi kartinin son kullanma tarihini giriniz:");
                string sonKullanmaTarihi = Console.ReadLine();
                Console.Write("Lutfen kredi kartinin cvv numarasini giriniz:");
                string cvv = Console.ReadLine();

                KrediKart yeniKart = new KrediKart() { kartSahibi = kartSahibi, kartNo = kartNo, sonKullanmaTarihi = sonKullanmaTarihi, cvv = cvv };

                mevcut.kartlar.Add(yeniKart);
                jsonHelper.MusterileriKaydet(musteriler);
                this.kartlar = mevcut.kartlar;

                Console.WriteLine("Yeni kart bilgisi eklendi.");                
            }
        }

        public void SiparislerimiGoruntule()
        {
            var tumSiparisler = jsonHelper.SiparisleriGetir();
            var benimSiparislerim = tumSiparisler.Where(x => x.musteriId == this.id).ToList();

            if (benimSiparislerim.Count ==  0 )
            {
                Console.WriteLine("Henuz olusturmus oldugunuz bir siparis bulunmamaktadir !!!");
                return;
            }

            Console.WriteLine("______SIPARISLERIM______");

            foreach(var siparis in benimSiparislerim)
            {
                Console.WriteLine($"Siparis Id: {siparis.id}");
                Console.WriteLine($"Tarih: {siparis.tarih}");
                Console.WriteLine($"Toplam tutar: {siparis.toplamTutar} TL");

                Console.WriteLine("Urunler:");
                foreach(var urun in siparis.urunler)
                {
                    Console.WriteLine($"{urun.yemek.adi} x {urun.adet}");
                }

                Console.WriteLine($"Adres: {siparis.adres.il}/{siparis.adres.ilce} - {siparis.adres.acikAdres}");
                Console.WriteLine($"Kart: {siparis.kart.kartSahibi}");

                Console.WriteLine("-------------------------------");
            }
        }
    }
}
